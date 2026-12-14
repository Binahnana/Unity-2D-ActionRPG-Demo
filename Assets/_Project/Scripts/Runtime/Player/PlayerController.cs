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

    public class PlayerController : MonoBehaviour
    {
        public PlayerState playerState = PlayerState.Idle;
        public float movespeed;
        public Slider Slider;
        public Rigidbody2D rb;
        private float XInput;
        public Animator Animator;
        public bool Isleft = true;
        public SpriteRenderer spriteRenderer;
        public float HPmax = 100f;
        public float HPnow;
        private bool Isdead = false;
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
        public AudioClip parryCounterSound;
        public AudioClip takeDamageSound;
        public AudioClip deathSound;
        public AudioClip footstepSound;
        public AudioClip[] footstepSounds;
        public float footstepInterval = 0.30f;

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

        private bool IsGrounded = true;          // 脚底探测盒是否贴着地
        private bool groundedNow;
        private bool airborneFlagSent;           // IsAirborne 只在变化时写一次，别每帧刷
        private bool jumpLeftGround;             // 这次跳已经真正离过地：落地才算跳完（防止刚起跳那一帧被判成已落地）
        private float jumpEnterTime;             // 进入 Jump 的时刻，给 maxJumpTime 兜底用
        private bool attackingNow;
        private float attackEnterTime;           // 进入 Attack 的时刻，给攻击兜底用
        private PlayerState previousState;
        private float dashEnterTime;             // 进入 Dash 的时刻
        private float dashDir;                   // 冲刺方向：-1 左 / 1 右，进入时按面向锁死
        private float dashCdEnd;                 // 冲刺 CD 结束时刻，Time.time >= 它才能再冲
        private float takeDamageEnterTime;       // 进入 TakeDamage 的时刻
        private float defendEnterTime;           // 进入 Defend 的时刻：举盾最多 defendtime 秒
        private float counterCdEnd;              // 反击 CD 结束时刻，Time.time >= 它才能再反击
        private bool counterSwing;               // 本次挥刀是格挡反击：伤害已直接结算，跳过判定盒
        private float nextFootstepTime;          // 下次脚步声触发时刻
        private int lastFootstepIndex = -1;      // 避免连续两次播同一条脚步采样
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
        }
        void Start()
        {

            playerState = PlayerState.Idle;
            Animator.SetBool("Isrun", false);
            Animator.SetBool("IsAirborne", false);

            CanAttack = true;                    
            HPnow = HPmax;
            Slider.value = HPnow / HPmax;
        }

        void Update()
        {
            CheckGround();   
            stateUpdate();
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

            go.SetActive(false);
            Destroy(go);
        }

        void FixedUpdate()
        {
            FixMove();
        }
        public void stateUpdate()
        {
            switch (playerState)
            {
                case PlayerState.Idle:
                    IdleUpdate();
                    break;
                case PlayerState.Run:
                    RunUpdate();
                    break;
                case PlayerState.Jump:
                    JumpUpdate();
                    break;
                case PlayerState.Dash:
                    DashUpdate();
                    break;
                case PlayerState.Attack:
                    AttackUpdate();
                    break;
                case PlayerState.Defend:
                    DefendUpdate();
                    break;
                case PlayerState.TakeDamage:
                    TakeDamageUpdate();
                    break;
                case PlayerState.Dead:
                    DeadUpdate();
                    break;
            }
        }
        // ——— Idle ———
        public void IdleEnter()
        {
            Animator.SetBool("Isrun", false);
        }
        public void IdleUpdate()
        {
            XInput = Input.GetAxisRaw("Horizontal");
            if (XInput != 0)
            {
                ChangeState(PlayerState.Run);
            }
            else if (CanJump())
            {
                ChangeState(PlayerState.Jump);
            }
            else if (CanDash())
            {
                ChangeState(PlayerState.Dash);
            }
            if (Input.GetKeyDown(KeyCode.J) && CanAttack)
            {
                ChangeState(PlayerState.Attack);
                return;
            }
            if (Input.GetKeyDown(KeyCode.K) && CanAttack && candefend)
            {
                ChangeState(PlayerState.Defend);
                return;
            }
        }
        public void IdleExit()
        {

        }

        // ——— Run ———
        public void RunEnter()
        {
            Animator.SetBool("Isrun", true);
            nextFootstepTime = Time.time + footstepInterval * 0.45f;
        }
        public void RunUpdate()
        {
            XInput = Input.GetAxisRaw("Horizontal");

            if (IsGrounded && Mathf.Abs(XInput) > 0.01f && Time.time >= nextFootstepTime)
            {
                PlayFootstepSFX();
                nextFootstepTime = Time.time + footstepInterval;
            }

            if (XInput > 0)
            {
                Isleft = false;
                spriteRenderer.flipX = true;
            }
            else if (XInput < 0)
            {
                Isleft = true;
                spriteRenderer.flipX = false;
            }
            else if (!(XInput != 0))
            {
                ChangeState(PlayerState.Idle);
            }
            if (Input.GetKeyDown(KeyCode.J) && CanAttack)
            {
                ChangeState(PlayerState.Attack);
                return;
            }

            if (Input.GetKeyDown(KeyCode.K) && CanAttack && candefend)
            {
                ChangeState(PlayerState.Defend);
                return;
            }
            if (CanJump()) ChangeState(PlayerState.Jump);

            if (CanDash()) ChangeState(PlayerState.Dash);
        }
        public void RunExit()
        {

        }

        // ——— Jump ———

        public void JumpEnter()
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);
            jumpLeftGround = false;
            jumpEnterTime = Time.time;
            Animator.SetBool("IsAirborne", true);
            airborneFlagSent = true;
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(jumpSound, 0.95f, 0.95f, 1.07f);
        }
        public void JumpUpdate()
        {

            if (Isdead) { ChangeState(PlayerState.Idle); return; }


            XInput = Input.GetAxisRaw("Horizontal");
            if (XInput > 0) { Isleft = false; spriteRenderer.flipX = true; }
            else if (XInput < 0) { Isleft = true; spriteRenderer.flipX = false; }

            if (!IsGrounded) jumpLeftGround = true;
            else if (jumpLeftGround) ChangeState(XInput != 0 ? PlayerState.Run : PlayerState.Idle);

            else if (Time.time - jumpEnterTime > maxJumpTime) ChangeState(PlayerState.Idle);

            // 空中也要能冲刺：独立判断，不被上面落地那串 if/else 吃掉
            if (CanDash()) ChangeState(PlayerState.Dash);
        }
        public void JumpExit() { }

        // ——— Dash ———
        public void DashEnter()
        {
            Animator.SetTrigger("Isdash");
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(dashSound, 1f, 0.95f, 1.06f);

            Animator.SetBool("IsAirborne", false);
            dashEnterTime = Time.time;
            dashDir = Isleft ? -1f : 1f;
        }
        public void DashUpdate()
        {
            if (Isdead) { ChangeState(PlayerState.Idle); return; }

            XInput = Input.GetAxisRaw("Horizontal");   // 只为结束后决定回 Run 还是 Idle
            if (Time.time - dashEnterTime >= dashTime)
            {
                dashCdEnd = Time.time + dashCooldown;   // 冲刺结束才开始算 CD
                ChangeState(XInput != 0 ? PlayerState.Run : PlayerState.Idle);
            }
        }
        public void DashExit()
        {
            airborneFlagSent = false;
        }

        // ——— Attack ——
        public void AttackEnter()
        {
            XInput = 0;
            if (Isdead) return;        // 死亡后不能攻击（否则 AnyState→attack 会把 die 动画打断）

            attackingNow = false;
            CanAttack = false;
            attackEnterTime = Time.time;
            Animator.SetTrigger("Isattack");
            Invoke(nameof(AttackBox), 0.2f);
            if (!counterSwing && SoundManager.instance != null)
            {
                if (attackSound != null) SoundManager.instance.PlaySFX(attackSound, 1f, 0.93f, 1.07f);
                else SoundManager.instance.PlaySFX(0);
            }
        }
        public void AttackUpdate()
        {
            if (DetectAttack())
            {
                attackingNow = true;
                return;
            }

            if (attackingNow)
            {
                ChangeState(previousState);   
                return;
            }


            if (Time.time - attackEnterTime > 0.5f) ChangeState(previousState);
        }
        public void AttackExit()
        {
            CancelInvoke(nameof(AttackBox));
            counterSwing = false;                
            attackingNow = false;
            CanAttack = true;
        }
        // ——— Defend ——
        public void DefendEnter()
        {
            if (Isdead) return;
            candefend = false;                 // 举盾期间不能再次进防御
            defendEnterTime = Time.time;
            XInput = 0;
            rb.linearVelocityX = 0;
            CanAttack = false;
            Animator.SetBool("Isdefend", true);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(defendSound, 0.9f, 0.96f, 1.05f);
        }
        public void DefendUpdate()
        {
            if (Isdead) return;

            // 松开 K、或举盾到 defendtime 上限 → 收盾
            if (!Input.GetKey(KeyCode.K) || Time.time - defendEnterTime >= defendtime)
            {
                XInput = Input.GetAxisRaw("Horizontal");
                ChangeState(XInput != 0 ? PlayerState.Run : PlayerState.Idle);
                return;
            }

            // 反击斩播完、盾还没放下来 → 回到举盾姿势继续格挡
            if (!Animator.GetBool("Isdefend"))
            {
                var st = Animator.GetCurrentAnimatorStateInfo(0);
                if (!st.IsName("attack") && !Animator.IsInTransition(0))
                    Animator.SetBool("Isdefend", true);
            }
        }
        public void DefendExit()
        {
            Animator.SetBool("Isdefend", false);
            CanAttack = true;
            // 冷却从"收盾"开始算，收盾 defendcooldowntime 秒后才能再举
            CancelInvoke(nameof(setcandefend));
            Invoke(nameof(setcandefend), defendcooldowntime);
        }
        // ——— TakeDamage ——
        public void TakeDamageEnter()
        {
            XInput = 0;                         
            Animator.SetTrigger("IsTakeDmg");
            takeDamageEnterTime = Time.time;
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(takeDamageSound, 1f, 0.94f, 1.06f);
        }
        public void TakeDamageUpdate()
        {
            if (Isdead) return;

            if (Time.time - takeDamageEnterTime < takeDamageTime) return;  

            XInput = Input.GetAxisRaw("Horizontal");   
            ChangeState(XInput != 0 ? PlayerState.Run : PlayerState.Idle);
        }
        public void TakeDamageExit()
        {

        }
        // ——— Dead ——
        public void DeadEnter()
        {
            XInput = 0;                       // 清掉残留的左右输入，否则尸体还会继续滑
            rb.linearVelocity = new Vector2(0, 0);
            rb.gravityScale = 0;
            Isdead = true;
            HPnow = 0f;
            Animator.ResetTrigger("IsTakeDmg");
            Animator.ResetTrigger("Isattack");
            Animator.ResetTrigger("Isdash");
            Animator.SetBool("Isdefend", false);
            Animator.SetBool("Isrun", false);
            Animator.SetBool("IsAirborne", false);
            Animator.SetBool("Isdead", true);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(deathSound, 1f, 0.97f, 1.03f);

            // 只广播"玩家死了"，怎么弹、弹多慢由 UI 自己决定（UIDeath 订阅）
            EventCenter.Publish(new PlayerDeadEvent());
        }
        public void DeadUpdate()
        {

        }
        public void DeadExit()
        {

        }


        bool CanJump() { return !Isdead && IsGrounded && Input.GetKeyDown(KeyCode.Space); }
        bool CanDash() { return !Isdead && Time.time >= dashCdEnd && Input.GetKeyDown(dashKey); }

        private void PlayFootstepSFX()
        {
            if (SoundManager.instance == null) return;
            AudioClip clip = footstepSound;
            if (footstepSounds != null && footstepSounds.Length > 0)
            {
                int idx = Random.Range(0, footstepSounds.Length);
                if (footstepSounds.Length > 1 && idx == lastFootstepIndex)
                    idx = (idx + 1) % footstepSounds.Length;
                lastFootstepIndex = idx;
                if (footstepSounds[idx] != null) clip = footstepSounds[idx];
            }
            if (clip != null) SoundManager.instance.PlaySFX(clip, 0.50f, 0.94f, 1.06f);
        }

        public void ChangeState(PlayerState newState)
        {
            if (newState == playerState) return;
            if (newState == PlayerState.Attack) previousState = playerState;
            switch (playerState)                     
            {
                case PlayerState.Idle: IdleExit(); break;
                case PlayerState.Run: RunExit(); break;
                case PlayerState.Jump: JumpExit(); break;
                case PlayerState.Dash: DashExit(); break;
                case PlayerState.Attack: AttackExit(); break;
                case PlayerState.Defend: DefendExit(); break;
                case PlayerState.TakeDamage: TakeDamageExit(); break;
                case PlayerState.Dead: DeadExit(); break;
            }
            playerState = newState;
            switch (playerState)
            {
                case PlayerState.Idle: IdleEnter(); break;
                case PlayerState.Run: RunEnter(); break;
                case PlayerState.Jump: JumpEnter(); break;
                case PlayerState.Dash: DashEnter(); break;
                case PlayerState.Attack: AttackEnter(); break;
                case PlayerState.Defend: DefendEnter(); break;
                case PlayerState.TakeDamage: TakeDamageEnter(); break;
                case PlayerState.Dead: DeadEnter(); break;
            }
        }



        public void FixMove()
        {
            if (Isdead)                        // 死亡后不接受移动输入
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            if (playerState == PlayerState.Dash)
            {

                rb.linearVelocity = new Vector2(dashDir * dashlength, rb.linearVelocity.y);
                return;
            }
            rb.linearVelocity = new Vector2(XInput * movespeed, rb.linearVelocity.y);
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

            var hits = Physics2D.OverlapBoxAll(center, size, 0f, mask);
            groundedNow = false;
            foreach (var h in hits)
                if (h != selfCollider && !h.isTrigger) { groundedNow = true; break; }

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


        bool DetectAttack()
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
                Debug.LogError("player." + (Isleft ? "attackbox" : "attackbox1") + " 没有赋值，这个方向的攻击不会生成判定盒！");
                return;
            }
            GameObject go = Instantiate(pointGo, point.position, point.rotation);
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
            if (playerState == PlayerState.Defend)
            {
                CounterAttack(attacker);         // 格挡成功：不掉血，反打攻击者一刀
                return;
            }
            if (playerState == PlayerState.Dash) return;
            HPnow -= damage;
            Slider.value = HPnow / HPmax;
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

        void CounterAttack(GameObject attacker)
        {
            if (attacker == null) return;
            if (Time.time < counterCdEnd) return;            
            var monster = attacker.GetComponent<EnemyController>();  
            if (monster == null) return;
            counterCdEnd = Time.time + countercooldowntime;


            bool attackerOnRight = attacker.transform.position.x >= transform.position.x;
            Isleft = !attackerOnRight;
            spriteRenderer.flipX = attackerOnRight;
            counterSwing = true;                   
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(parryCounterSound, 1f, 0.96f, 1.05f);
            ChangeState(PlayerState.Attack);

            monster.TakeDamage(attackDamage * counterDamageMultiplier, gameObject);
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
