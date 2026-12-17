using Demo.Core;
using UnityEngine;
namespace Demo
{
    public enum BossState { Idle, Pursuit, Attack, Skill, TakeDamage, Die }
    // 独立 Boss 控制器：直接实现 IDamageable，自带独立 StateMachine 与 6 个专属状态
    public class BossController : MonoBehaviour, IDamageable
    {
        public string enemyId = "boss";
        public string bossDisplayName = "暗影领主";
        public float HPmax = 500f, HPnow;
        public float speed = 3.5f, Attacklength = 3f, attackDelay = 0.5f, attackTime = 1.25f, hurtTime = 0.3f, dieTime = 2f;
        public bool spriteFacesLeft = true;
        public Animator animator;
        public Rigidbody2D rb;
        public GameObject EnemyAttackBox;
        public AudioClip attackSound;
        public float attackSoundDelay = -1f;
        public Transform attackPoint, attackPoint1;
        public RectTransform text;
        public GameObject textPrefab;
        public AudioClip skillCastSound;
        public GameObject SkillEffect;
        public float skillDamage = 35f, skillEffectHeight = 1.5f, skillDelay = 0.6f, skillAimLockDelay = 0f, skillTime = 1.125f, skillInterval = 6f, skillRange = 18f;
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
        private bool isright, canMove = true, battleStarted;
        private GameObject playerGo;
        private Transform playerTarget;
        private PlayerController playerScript;
        private float lastSkillTime = -999f;
        private Vector3 skillAimPos;
        internal bool CanMove { get => canMove; set => canMove = value; }
        internal bool IsRight => isright;
        internal Transform PlayerTarget { get => playerTarget; set => playerTarget = value; }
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
        public void ApplyConfig()
        {
            if (GameManager.Instance == null || GameManager.Instance.EnemyConfigs == null || string.IsNullOrEmpty(enemyId)) return;
            EnemyConfig cfg = GameManager.Instance.EnemyConfigs.GetById(enemyId);
            if (cfg == null) { Debug.LogWarning($"[BossController] 找不到 enemyId = {enemyId} 的怪物配置，保留 Inspector 数值。"); return; }
            bossDisplayName = cfg.displayName; HPmax = cfg.hpMax; speed = cfg.speed; Attacklength = cfg.attackLength;
            attackDelay = cfg.attackDelay; attackTime = cfg.attackTime; hurtTime = cfg.hurtTime; dieTime = cfg.dieTime;
            skillDamage = cfg.skillDamage; skillDelay = cfg.skillDelay; skillTime = cfg.skillTime; skillInterval = cfg.skillInterval; skillRange = cfg.skillRange;
        }
        private void Update() => StateMachine?.Update();
        private void FixedUpdate()
        {
            if (rb == null) return;
            rb.linearVelocityX = canMove ? (isright ? 1 : -1) * speed : 0f;
        }
        public void ChangeState(BossState newState, bool force = false)
        {
            if (newState == currentState || currentState == BossState.Die) return;
            if (!force && (currentState == BossState.Attack || currentState == BossState.Skill)) return;
            BossStateBase target = newState switch
            {
                BossState.Idle => IdleState,
                BossState.Pursuit => PursuitState,
                BossState.Attack => AttackState,
                BossState.Skill => SkillState,
                BossState.TakeDamage => TakeDamageState,
                BossState.Die => DieState,
                _ => null
            };
            if (target != null) StateMachine.ChangeState(target);
        }
        internal void SetDir(bool toRight)
        {
            isright = toRight;
            if (spriteRenderer != null) spriteRenderer.flipX = spriteFacesLeft ? isright : !isright;
        }
        internal void ClearPlayerTarget() { playerGo = null; playerTarget = null; playerScript = null; }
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
            if (playerScript == null && playerGo != null) playerScript = playerGo.GetComponent<PlayerController>();
            return playerScript != null && playerScript.IsDead;
        }
        internal bool CanUseSkill() => Time.time - lastSkillTime >= skillInterval;
        internal void MarkSkillUsed() => lastSkillTime = Time.time;
        internal bool IsPlayerInSkillRange() =>
            skillRange <= 0f || (playerTarget != null && Mathf.Abs(playerTarget.position.x - transform.position.x) <= skillRange);
        public void OnPlayerEnteredArena(GameObject playerGo)
        {
            if (IsDead || playerGo == null) return;
            PlayerController pc = playerGo.GetComponent<PlayerController>();
            if (pc == null || pc.IsDead) return;
            AcquirePlayer(playerGo, pc);
            if (!battleStarted) StartBattle();
            if (currentState == BossState.Idle) ChangeState(BossState.Pursuit);
        }
        public void OnPlayerExitedArena()
        {
            ClearPlayerTarget();
            if (currentState == BossState.Pursuit) ChangeState(BossState.Idle);
        }
        private void StartBattle() { if (battleStarted || IsDead) return; battleStarted = true; EventCenter.Publish(new BossBattleStartedEvent(bossDisplayName, HPnow, HPmax)); }
        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (IsDead) return;
            if (attacker != null && attacker.GetComponent<PlayerController>() is PlayerController pc && !pc.IsDead) AcquirePlayer(attacker, pc);
            if (!battleStarted) StartBattle();
            damage = Mathf.RoundToInt(damage * Random.Range(0.8f, 1.3f));
            HPnow = Mathf.Max(0f, HPnow - damage);
            SpriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new BossHpChangedEvent(HPnow, HPmax));
            EventCenter.Publish(new HitFeedbackEvent(0.055f, 0.22f, 0.12f));
            ShowDamageUI(damage);
            ChangeState(HPnow <= 0f ? BossState.Die : BossState.TakeDamage, true);
        }
        public void PlayAttackSound()
        {
            if (currentState == BossState.Attack && SoundManager.instance != null && attackSound != null)
                SoundManager.instance.PlaySFX(attackSound, 1f, 0.95f, 1.05f);
        }
        public void AttackBox()
        {
            if (currentState != BossState.Attack || TargetLost() || EnemyAttackBox == null) return;
            Transform point = isright ? attackPoint : attackPoint1;
            if (point == null) return;
            GameObject go = GameObjectPool.Get(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            EnemyAttackbox bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) bx.attacker = gameObject;
        }
        public void ChangeAttackToPursuit() => ChangeState(BossState.Pursuit, true);
        public void ChangeTakeDamageToPursuit() => ChangeState(BossState.Pursuit);
        internal void LockSkillAim() => skillAimPos = AimAtPlayer();
        private Vector3 AimAtPlayer()
        {
            if (playerTarget == null) return transform.position;
            Collider2D col = playerTarget.GetComponent<Collider2D>();
            return col != null ? col.bounds.center : playerTarget.position;
        }
        public void ChangeSkillToPursuit() => ChangeState(BossState.Pursuit, true);
        public void SpawnSkillEffect()
        {
            if (currentState != BossState.Skill) return;
            if (SkillEffect == null) { Debug.LogError("BossController.SkillEffect 没有赋值，技能放不出特效！"); return; }
            GameObject go = GameObjectPool.Get(SkillEffect, skillAimPos + Vector3.up * skillEffectHeight, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            BossSkillEffect eff = go.GetComponent<BossSkillEffect>();
            if (eff != null) { eff.damage = skillDamage; eff.attacker = gameObject; }
        }
        private void ShowDamageUI(float damage)
        {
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
    }
}
