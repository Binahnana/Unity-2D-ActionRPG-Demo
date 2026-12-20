using Demo.Core;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public enum PlayerState { Idle, Run, Jump, Dash, Attack, Defend, TakeDamage, Dead }
    public class PlayerController : MonoBehaviour, IDamageable
    {
        public PlayerState playerState = PlayerState.Idle;
        public float movespeed;
        public Slider Slider;
        public Rigidbody2D rb;
        public Animator Animator;
        public bool Isleft = true;
        public SpriteRenderer spriteRenderer;
        public SpriteHitFlash spriteHitFlash;
        public float HPmax = 100f;
        public float HPnow;
        internal float XInput;
        internal bool Isdead;
        public bool IsDead => Isdead;
        public float jumpVelocity = 11.5f, groundCheckDepth = 0.14f, maxJumpTime = 3f;
        public KeyCode dashKey = KeyCode.LeftShift;
        public float dashlength = 15f, dashTime = 0.2f, dashCooldown = 0.5f;
        public AudioClip attackSound, hitSound, jumpSound, landSound, dashSound, defendSound, takeDamageSound, deathSound, runSound;
        [Range(0f, 1f)] public float runSoundVolume = 0.65f;
        public float takeDamageTime = 0.4f;
        public bool CanAttack = true;
        public float attackDamage = 30f, attackBoxLifetime = 0f;
        public bool lockMoveDuringAttack = true, lockFacingDuringAttack = true;
        [Range(0f, 1f)] public float attackMomentumKeep = 0f;
        public Transform attackPoint, attackPoint1;
        public GameObject attackbox, attackbox1;
        public float defendtime = 1f, defendcooldowntime = 2f;
        public bool candefend = true;
        public float counterDamageMultiplier = 1.5f, countercooldowntime = 3f;
        [Tooltip("留 Nothing = 检测所有层（代码会排除玩家自身）")]
        public LayerMask GroundLayer;
        private readonly Collider2D[] groundHits = new Collider2D[8];
        internal bool IsGrounded = true, counterSwing;
        internal float dashCdEnd;
        private bool groundedNow, airborneFlagSent, wasGrounded = true, Isequip;
        private float counterCdEnd, nextLandSoundTime;
        private string currentequip;
        private Collider2D selfCollider;
        public StateMachine StateMachine { get; private set; }
        internal IState IdleState { get; private set; }
        internal IState RunState { get; private set; }
        internal IState JumpState { get; private set; }
        internal IState DashState { get; private set; }
        internal IState AttackState { get; private set; }
        internal IState DefendState { get; private set; }
        internal IState TakeDamageState { get; private set; }
        internal IState DeadState { get; private set; }
        private void Awake()
        {
            selfCollider = GetComponent<Collider2D>();
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (Animator == null) Animator = GetComponent<Animator>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            StateMachine = new StateMachine();
            IdleState = new PlayerIdleState(this, StateMachine);
            RunState = new PlayerRunState(this, StateMachine);
            JumpState = new PlayerJumpState(this, StateMachine);
            DashState = new PlayerDashState(this, StateMachine);
            AttackState = new PlayerAttackState(this, StateMachine);
            DefendState = new PlayerDefendState(this, StateMachine);
            TakeDamageState = new PlayerTakeDamageState(this, StateMachine);
            DeadState = new PlayerDeadState(this, StateMachine);
            spriteHitFlash = GetComponent<SpriteHitFlash>();
            if (spriteHitFlash == null) spriteHitFlash = GetComponentInChildren<SpriteHitFlash>();
        }
        private void Start()
        {
            playerState = PlayerState.Idle;
            Animator.SetBool("Isrun", false);
            Animator.SetBool("IsAirborne", false);
            CanAttack = true;
            HPnow = HPmax;
            Slider.value = HPnow / HPmax;
            StateMachine.Initialize(IdleState);
        }
        private void Update() { CheckGround(); StateMachine.Update(); UpdateRunLoopSFX(); }
        private void OnDisable() => StopRunLoopSFX();
        private void FixedUpdate() => StateMachine.FixedUpdate();
        private void OnTriggerStay2D(Collider2D collision)
        {
            GameObject go = collision.gameObject;
            if (!go.activeInHierarchy) return;
            string id = go.tag switch
            {
                "Handle" => "handle",
                "HandlePro" => "handlepro",
                "HandleMax" => "handlemax",
                "sword" => "sword",
                "firesword" => "firesword",
                "holysword" => "holysword",
                _ => null
            };
            if (id == null) return;
            EnemyDrop drop = go.GetComponent<EnemyDrop>();
            if (drop != null && !drop.TryClaimPickup()) return;
            GameManager.Instance.AddItem(id);
            GameObjectPool.Release(go);
        }
        internal void SetFacing(float horizontalInput)
        {
            if (horizontalInput > 0f) { Isleft = false; spriteRenderer.flipX = true; }
            else if (horizontalInput < 0f) { Isleft = true; spriteRenderer.flipX = false; }
        }
        internal void ApplyHorizontalMovement() { if (!Isdead) rb.linearVelocity = new Vector2(XInput * movespeed, rb.linearVelocity.y); }
        internal bool CanJump() => !Isdead && IsGrounded && Input.GetKeyDown(KeyCode.Space);
        internal bool CanDash() => !Isdead && Time.time >= dashCdEnd && Input.GetKeyDown(dashKey);
        internal void UpdateRunLoopSFX()
        {
            if (SoundManager.instance == null) return;
            if (playerState == PlayerState.Run && IsGrounded && !Isdead &&
                Mathf.Abs(XInput) > 0.01f && Time.timeScale > 0f && runSound != null)
                SoundManager.instance.PlayLoopSFX(runSound, runSoundVolume);
            else StopRunLoopSFX();
        }
        internal void StopRunLoopSFX() { if (SoundManager.instance != null) SoundManager.instance.StopLoopSFX(runSound); }
        public void ChangeState(PlayerState newState)
        {
            if (StateMachine == null || (StateMachine.CurrentState == DeadState && newState != PlayerState.Dead)) return;
            IState target = newState switch
            {
                PlayerState.Idle => IdleState,
                PlayerState.Run => RunState,
                PlayerState.Jump => JumpState,
                PlayerState.Dash => DashState,
                PlayerState.Attack => AttackState,
                PlayerState.Defend => DefendState,
                PlayerState.TakeDamage => TakeDamageState,
                PlayerState.Dead => DeadState,
                _ => null
            };
            if (target != null) StateMachine.ChangeState(target);
        }
        public void CheckGround()
        {
            if (Isdead) return;
            if (selfCollider == null) selfCollider = GetComponent<Collider2D>();
            if (selfCollider == null) { groundedNow = false; IsGrounded = false; return; }
            Bounds b = selfCollider.bounds;
            Vector2 center = new Vector2(b.center.x, b.min.y - groundCheckDepth * 0.35f);
            Vector2 size = new Vector2(b.size.x * 0.85f, groundCheckDepth);
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(GroundLayer.value == 0 ? ~0 : GroundLayer.value);
            filter.useTriggers = false;
            int hitCount = Physics2D.OverlapBox(center, size, 0f, filter, groundHits);
            groundedNow = false;
            for (int i = 0; i < hitCount; i++)
                if (groundHits[i] != selfCollider) { groundedNow = true; break; }
            if (rb != null && rb.linearVelocity.y > 0.5f) groundedNow = false;
            IsGrounded = groundedNow;
            if (!wasGrounded && groundedNow && Time.time >= nextLandSoundTime)
            {
                if (SoundManager.instance != null) SoundManager.instance.PlaySFX(landSound, 0.85f, 0.92f, 1.08f);
                nextLandSoundTime = Time.time + 0.18f;
            }
            wasGrounded = groundedNow;
            bool airborne = !groundedNow;
            if (airborne != airborneFlagSent) { Animator.SetBool("IsAirborne", airborne); airborneFlagSent = airborne; }
        }
        internal void SetAirborneFlag(bool value) => airborneFlagSent = value;
        internal void ResetAirborneFlag() => airborneFlagSent = false;
        internal void ScheduleAttackBox(float delay = 0.2f) => Invoke(nameof(AttackBox), delay);
        internal void CancelAttackBox() => CancelInvoke(nameof(AttackBox));
        internal bool DetectAttack() =>
            Animator != null && (Animator.GetCurrentAnimatorStateInfo(0).IsName("attack") ||
                (Animator.IsInTransition(0) && Animator.GetNextAnimatorStateInfo(0).IsName("attack")));
        // 动画帧事件入口
        public void AttackBox()
        {
            if (counterSwing) { counterSwing = false; return; }
            GameObject prefab = Isleft ? attackbox : attackbox1;
            Transform point = Isleft ? attackPoint : attackPoint1;
            if (prefab == null) return;
            GameObject go = GameObjectPool.Get(prefab, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            PlayerAttackbox bx = go.GetComponent<PlayerAttackbox>();
            if (bx != null) { bx.damage = attackDamage; bx.attacker = gameObject; bx.hitSound = hitSound; if (attackBoxLifetime > 0f) bx.destroyTime = attackBoxLifetime; }
            go.SetActive(true);
        }
        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (Isdead) return;
            if (StateMachine != null && StateMachine.CurrentState == DefendState) { CounterAttack(attacker); return; }
            if (StateMachine != null && StateMachine.CurrentState == DashState) return;
            HPnow -= damage;
            Slider.value = HPnow / HPmax;
            spriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new HitFeedbackEvent(0.05f, 0.22f, 0.12f));
            ChangeState(HPnow <= 0 ? PlayerState.Dead : PlayerState.TakeDamage);
        }
        public void setcandefend() => candefend = true;
        internal void ScheduleResetDefendCooldown() { CancelInvoke(nameof(setcandefend)); Invoke(nameof(setcandefend), defendcooldowntime); }
        private void CounterAttack(GameObject attacker)
        {
            if (attacker == null || Time.time < counterCdEnd) return;
            IDamageable target = attacker.GetComponent<IDamageable>();
            if (target == null || target.IsDead) return;
            counterCdEnd = Time.time + countercooldowntime;
            bool attackerOnRight = attacker.transform.position.x >= transform.position.x;
            Isleft = !attackerOnRight;
            spriteRenderer.flipX = attackerOnRight;
            counterSwing = true;
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(hitSound, 1f, 0.96f, 1.05f);
            ChangeState(PlayerState.Attack);
            target.TakeDamage(attackDamage * counterDamageMultiplier, gameObject);
            EventCenter.Publish(new HitFeedbackEvent(0.09f, 0.4f, 0.15f));
        }
        public void AddHP(float hp) { HPnow = Mathf.Min(HPnow + hp, HPmax); if (Slider != null) Slider.value = HPnow / HPmax; }
        public void Equip(string equipname)
        {
            if (string.IsNullOrEmpty(equipname) || (Isequip && currentequip == equipname)) return;
            disequeip();
            int bonus = EquipBonus(equipname);
            if (bonus <= 0) return;
            attackDamage += bonus;
            Isequip = true;
            currentequip = equipname;
        }
        public void disequeip()
        {
            if (!Isequip) return;
            attackDamage = Mathf.Max(0f, attackDamage - EquipBonus(currentequip));
            Isequip = false;
            currentequip = null;
        }
        public float BaseAttack => attackDamage - (Isequip ? EquipBonus(currentequip) : 0f);
        private static int EquipBonus(string id)
        {
            if (GameManager.Instance == null || GameManager.Instance.ItemConfigs == null) return 0;
            ItemConfig config = GameManager.Instance.ItemConfigs.GetById(id);
            return config != null ? config.attackBonus : 0;
        }
    }
}
