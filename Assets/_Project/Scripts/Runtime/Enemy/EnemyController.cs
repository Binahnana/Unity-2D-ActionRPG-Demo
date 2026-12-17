using Demo.Core;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public enum EnemyState { Idle, Move, Pursuit, Attack, TakeDamage, Die, Skill }
    public abstract class EnemyController : MonoBehaviour, IDamageable
    {
        public Transform left, right, attackPoint, attackPoint1;
        public string enemyId;
        public float HPmax = 100f, HPnow;
        public Slider Slider;
        public Animator animator;
        public Rigidbody2D rb;
        public EnemyState currentState = EnemyState.Move;
        public bool IsDead => currentState == EnemyState.Die;
        public float speed = 2f, Attacklength = 1, attackDelay = 0.7f, attackTime = 1f, hurtTime = 0.667f, dieTime = 2f, knockbackForce = 9f, knockbackTime = 0.18f;
        public GameObject EnemyAttackBox;
        public AudioClip attackSound;
        public float attackSoundDelay = -1f;
        public bool spriteFacesLeft = false;
        public GameObject player;
        public RectTransform text;
        public GameObject textPrefab;
        public GameObject Drop1, Drop2, Drop3;
        private SpriteRenderer spriteRenderer;
        private SpriteHitFlash spriteHitFlash;
        private Collider2D detectCollider;
        private bool isright = true;
        private float knockbackUntil;
        protected bool canMove = true;
        protected Transform playerTarget;
        private PlayerController playerScript;
        public StateMachine StateMachine { get; private set; }
        protected EnemyStateBase IdleState { get; private set; }
        protected EnemyStateBase MoveState { get; private set; }
        protected EnemyStateBase PursuitState { get; private set; }
        protected EnemyStateBase AttackState { get; private set; }
        protected EnemyStateBase TakeDamageState { get; private set; }
        protected EnemyStateBase DieState { get; private set; }
        protected bool IsInKnockback => Time.time < knockbackUntil;
        protected virtual bool CanBeKnockedBack => true;
        internal bool CanMove { get => canMove; set => canMove = value; }
        internal bool IsRight => isright;
        internal Transform PlayerTarget { get => playerTarget; set => playerTarget = value; }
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
        private void Start()
        {
            ApplyConfig();
            spriteRenderer = GetComponent<SpriteRenderer>();
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
                if (c.isTrigger) { detectCollider = c; break; }
            currentState = EnemyState.Move;
            SetDir(isright);
            StateMachine.Initialize(MoveState);
            HPnow = HPmax;
        }
        protected virtual void ApplyConfig()
        {
            if (GameManager.Instance == null || GameManager.Instance.EnemyConfigs == null || string.IsNullOrEmpty(enemyId)) return;
            EnemyConfig cfg = GameManager.Instance.EnemyConfigs.GetById(enemyId);
            if (cfg == null) { Debug.LogWarning($"[EnemyController] 找不到 enemyId = {enemyId} 的怪物配置，保留 Inspector 数值。"); return; }
            HPmax = cfg.hpMax; speed = cfg.speed; Attacklength = cfg.attackLength; attackDelay = cfg.attackDelay; attackTime = cfg.attackTime;
            hurtTime = cfg.hurtTime; dieTime = cfg.dieTime; knockbackForce = cfg.knockbackForce; knockbackTime = cfg.knockbackTime;
        }
        private void Update() => StateMachine?.Update();
        protected virtual void FixedUpdate()
        {
            if (Time.time < knockbackUntil) return;
            rb.linearVelocityX = canMove ? (isright ? 1 : -1) * speed : 0;
        }
        public virtual bool HasReachedPatrolPoint() =>
            isright ? right != null && transform.position.x >= right.position.x
                    : left != null && transform.position.x <= left.position.x;
        public virtual bool IsInAttackRange(Transform target) =>
            target != null && Mathf.Abs(target.position.x - transform.position.x) <= Attacklength;
        public virtual void ChangeState(EnemyState newState, bool force = false)
        {
            if (newState == currentState || currentState == EnemyState.Die) return;
            if (!force && currentState == EnemyState.Attack) return;
            EnemyStateBase target = newState switch
            {
                EnemyState.Idle => IdleState,
                EnemyState.Move => MoveState,
                EnemyState.Pursuit => PursuitState,
                EnemyState.Attack => AttackState,
                EnemyState.TakeDamage => TakeDamageState,
                EnemyState.Die => DieState,
                _ => null
            };
            if (target != null) StateMachine.ChangeState(target);
        }
        public void PlayAttackSound()
        {
            if (currentState == EnemyState.Attack && SoundManager.instance != null && attackSound != null)
                SoundManager.instance.PlaySFX(attackSound, 1f, 0.95f, 1.05f);
        }
        public void AttackBox()
        {
            if (currentState != EnemyState.Attack || TargetLost()) return;
            Transform point = isright ? attackPoint : attackPoint1;
            GameObject go = GameObjectPool.Get(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            EnemyAttackbox bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) bx.attacker = gameObject;
        }
        internal bool TargetLost()
        {
            if (playerTarget == null) return true;
            if (playerScript == null && player != null) playerScript = player.GetComponent<PlayerController>();
            return playerScript != null && playerScript.IsDead;
        }
        public void ChangeIdleToMove() { SetDir(!isright); ChangeState(EnemyState.Move); }
        public void ChangeAttackToPursuit() => ChangeState(EnemyState.Pursuit, true);
        public void ChangeTakeDamageToPursuit() => ChangeState(EnemyState.Pursuit);
        public void findplayer(GameObject mainplayer)
        {
            player = mainplayer;
            playerTarget = mainplayer != null ? mainplayer.transform : null;
            playerScript = mainplayer != null ? mainplayer.GetComponent<PlayerController>() : null;
            ChangeState(EnemyState.Pursuit);
        }
        public void playerout() { playerTarget = null; ChangeState(EnemyState.Move); }
        internal void SetDir(bool toRight)
        {
            isright = toRight;
            spriteRenderer.flipX = spriteFacesLeft ? isright : !isright;
            if (detectCollider == null) return;
            Transform t = detectCollider.transform;
            float sign = isright ? 1f : -1f;
            t.localPosition = new Vector3(Mathf.Abs(t.localPosition.x) * sign, t.localPosition.y, t.localPosition.z);
            t.localScale = new Vector3(Mathf.Abs(t.localScale.x) * sign, t.localScale.y, t.localScale.z);
        }
        public void AcquireAttacker(GameObject attacker)
        {
            if (attacker == null || currentState == EnemyState.Die) return;
            PlayerController ps = attacker.GetComponent<PlayerController>();
            if (ps == null || ps.IsDead) return;
            player = attacker;
            playerTarget = attacker.transform;
            playerScript = ps;
            SetDir(attacker.transform.position.x >= transform.position.x);
        }
        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (currentState == EnemyState.Die) return;
            GameObject source = attacker != null ? attacker : player;
            AcquireAttacker(source);
            damage = Mathf.RoundToInt(damage * Random.Range(0.8f, 1.3f));
            HPnow -= damage;
            ChangeState(EnemyState.TakeDamage, true);
            if (HPnow <= 0f) { HPnow = 0f; ChangeState(EnemyState.Die, true); }
            else ApplyKnockback(source);
            ShowDamageUI(damage);
            spriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new HitFeedbackEvent(0.045f, 0.18f, 0.12f));
        }
        private void ApplyKnockback(GameObject attacker)
        {
            if (!CanBeKnockedBack || rb == null || attacker == null) return;
            float dir = transform.position.x >= attacker.transform.position.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * knockbackForce, rb.linearVelocity.y);
            knockbackUntil = Time.time + knockbackTime;
        }
        private void ShowDamageUI(float damage)
        {
            if (Slider != null) Slider.value = HPnow / HPmax;
            if (textPrefab == null || text == null) return;
            GameObject go = GameObjectPool.Get(textPrefab, text.position, Quaternion.identity, text.parent);
            go.transform.localScale = text.localScale;
            string txt = "-" + damage;
            TMPro.TMP_Text tmp = go.GetComponent<TMPro.TMP_Text>();
            if (tmp == null) tmp = go.GetComponentInChildren<TMPro.TMP_Text>();
            if (tmp != null) { tmp.text = txt; return; }
            UnityEngine.UI.Text ui = go.GetComponent<UnityEngine.UI.Text>();
            if (ui != null) ui.text = txt;
        }
        public void DeadDrop()
        {
            if (Drop1 != null && Random.Range(0, 100) > 20) GameObjectPool.Get(Drop1, transform.position, transform.rotation);
            if (Drop2 != null && Random.Range(0, 100) >= 50) GameObjectPool.Get(Drop2, transform.position, transform.rotation);
            if (Drop3 != null && Random.Range(0, 100) >= 90) GameObjectPool.Get(Drop3, transform.position, transform.rotation);
        }
    }
}
