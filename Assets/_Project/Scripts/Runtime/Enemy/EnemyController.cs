using Demo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    public enum EnemyState
    {
        Idle,
        Move,
        Pursuit,
        Attack,
        TakeDamage,
        Die,
        Skill      // 只有 Boss 用；放在最后是为了不打乱上面几个已经存进场景的编号
    }
    public abstract class EnemyController : MonoBehaviour, IDamageable
    {
        public Transform left;
        public Transform right;
        public string enemyId;
        public float HPmax = 100f;
        public float HPnow;
        public Slider Slider;
        private SpriteRenderer spriteRenderer;
        private SpriteHitFlash spriteHitFlash;
        private Collider2D detectCollider;
        public Animator animator;
        private bool isright = true;
        public Rigidbody2D rb;
        public EnemyState currentState = EnemyState.Move;
        public bool IsDead => currentState == EnemyState.Die;
        public float speed = 2f;
        public float Attacklength = 1;


        public float attackDelay = 0.7f;

        public float attackTime = 1f;

        public float hurtTime = 0.667f;

        public float dieTime = 2f;


        public float knockbackForce = 9f;

        public float knockbackTime = 0.18f;

        private float knockbackUntil;

        protected bool IsInKnockback => Time.time < knockbackUntil;

        protected virtual bool CanBeKnockedBack => true;

        public GameObject EnemyAttackBox;

        [Header("音效")]
        [Tooltip("进入攻击状态时播放，音频内的命中点应对齐 attackDelay")]
        public AudioClip attackSound;
        [Tooltip("攻击音效相对进入攻击状态的延迟（秒）。< 0 时默认跟随 attackDelay；若音频自带前摇蓄力可设为 0")]
        public float attackSoundDelay = -1f;

        public bool spriteFacesLeft = false;

        public Transform attackPoint;
        public Transform attackPoint1;
        public GameObject player;
        public RectTransform text;
        public GameObject textPrefab;
        public GameObject Drop1;
        public GameObject Drop2;
        public GameObject Drop3;



        protected bool canMove = true;
        protected Transform playerTarget;
        private PlayerController playerScript;

        // ——— 面向对象状态机（6 个基础状态） ———
        public StateMachine StateMachine { get; private set; }
        protected EnemyStateBase IdleState { get; private set; }
        protected EnemyStateBase MoveState { get; private set; }
        protected EnemyStateBase PursuitState { get; private set; }
        protected EnemyStateBase AttackState { get; private set; }
        protected EnemyStateBase TakeDamageState { get; private set; }
        protected EnemyStateBase DieState { get; private set; }

        // 供状态类使用的内部访问器：不暴露序列化字段，只补齐跨类读写入口
        internal bool CanMove
        {
            get => canMove;
            set => canMove = value;
        }

        internal bool IsRight => isright;

        internal Transform PlayerTarget
        {
            get => playerTarget;
            set => playerTarget = value;
        }

        protected virtual void Awake()
        {
            StateMachine = new StateMachine();
            IdleState = new EnemyIdleState(this, StateMachine);
            MoveState = new EnemyMoveState(this, StateMachine);
            PursuitState = new EnemyPursuitState(this, StateMachine);
            AttackState = new EnemyAttackState(this, StateMachine);
            TakeDamageState = new EnemyTakeDamageState(this, StateMachine);
            DieState = new EnemyDieState(this, StateMachine);
            spriteHitFlash = GetComponent<SpriteHitFlash>();
            if (spriteHitFlash == null) spriteHitFlash = GetComponentInChildren<SpriteHitFlash>();
        }

        void Start()
        {
            ApplyConfig();

            spriteRenderer = GetComponent<SpriteRenderer>();
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
            {
                if (c.isTrigger) { detectCollider = c; break; }
            }
            currentState = EnemyState.Move;
            SetDir(isright);
            StateMachine.Initialize(MoveState);
            HPnow = HPmax;
        }

        /// <summary>
        /// 从 Enemies.json 把当前 enemyId 对应的数值应用到本组件（留给你亲手完成！）。
        /// </summary>
        protected virtual void ApplyConfig()
        {
            if (GameManager.Instance == null || GameManager.Instance.EnemyConfigs == null || string.IsNullOrEmpty(enemyId))
                return;

            EnemyConfig cfg = GameManager.Instance.EnemyConfigs.GetById(enemyId);
            if (cfg == null)
            {
                Debug.LogWarning($"[EnemyController] 找不到 enemyId = {enemyId} 的怪物配置，保留 Inspector 上的数值。");
                return;
            }

            HPmax = cfg.hpMax;
            speed = cfg.speed;
            Attacklength = cfg.attackLength;
            attackDelay = cfg.attackDelay;
            attackTime = cfg.attackTime;
            hurtTime = cfg.hurtTime;
            dieTime = cfg.dieTime;
            knockbackForce = cfg.knockbackForce;
            knockbackTime = cfg.knockbackTime;

        }

        void Update()
        {
            StateMachine?.Update();
        }
        protected virtual void FixedUpdate()
        {
            if (Time.time < knockbackUntil) return;
            if (canMove)
            { rb.linearVelocityX = (isright ? 1 : -1) * speed; }
            else
            {
                rb.linearVelocityX = 0;
            }

        }

        public virtual bool HasReachedPatrolPoint()
        {
            if (isright)
                return right != null && transform.position.x >= right.position.x;
            else
                return left != null && transform.position.x <= left.position.x;
        }

        public virtual bool IsInAttackRange(Transform target)
        {
            if (target == null) return false;
            return Mathf.Abs(target.position.x - transform.position.x) <= Attacklength;
        }

        public virtual void ChangeState(EnemyState newState, bool force = false)
        {
            if (newState == currentState) return;
            if (currentState == EnemyState.Die) return;
            if (!force && currentState == EnemyState.Attack) return;

            EnemyStateBase target = ResolveState(newState);
            if (target == null) return;

            StateMachine.ChangeState(target);
        }

        private EnemyStateBase ResolveState(EnemyState state)
        {
            switch (state)
            {
                case EnemyState.Idle: return IdleState;
                case EnemyState.Move: return MoveState;
                case EnemyState.Pursuit: return PursuitState;
                case EnemyState.Attack: return AttackState;
                case EnemyState.TakeDamage: return TakeDamageState;
                case EnemyState.Die: return DieState;
                default: return null;
            }
        }

        public void PlayAttackSound()
        {
            if (currentState != EnemyState.Attack) return;
            if (SoundManager.instance != null && attackSound != null) SoundManager.instance.PlaySFX(attackSound, 1f, 0.95f, 1.05f);
        }
        public void AttackBox()
        {
            if (currentState != EnemyState.Attack) return;      // 双保险：只在本轮攻击仍生效时才出盒
            if (TargetLost()) return;                            // 前摇期间玩家断气了，这一刀就别落下去了
            Transform point = isright ? attackPoint : attackPoint1;
            // 出生点只提供“位置 + 朝向”。克隆体是根物体，localScale 就等于世界尺寸，
            // 再抄一遍 marker 的 localScale(0.23,0.35) 会把盒子缩成 0.23×0.35，画面武器却能挥到 2.71 → 大小对不上。
            GameObject go = GameObjectPool.Get(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            var bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) bx.attacker = gameObject;      // 登记凶手：玩家格挡时反击用
        }

        // 目标是否已经不可用：从没发现过 / 被销毁 / 玩家已死亡
        internal bool TargetLost()
        {
            if (playerTarget == null) return true;
            if (playerScript == null && player != null) playerScript = player.GetComponent<PlayerController>();
            return playerScript != null && playerScript.IsDead;
        }

        public void ChangeIdleToMove()
        {
            SetDir(!isright);
            ChangeState(EnemyState.Move);
        }
        public void ChangeAttackToPursuit()
        {
            ChangeState(EnemyState.Pursuit, true);   // 攻击动画播完，由这里解锁
        }
        public void ChangeTakeDamageToPursuit()
        {
            ChangeState(EnemyState.Pursuit);         // 硬直结束；若目标已丢失，PursuitUpdate 会自动切回 Move
        }
        public void findplayer(GameObject mainplayer)
        {
            player = mainplayer;
            playerTarget = mainplayer != null ? mainplayer.transform : null;
            playerScript = mainplayer != null ? mainplayer.GetComponent<PlayerController>() : null;   // 记下脚本引用，死亡时靠它停手
            ChangeState(EnemyState.Pursuit);   // 攻击中会被上面的锁定丢弃，但目标已经记下
        }
        public void playerout()
        {
            playerTarget = null;                 // 记为丢失目标：攻击锁解除后会自动回到巡逻
            ChangeState(EnemyState.Move);
        }


        internal void SetDir(bool toRight)
        {
            isright = toRight;

            spriteRenderer.flipX = spriteFacesLeft ? isright : !isright;

            if (detectCollider != null)
            {
                Transform t = detectCollider.transform;
                float sign = isright ? 1 : -1;
                t.localPosition = new Vector3(Mathf.Abs(t.localPosition.x) * sign, t.localPosition.y, t.localPosition.z);
                t.localScale = new Vector3(Mathf.Abs(t.localScale.x) * sign, t.localScale.y, t.localScale.z);
            }
        }

        public void AcquireAttacker(GameObject attacker)
        {
            if (attacker == null || currentState == EnemyState.Die) return;
            var ps = attacker.GetComponent<PlayerController>();
            if (ps == null || ps.IsDead) return;
            player = attacker;
            playerTarget = attacker.transform;
            playerScript = ps;
            SetDir(attacker.transform.position.x >= transform.position.x);
        }

        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (currentState == EnemyState.Die) return;
            AcquireAttacker(attacker != null ? attacker : player);
            damage = Mathf.RoundToInt(damage * Random.Range(0.8f, 1.3f));
            HPnow -= damage;
            ChangeState(EnemyState.TakeDamage, true);
            if (HPnow <= 0f)
            {
                HPnow = 0f;
                ChangeState(EnemyState.Die, true);
            }
            else
            {
                ApplyKnockback(attacker != null ? attacker : player);
            }
            ShowDamageUI(damage);
            spriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new HitFeedbackEvent(0.045f, 0.18f, 0.12f));

        }


        void ApplyKnockback(GameObject attacker)
        {
            if (!CanBeKnockedBack || rb == null || attacker == null) return;

            float dir = transform.position.x >= attacker.transform.position.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * knockbackForce, rb.linearVelocity.y);
            knockbackUntil = Time.time + knockbackTime;
        }

        void ShowDamageUI(float damage)
        {
            if (Slider != null) Slider.value = HPnow / HPmax;
            if (textPrefab == null || text == null) return;


            GameObject go = GameObjectPool.Get(textPrefab, text.position, Quaternion.identity, text.parent);
            go.transform.localScale = text.localScale;

            string txt = "-" + damage.ToString();

            var tmp = go.GetComponent<TMPro.TMP_Text>();
            if (tmp == null) tmp = go.GetComponentInChildren<TMPro.TMP_Text>();
            if (tmp != null) { tmp.text = txt; return; }

            var ui = go.GetComponent<UnityEngine.UI.Text>();
            if (ui != null) { ui.text = txt; return; }


        }
        public void DeadDrop()
        {
            if (Drop1 != null && Random.Range(0, 100) > 20)
                GameObjectPool.Get(Drop1, transform.position, transform.rotation);

            if (Drop2 != null && Random.Range(0, 100) >= 50)
                GameObjectPool.Get(Drop2, transform.position, transform.rotation);

            if (Drop3 != null && Random.Range(0, 100) >= 90)
                GameObjectPool.Get(Drop3, transform.position, transform.rotation);
        }

    }
}
