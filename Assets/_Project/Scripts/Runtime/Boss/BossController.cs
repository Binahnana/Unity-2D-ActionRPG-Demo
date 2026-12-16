using Demo.Core;
using UnityEngine;

namespace Demo
{
    public enum BossState
    {
        Idle,
        Pursuit,
        Attack,
        Skill,
        TakeDamage,
        Die
    }

    /// <summary>
    /// 独立 Boss 控制器：直接继承 MonoBehaviour 并实现 IDamageable，不依赖 EnemyController。
    /// 自带独立 StateMachine 与 6 个 Boss 专属状态，配置从 Enemies.json 的 enemyId 读取。
    /// </summary>
    public class BossController : MonoBehaviour, IDamageable
    {
        [Header("Boss 基础信息")]
        public string enemyId = "boss";
        public string bossDisplayName = "暗影领主";
        public float HPmax = 500f;
        public float HPnow;
        public float speed = 3.5f;
        public float Attacklength = 3f;
        public float attackDelay = 0.5f;
        public float attackTime = 1.25f;
        public float hurtTime = 0.3f;
        public float dieTime = 2f;
        public bool spriteFacesLeft = true;

        [Header("组件引用")]
        public Animator animator;
        public Rigidbody2D rb;
        public GameObject EnemyAttackBox;
        public AudioClip attackSound;
        public float attackSoundDelay = -1f;
        public Transform attackPoint;
        public Transform attackPoint1;
        public RectTransform text;
        public GameObject textPrefab;

        [Header("Boss 技能")]
        public AudioClip skillCastSound;
        public GameObject SkillEffect;
        public float skillDamage = 35f;
        public float skillEffectHeight = 1.5f;
        public float skillDelay = 0.6f;
        public float skillAimLockDelay = 0f;
        public float skillTime = 1.125f;
        public float skillInterval = 6f;
        public float skillRange = 18f;

        public BossState currentState = BossState.Idle;
        public bool IsDead => currentState == BossState.Die;

        public StateMachine StateMachine { get; private set; }
        public SpriteHitFlash SpriteHitFlash { get; private set; }

        protected BossStateBase IdleState { get; private set; }
        protected BossStateBase PursuitState { get; private set; }
        protected BossStateBase AttackState { get; private set; }
        protected BossStateBase SkillState { get; private set; }
        protected BossStateBase TakeDamageState { get; private set; }
        protected BossStateBase DieState { get; private set; }

        private SpriteRenderer spriteRenderer;
        private bool isright;
        private bool canMove = true;
        private bool battleStarted;
        private GameObject playerGo;
        private Transform playerTarget;
        private PlayerController playerScript;

        private float lastSkillTime = -999f;
        private Vector3 skillAimPos;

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
            IdleState = new BossIdleState(this, StateMachine);
            PursuitState = new BossPursuitState(this, StateMachine);
            AttackState = new BossAttackState(this, StateMachine);
            SkillState = new BossSkillState(this, StateMachine);
            TakeDamageState = new BossTakeDamageState(this, StateMachine);
            DieState = new BossDieState(this, StateMachine);

            spriteRenderer = GetComponent<SpriteRenderer>();
            SpriteHitFlash = GetComponent<SpriteHitFlash>();
            if (SpriteHitFlash == null) SpriteHitFlash = GetComponentInChildren<SpriteHitFlash>();
            if (animator == null) animator = GetComponent<Animator>();
            if (rb == null) rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            ApplyConfig();
            HPnow = HPmax;
            isright = !spriteFacesLeft;
            SetDir(isright);
            StateMachine.Initialize(IdleState);
        }

