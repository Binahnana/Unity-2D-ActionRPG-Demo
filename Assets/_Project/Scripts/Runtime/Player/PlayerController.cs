using System.Collections;
using Demo.Core;
using UnityEngine;
using UnityEngine.InputSystem.XInput;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Demo
{
    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Dash,
        Attack,
        Defend,
        TakeDamage,
        Dead
    }

    public class PlayerController : MonoBehaviour, IDamageable
    {
        public PlayerState playerState = PlayerState.Idle;
        public float movespeed;
        public Slider Slider;
        public Rigidbody2D rb;
        private readonly Collider2D[] groundHits = new Collider2D[8];
        internal float XInput;
        public Animator Animator;
        public bool Isleft = true;
        public SpriteRenderer spriteRenderer;
        public SpriteHitFlash spriteHitFlash;
        public float HPmax = 100f;
        public float HPnow;
        internal bool Isdead = false;
        public bool IsDead { get { return Isdead; } }   // 只读死亡标记，给怪物/AI/触发器查询用

        [Header("跳跃")]

        public float jumpVelocity = 11.5f;

        public float groundCheckDepth = 0.14f;

        public float maxJumpTime = 3f;

        [Header("冲刺")]

        public KeyCode dashKey = KeyCode.LeftShift;

        public float dashlength = 15f;

        public float dashTime = 0.2f;

        public float dashCooldown = 0.5f;

        [Header("动作音效")]
        public AudioClip attackSound;
        public AudioClip hitSound;
        public AudioClip jumpSound;
        public AudioClip landSound;
        public AudioClip dashSound;
        public AudioClip defendSound;
        public AudioClip takeDamageSound;
        public AudioClip deathSound;
        public AudioClip runSound;
        [Range(0f, 1f)] public float runSoundVolume = 0.65f;

        [Header("受击")]

        public float takeDamageTime = 0.4f;

        [Header("攻击")]
        public bool CanAttack = true;
        public float attackDamage = 30f;
        public float attackBoxLifetime = 0f;

        public bool lockMoveDuringAttack = true;

        [Range(0f, 1f)]
        public float attackMomentumKeep = 0f;

        public bool lockFacingDuringAttack = true;
        public Transform attackPoint;
        public Transform attackPoint1;
        public GameObject attackbox;
        public GameObject attackbox1;
        [Header("防御时间")]
        public float defendtime = 1f;
        public float defendcooldowntime = 2f;
        public bool candefend = true;
        [Header("格挡反击")]

        public float counterDamageMultiplier = 1.5f;

        public float countercooldowntime = 3f;

        internal bool IsGrounded = true;          // 脚底探测盒是否贴着地
        private bool groundedNow;
        private bool airborneFlagSent;           // IsAirborne 只在变化时写一次，别每帧刷
        internal float dashCdEnd;                 // 冲刺 CD 结束时刻，Time.time >= 它才能再冲
        private float counterCdEnd;              // 反击 CD 结束时刻，Time.time >= 它才能再反击
        internal bool counterSwing;              // 本次挥刀是格挡反击：伤害已直接结算，跳过判定盒
        private float nextLandSoundTime;         // 落地音效防抖
        private bool wasGrounded = true;         // 上一帧是否接地，用于检测落地瞬间
        private bool Isequip = false;
        private string currentequip;


        private Collider2D selfCollider;

        [Tooltip("留 Nothing = 检测所有层（代码会排除玩家自身）")]
        public LayerMask GroundLayer;

        void Awake()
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
        void Start()
        {
            playerState = PlayerState.Idle;
            Animator.SetBool("Isrun", false);
            Animator.SetBool("IsAirborne", false);

            CanAttack = true;
            HPnow = HPmax;
            Slider.value = HPnow / HPmax;

            StateMachine.Initialize(IdleState);
        }

        void Update()
        {
            CheckGround();
            StateMachine.Update();
            UpdateRunLoopSFX();
        }

        void OnDisable()
        {
            StopRunLoopSFX();
        }

        private readonly System.Collections.Generic.HashSet<int> pickedUp = new System.Collections.Generic.HashSet<int>();

        private void OnTriggerStay2D(Collider2D collision)
        {
            GameObject go = collision.gameObject;
            string tag = go.tag;
            if (tag != "Handle" && tag != "HandlePro" && tag != "HandleMax" && tag != "sword" && tag != "firesword") return;


            if (!pickedUp.Add(go.GetInstanceID())) return;

            switch (tag)
            {
                case "Handle": GameManager.Instance.AddItem("handle"); break;
                case "HandlePro": GameManager.Instance.AddItem("handlepro"); break;
                case "HandleMax": GameManager.Instance.AddItem("handlemax"); break;
                case "sword": GameManager.Instance.AddItem("sword"); break;
                case "firesword": GameManager.Instance.AddItem("firesword"); break;
            }

            int id = go.GetInstanceID();
            GameObjectPool.Release(go);
            pickedUp.Remove(id);
        }

        void FixedUpdate()
        {
            StateMachine.FixedUpdate();
        }

        // ——— 面向对象状态机（8 个状态已全部迁移到 States/ 目录） ———
        public StateMachine StateMachine { get; private set; }
        internal IState IdleState { get; private set; }
        internal IState RunState { get; private set; }
        internal IState JumpState { get; private set; }
        internal IState DashState { get; private set; }
        internal IState AttackState { get; private set; }
        internal IState DefendState { get; private set; }
        internal IState TakeDamageState { get; private set; }
        internal IState DeadState { get; private set; }

        internal void SetFacing(float horizontalInput)
        {
            if (horizontalInput > 0f)
            {
                Isleft = false;
                spriteRenderer.flipX = true;
            }
            else if (horizontalInput < 0f)
            {
                Isleft = true;
                spriteRenderer.flipX = false;
            }
        }

        internal void ApplyHorizontalMovement()
        {
            if (Isdead) return;
            rb.linearVelocity = new Vector2(XInput * movespeed, rb.linearVelocity.y);
        }

        internal bool CanJump() { return !Isdead && IsGrounded && Input.GetKeyDown(KeyCode.Space); }
        internal bool CanDash() { return !Isdead && Time.time >= dashCdEnd && Input.GetKeyDown(dashKey); }

        internal void UpdateRunLoopSFX()
        {
            if (SoundManager.instance == null) return;
            if (playerState == PlayerState.Run && IsGrounded && !Isdead &&
                Mathf.Abs(XInput) > 0.01f && Time.timeScale > 0f && runSound != null)
            {
                SoundManager.instance.PlayLoopSFX(runSound, runSoundVolume);
            }
            else
            {
                StopRunLoopSFX();
            }
        }

        internal void StopRunLoopSFX()
        {
            if (SoundManager.instance != null)
            {
                SoundManager.instance.StopLoopSFX(runSound);
            }
        }

        public void ChangeState(PlayerState newState)
        {
            if (StateMachine == null) return;
            if (StateMachine.CurrentState == DeadState && newState != PlayerState.Dead) return;

            IState target;
            switch (newState)
            {
                case PlayerState.Idle: target = IdleState; break;
                case PlayerState.Run: target = RunState; break;
                case PlayerState.Jump: target = JumpState; break;
                case PlayerState.Dash: target = DashState; break;
                case PlayerState.Attack: target = AttackState; break;
                case PlayerState.Defend: target = DefendState; break;
                case PlayerState.TakeDamage: target = TakeDamageState; break;
                case PlayerState.Dead: target = DeadState; break;
                default: return;
            }

            if (target == null) return;
            StateMachine.ChangeState(target);
        }

        public void CheckGround()
        {
            if (Isdead) return;
            if (selfCollider == null) selfCollider = GetComponent<Collider2D>();
            if (selfCollider == null) { groundedNow = false; IsGrounded = false; return; }

            Bounds b = selfCollider.bounds;
            Vector2 center = new Vector2(b.center.x, b.min.y - groundCheckDepth * 0.35f);
            Vector2 size = new Vector2(b.size.x * 0.85f, groundCheckDepth);
            int mask = GroundLayer.value == 0 ? ~0 : GroundLayer.value;
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(mask);
            filter.useTriggers = false;
            int hitCount = Physics2D.OverlapBox(center, size, 0f, filter, groundHits);
            groundedNow = false;
            for (int i = 0; i < hitCount; i++)
            {
                if (groundHits[i] != selfCollider)
                {
                    groundedNow = true;
                    break;
                }
            }
            if (rb != null && rb.linearVelocity.y > 0.5f) groundedNow = false;
            IsGrounded = groundedNow;
            if (!wasGrounded && groundedNow && Time.time >= nextLandSoundTime)
            {
                if (SoundManager.instance != null) SoundManager.instance.PlaySFX(landSound, 0.85f, 0.92f, 1.08f);
                nextLandSoundTime = Time.time + 0.18f;
            }
            wasGrounded = groundedNow;

            bool airborne = !groundedNow;
            if (airborne != airborneFlagSent)
            {
                Animator.SetBool("IsAirborne", airborne);
                airborneFlagSent = airborne;
            }
        }


        internal void SetAirborneFlag(bool value)
        {
            airborneFlagSent = value;
        }

        internal void ResetAirborneFlag()
        {
            airborneFlagSent = false;
        }

        internal void ScheduleAttackBox(float delay = 0.2f)
        {
            Invoke(nameof(AttackBox), delay);
        }

        internal void CancelAttackBox()
        {
            CancelInvoke(nameof(AttackBox));
        }

        internal bool DetectAttack()
        {
            if (Animator == null) return false;
            var st = Animator.GetCurrentAnimatorStateInfo(0);
            if (st.IsName("attack")) return true;
            if (Animator.IsInTransition(0))
            {
                var nt = Animator.GetNextAnimatorStateInfo(0);
                if (nt.IsName("attack")) return true;
            }
            return false;
        }


        public void AttackBox()
        {
            if (counterSwing) { counterSwing = false; return; }   // 反击这一刀已经直接结算过伤害，不再出判定盒

            GameObject pointGo = Isleft ? attackbox : attackbox1;      // 两个方向共用同一个盒子prefab也可以，只要出生点给对位置
            Transform point = Isleft ? attackPoint : attackPoint1;
            if (pointGo == null)
            {
              
                return;
            }
            GameObject go = GameObjectPool.Get(pointGo, point.position, point.rotation);
            go.transform.localScale = Vector3.one;   // 盒子大小由 prefab 自己决定（这里是世界尺寸 1.8×1.8），不再抄 marker 的 localScale

            // 伤害/存活时间以玩家身上的值为准（放在 SetActive 之前，确保赶在盒子 Start() 之前写入）
            var bx = go.GetComponent<PlayerAttackbox>();
            if (bx != null)
            {
                bx.damage = attackDamage;
                bx.attacker = gameObject;
                bx.hitSound = hitSound;
                if (attackBoxLifetime > 0f) bx.destroyTime = attackBoxLifetime;   // 0 = 沿用盒子 prefab 的时长
            }

            go.SetActive(true);   // 模板/资产处于未激活时，克隆体也不激活 → 不跑 Start() → Destroy 永不执行
        }
        public void TakeDamage(float damage, GameObject attacker = null)
        {
            if (Isdead) return;
            if (StateMachine != null && StateMachine.CurrentState == DefendState)
            {
                CounterAttack(attacker);         // 格挡成功：不掉血，反打攻击者一刀
                return;
            }
            if (StateMachine != null && StateMachine.CurrentState == DashState) return;
            HPnow -= damage;
            Slider.value = HPnow / HPmax;
            spriteHitFlash?.TriggerFlash();
            EventCenter.Publish(new HitFeedbackEvent(0.05f, 0.22f, 0.12f));
            if (HPnow <= 0)
            {
                ChangeState(PlayerState.Dead);
            }
            else
            {
                ChangeState(PlayerState.TakeDamage);
            }
        }
        public void setcandefend()
        {
            candefend = true;
        }

        internal void ScheduleResetDefendCooldown()
        {
            CancelInvoke(nameof(setcandefend));
            Invoke(nameof(setcandefend), defendcooldowntime);
        }

        void CounterAttack(GameObject attacker)
        {
            if (attacker == null) return;
            if (Time.time < counterCdEnd) return;
            var target = attacker.GetComponent<IDamageable>();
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
        public void AddHP(float hp)
        {
            HPnow = Mathf.Min(HPnow + hp, HPmax);
            if (Slider != null) Slider.value = HPnow / HPmax;
        }
        public void Equip(string equipname)
        {
            if (string.IsNullOrEmpty(equipname)) return;
            if (Isequip && currentequip == equipname) return;   // 已经装备着这把，重复点不加第二次攻击

            disequeip();                                        // 先卸旧武器，保证加成不叠加

            int bonus = EquipBonus(equipname);
            if (bonus <= 0) return;                             // 加成表里没有的装备不穿

            attackDamage += bonus;
            Isequip = true;
            currentequip = equipname;
        }

        public void disequeip()
        {
            if (!Isequip) return;

            attackDamage -= EquipBonus(currentequip);
            if (attackDamage < 0f) attackDamage = 0f;
            Isequip = false;
            currentequip = null;
        }


        public float BaseAttack
        {
            get { return attackDamage - (Isequip ? EquipBonus(currentequip) : 0f); }
        }


        private static int EquipBonus(string id)
        {
            if (GameManager.Instance == null || GameManager.Instance.ItemConfigs == null)
                return 0;
            ItemConfig config = GameManager.Instance.ItemConfigs.GetById(id);//去Json查找id
            return config != null ? config.attackBonus : 0;//存在返回攻击力，没有返回0
        }
    }
}
