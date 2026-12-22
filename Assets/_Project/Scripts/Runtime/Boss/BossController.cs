using Demo.Core;
using UnityEngine;
namespace Demo
{
    public enum BossState { Idle, Pursuit, Attack, Skill, TakeDamage, Die }
    // 独立 Boss 控制器：直接实现 IDamageable，自带独立 StateMachine 与二阶段狂暴变招
    public class BossController : MonoBehaviour, IDamageable
    {
        internal static readonly int HashIsRun = Animator.StringToHash("Isrun");
        internal static readonly int HashIsAttack = Animator.StringToHash("IsAttack");
        internal static readonly int HashIsSkill = Animator.StringToHash("IsSkill");
        internal static readonly int HashIsTakeDmg = Animator.StringToHash("IsTakeDmg");
        internal static readonly int HashIsDie = Animator.StringToHash("IsDie");
        internal static readonly int HashAnimSpeed = Animator.StringToHash("AnimSpeed");
        internal static readonly int HashIdleState = Animator.StringToHash("Idle");
        internal static readonly int HashMoveState = Animator.StringToHash("Move");
        internal static readonly int HashAttackState = Animator.StringToHash("Attack");
        internal static readonly int HashSkillState = Animator.StringToHash("Skill");
        internal static readonly int HashTakeDmgState = Animator.StringToHash("TakeDmg");
        internal static readonly int HashDeadState = Animator.StringToHash("Dead");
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
        public float phase2HpRatio = 0.5f, phase2SpeedMultiplier = 1.35f, phase2AttackSpeedMultiplier = 1.3f, phase2SkillInterval = 3.6f, phase2SkillDamageMultiplier = 1.2f;
        public Color phase2TintColor = new Color(1f, 0.58f, 0.58f, 1f);
        public float phase2TransitionDuration = 0.55f, phase2DoubleSlashLungeSpeed = 7.5f, phase2SkillPillarInterval = 0.26f;
        public int phase2SkillPillarCount = 3;
        public BossState currentState = BossState.Idle;
        public int CurrentPhase { get; private set; } = 1;
        public bool IsPhase2 => CurrentPhase >= 2;
        public bool IsDead => currentState == BossState.Die;
        internal bool IsTransitioningPhase { get; private set; }
        internal float EffectiveSpeed => IsPhase2 ? speed * phase2SpeedMultiplier : speed;
        internal float EffectiveAttackSpeed => IsPhase2 ? phase2AttackSpeedMultiplier : 1f;
        internal float EffectiveSkillInterval => IsPhase2 ? phase2SkillInterval : skillInterval;
        internal float EffectiveSkillDamage => IsPhase2 ? Mathf.Round(skillDamage * phase2SkillDamageMultiplier) : skillDamage;
        internal float LungeVelocityX;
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
        private float lastSkillTime = -999f, _phase2TransitionTimer;
        private int _phase1HitCount;
        private Vector3 skillAimPos, _baseScale;
        internal bool CanMove { get => canMove; set => canMove = value; }
        internal bool IsRight => isright;
        internal Transform PlayerTarget { get => playerTarget; set => playerTarget = value; }
        protected virtual void Awake()
        {
            _baseScale = transform.localScale;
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
            CurrentPhase = 1;
            IsTransitioningPhase = false;
            _phase1HitCount = 0;
            isright = !spriteFacesLeft;
            SetDir(isright);
            if (animator != null) animator.SetFloat(HashAnimSpeed, 1f);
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
            if (cfg.phase2HpRatio > 0f) phase2HpRatio = cfg.phase2HpRatio;
            if (cfg.phase2SpeedMultiplier > 0f) phase2SpeedMultiplier = cfg.phase2SpeedMultiplier;
            if (cfg.phase2AttackSpeedMultiplier > 0f) phase2AttackSpeedMultiplier = cfg.phase2AttackSpeedMultiplier;
            if (cfg.phase2SkillInterval > 0f) phase2SkillInterval = cfg.phase2SkillInterval;
            if (cfg.phase2SkillDamageMultiplier > 0f) phase2SkillDamageMultiplier = cfg.phase2SkillDamageMultiplier;
        }
        private void Update()
        {
            if (IsTransitioningPhase && !IsDead)
            {
                _phase2TransitionTimer -= Time.deltaTime;
                float t = 1f - Mathf.Clamp01(_phase2TransitionTimer / Mathf.Max(0.01f, phase2TransitionDuration));
                float pulse = 1f + Mathf.Sin(t * Mathf.PI) * 0.12f;
                transform.localScale = _baseScale * pulse;
                if (_phase2TransitionTimer <= 0f)
                {
                    IsTransitioningPhase = false;
                    transform.localScale = _baseScale;
                    if (!TargetLost()) ChangeState(BossState.Pursuit, true);
                }
                return;
            }
            StateMachine?.Update();
        }
        private void FixedUpdate()
        {
            if (rb == null) return;
            if (Mathf.Abs(LungeVelocityX) > 0.01f) { rb.linearVelocityX = LungeVelocityX; return; }
            rb.linearVelocityX = canMove ? (isright ? 1 : -1) * EffectiveSpeed : 0f;
        }
        public void ChangeState(BossState newState, bool force = false)
        {
            if (newState == currentState || currentState == BossState.Die) return;
            if (IsTransitioningPhase && newState != BossState.Die && newState != BossState.Idle) return;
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
        internal bool CanUseSkill() => Time.time - lastSkillTime >= EffectiveSkillInterval;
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
            if (currentState == BossState.Idle && !IsTransitioningPhase) ChangeState(BossState.Pursuit);
        }
        public void OnPlayerExitedArena()
        {
            ClearPlayerTarget();
            if (currentState == BossState.Pursuit) ChangeState(BossState.Idle);
        }
        private void StartBattle() { if (battleStarted || IsDead) return; battleStarted = true; EventCenter.Publish(new BossBattleStartedEvent(bossDisplayName, HPnow, HPmax)); }
        private void TriggerPhase2()
        {
            CurrentPhase = 2;
            IsTransitioningPhase = true;
            _phase2TransitionTimer = phase2TransitionDuration;
            CanMove = false;
            LungeVelocityX = 0f;
            ChangeState(BossState.Idle, true);
            if (animator != null) animator.SetFloat(HashAnimSpeed, EffectiveAttackSpeed);
            if (SpriteHitFlash != null) { SpriteHitFlash.SetBaseColor(phase2TintColor); SpriteHitFlash.TriggerFlash(0.16f); }
            else if (spriteRenderer != null) spriteRenderer.color = phase2TintColor;
            AudioClip roar = skillCastSound != null ? skillCastSound : attackSound;
            if (SoundManager.instance != null && roar != null) SoundManager.instance.PlaySFX(roar, 1f, 0.70f, 0.76f);
            EventCenter.Publish(new HitFeedbackEvent(0.08f, 0.45f, 0.28f));
            EventCenter.Publish(new BossPhaseChangedEvent(2, $"{bossDisplayName} · 狂暴"));
            lastSkillTime = -999f;
        }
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
            if (HPnow <= 0f) { transform.localScale = _baseScale; IsTransitioningPhase = false; ChangeState(BossState.Die, true); return; }
            if (!IsPhase2 && HPnow <= HPmax * phase2HpRatio) { TriggerPhase2(); return; }
            // 转阶段/出招期间以及二阶段全程霸体，防止被连续轻击无限打断
            if (IsTransitioningPhase || currentState == BossState.Attack || currentState == BossState.Skill || IsPhase2) return;
            _phase1HitCount++;
            if (_phase1HitCount >= 3) { _phase1HitCount = 0; ChangeState(BossState.TakeDamage, true); }
        }
        public void PlayAttackSound() => PlayAttackSound(0.95f, 1.05f);
        internal void PlayAttackSound(float minPitch, float maxPitch)
        {
            if (currentState == BossState.Attack && SoundManager.instance != null && attackSound != null)
                SoundManager.instance.PlaySFX(attackSound, 1f, minPitch, maxPitch);
        }
        internal void ResetActionTriggers()
        {
            if (animator == null) return;
            animator.ResetTrigger(HashIsAttack);
            animator.ResetTrigger(HashIsSkill);
            animator.ResetTrigger(HashIsTakeDmg);
        }
        public void AttackBox()
        {
            if (currentState != BossState.Attack || TargetLost() || EnemyAttackBox == null) return;
            Transform point = isright ? attackPoint : attackPoint1;
            if (point == null) return;
            GameObject go = GameObjectPool.Get(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            EnemyAttackbox bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) { bx.attacker = gameObject; bx.destroyTime = bx.DefaultDestroyTime / EffectiveAttackSpeed; }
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
            if (eff != null) { eff.damage = EffectiveSkillDamage; eff.attacker = gameObject; }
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