        /// <summary>
        /// 从 Enemies.json 读取当前 enemyId 对应的 Boss 数值并写入组件字段（标准参考范例）。
        /// </summary>
        public void ApplyConfig()
        {
            if (GameManager.Instance == null || GameManager.Instance.EnemyConfigs == null || string.IsNullOrEmpty(enemyId))
                return;

            EnemyConfig cfg = GameManager.Instance.EnemyConfigs.GetById(enemyId);
            if (cfg == null)
            {
                Debug.LogWarning($"[BossController] 找不到 enemyId = {enemyId} 的怪物配置，保留 Inspector 上的数值。");
                return;
            }

            bossDisplayName = cfg.displayName;
            HPmax = cfg.hpMax;
            speed = cfg.speed;
            Attacklength = cfg.attackLength;
            attackDelay = cfg.attackDelay;
            attackTime = cfg.attackTime;
            hurtTime = cfg.hurtTime;
            dieTime = cfg.dieTime;
            skillDamage = cfg.skillDamage;
            skillDelay = cfg.skillDelay;
            skillTime = cfg.skillTime;
            skillInterval = cfg.skillInterval;
            skillRange = cfg.skillRange;
        }

        private void Update()
        {
            StateMachine?.Update();
        }

        private void FixedUpdate()
        {
            if (rb == null) return;
            if (canMove)
            {
                rb.linearVelocityX = (isright ? 1 : -1) * speed;
            }
            else
            {
                rb.linearVelocityX = 0f;
            }
        }

        public void ChangeState(BossState newState, bool force = false)
        {
            if (newState == currentState) return;
            if (currentState == BossState.Die) return;
            if (!force && (currentState == BossState.Attack || currentState == BossState.Skill)) return;

            BossStateBase target = ResolveState(newState);
            if (target == null) return;

            StateMachine.ChangeState(target);
        }

        private BossStateBase ResolveState(BossState state)
        {
            switch (state)
            {
                case BossState.Idle: return IdleState;
                case BossState.Pursuit: return PursuitState;
                case BossState.Attack: return AttackState;
                case BossState.Skill: return SkillState;
                case BossState.TakeDamage: return TakeDamageState;
                case BossState.Die: return DieState;
                default: return null;
            }
        }

        internal void SetDir(bool toRight)
        {
            isright = toRight;
            if (spriteRenderer != null)
                spriteRenderer.flipX = spriteFacesLeft ? isright : !isright;
        }

        internal void ClearPlayerTarget()
        {
            playerGo = null;
            playerTarget = null;
            playerScript = null;
        }

        private void AcquirePlayer(GameObject go, PlayerController pc)
        {
            if (go == null || pc == null || pc.IsDead) return;
            playerGo = go;
            playerTarget = go.transform;
            playerScript = pc;
            SetDir(go.transform.position.x >= transform.position.x);
        }

        internal bool TargetLost()
        {
            if (playerTarget == null) return true;
            if (playerScript == null && playerGo != null)
                playerScript = playerGo.GetComponent<PlayerController>();
            return playerScript != null && playerScript.IsDead;
        }

        internal bool CanUseSkill()
        {
            return Time.time - lastSkillTime >= skillInterval;
        }

        internal void MarkSkillUsed()
        {
            lastSkillTime = Time.time;
        }

        internal bool IsPlayerInSkillRange()
        {
            if (skillRange <= 0f) return true;
            Transform target = playerTarget;
            if (target == null) return false;
            return Mathf.Abs(target.position.x - transform.position.x) <= skillRange;
        }

        /// <summary>
        /// 由 BossTriggerZone 在玩家进入战斗区域时调用：登记目标并在首次进入时唤醒开战。
        /// </summary>
        public void OnPlayerEnteredArena(GameObject playerGo)
        {
            if (IsDead || playerGo == null) return;
            var pc = playerGo.GetComponent<PlayerController>();
            if (pc == null || pc.IsDead) return;

            AcquirePlayer(playerGo, pc);
            if (!battleStarted) StartBattle();
            if (currentState == BossState.Idle) ChangeState(BossState.Pursuit);
        }

        /// <summary>
        /// 由 BossTriggerZone 在玩家离开战斗区域时调用：清空目标，追击态立即回到原地待机。
        /// </summary>
        public void OnPlayerExitedArena()
        {
            ClearPlayerTarget();
            if (currentState == BossState.Pursuit) ChangeState(BossState.Idle);
        }

        private void StartBattle()
        {
            if (battleStarted || IsDead) return;
            battleStarted = true;
            EventCenter.Publish(new BossBattleStartedEvent(bossDisplayName, HPnow, HPmax));
        }

        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (IsDead) return;

            if (attacker != null)
            {
                var pc = attacker.GetComponent<PlayerController>();
                if (pc != null && !pc.IsDead) AcquirePlayer(attacker, pc);
            }

            // 尚未开战就被远程/先手攻击到时，自动唤醒开战（先广播开战，再广播本次扣血）
            if (!battleStarted) StartBattle();

            damage = Mathf.RoundToInt(damage * Random.Range(0.8f, 1.3f));
            HPnow = Mathf.Max(0f, HPnow - damage);

            SpriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new BossHpChangedEvent(HPnow, HPmax));
            EventCenter.Publish(new HitFeedbackEvent(0.055f, 0.22f, 0.12f));
            ShowDamageUI(damage);

            if (HPnow <= 0f)
            {
                ChangeState(BossState.Die, true);
            }
            else
            {
                ChangeState(BossState.TakeDamage, true);
            }
        }

        public void PlayAttackSound()
        {
            if (currentState != BossState.Attack) return;
            if (SoundManager.instance != null && attackSound != null)
                SoundManager.instance.PlaySFX(attackSound, 1f, 0.95f, 1.05f);
        }

        public void AttackBox()
        {
            if (currentState != BossState.Attack) return;
            if (TargetLost()) return;
            if (EnemyAttackBox == null) return;

            Transform point = isright ? attackPoint : attackPoint1;
            if (point == null) return;

            GameObject go = GameObjectPool.Get(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            var bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) bx.attacker = gameObject;
        }

        public void ChangeAttackToPursuit()
        {
            ChangeState(BossState.Pursuit, true);
        }

        public void ChangeTakeDamageToPursuit()
        {
            ChangeState(BossState.Pursuit);
        }

        internal void LockSkillAim()
        {
            skillAimPos = AimAtPlayer();
        }

        private Vector3 AimAtPlayer()
        {
            if (playerTarget == null) return transform.position;
            var pc = playerTarget.GetComponent<Collider2D>();
            return pc != null ? pc.bounds.center : playerTarget.position;
        }

        public void ChangeSkillToPursuit()
        {
            ChangeState(BossState.Pursuit, true);
        }

        public void SpawnSkillEffect()
        {
            if (currentState != BossState.Skill) return;
            if (SkillEffect == null)
            {
                Debug.LogError("BossController.SkillEffect 没有赋值，技能放不出特效！");
                return;
            }

            Vector3 pos = skillAimPos + Vector3.up * skillEffectHeight;
            GameObject go = GameObjectPool.Get(SkillEffect, pos, Quaternion.identity);
            go.transform.localScale = Vector3.one;

            var eff = go.GetComponent<BossSkillEffect>();
            if (eff != null)
            {
                eff.damage = skillDamage;
                eff.attacker = gameObject;
            }
        }

        private void ShowDamageUI(float damage)
        {
            if (textPrefab == null || text == null) return;

            GameObject go = GameObjectPool.Get(textPrefab, text.position, Quaternion.identity, text.parent);
            go.transform.localScale = text.localScale;

            string txt = "-" + damage.ToString();

            var tmp = go.GetComponent<TMPro.TMP_Text>();
            if (tmp == null) tmp = go.GetComponentInChildren<TMPro.TMP_Text>();
            if (tmp != null) { tmp.text = txt; return; }

            var ui = go.GetComponent<UnityEngine.UI.Text>();
            if (ui != null) { ui.text = txt; }
        }
    }
}
