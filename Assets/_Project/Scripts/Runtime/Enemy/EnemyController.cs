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
    public class EnemyController : MonoBehaviour
    {
        public Transform left;
        public Transform right;
        public float HPmax = 100f;
        public float HPnow;
        public Slider Slider;
        private SpriteRenderer spriteRenderer;
        private Collider2D detectCollider;
        public Animator animator;
        private bool isright = true;
        public Rigidbody2D rb;
        public EnemyState currentState = EnemyState.Move;
        public float speed = 2f;
        public float Attacklength = 1;


        public float attackDelay = 0.7f;

        public float attackTime = 1f;

        public float hurtTime = 0.667f;

        public float dieTime = 2f;


        public float knockbackForce = 9f;

        public float knockbackTime = 0.18f;

        private float knockbackUntil;            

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

        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
            {
                if (c.isTrigger) { detectCollider = c; break; }
            }
            currentState = EnemyState.Move;
            SetDir(isright);
            MoveEnter();
            HPnow = HPmax;
        }


        void Update()
        {
            switch (currentState)
            {
                case EnemyState.Idle:
                    IdleUpdate();
                    break;
                case EnemyState.Move:
                    MoveUpdate();
                    break;
                case EnemyState.Pursuit:
                    PursuitUpdate();
                    break;
                case EnemyState.Attack:
                    AttackUpdate();
                    break;
                case EnemyState.TakeDamage:
                    TakeDamageUpdate();
                    break;
                case EnemyState.Die:
                    DieUpdate();
                    break;
                case EnemyState.Skill:
                    SkillUpdate();
                    break;
            }
        }
        public void FixedUpdate()
        {
            if (Time.time < knockbackUntil) return;   
            if (canMove)
            { rb.linearVelocityX = (isright ? 1 : -1) * speed; }
            else
            {
                rb.linearVelocityX = 0;
            }

        }
        #region
        //Idle状态
        public virtual void IdleEnter()
        {
            canMove = false;
            animator.SetBool("Isrun",false);
            Invoke(nameof(ChangeIdleToMove), 2f);

        }
        public virtual void IdleUpdate()
        {

        }
        public virtual void IdleExit()
        {
            CancelInvoke(nameof(ChangeIdleToMove));
        }
        //Move状态
        public virtual void MoveEnter()
        {
            canMove = true;
            animator.SetBool("Isrun", true);
        }
        public virtual void MoveUpdate()
        {
            if (transform.position.x > right.position.x && isright)
            {
                ChangeState(EnemyState.Idle);
            }
            else if (transform.position.x < left.position.x && !isright)
            {
                ChangeState(EnemyState.Idle);
            }
         }
        public virtual void MoveExit()
        {

        }
        //Pursuit状态
        public virtual void PursuitEnter()
        {
            canMove = true;
            animator.SetBool("Isrun", true);
        }
        public virtual void PursuitUpdate()
        {
            if (TargetLost())        // 目标丢失，或玩家已经死亡 → 不追尸体，回去巡逻
            {
                playerTarget = null;
                ChangeState(EnemyState.Move);
                return;
            }

            SetDir(playerTarget.position.x >= transform.position.x);

            if(Mathf.Abs(playerTarget.position.x - transform.position.x) <= Attacklength)
            {

                ChangeState(EnemyState.Attack);
            }
        }
        public virtual void PursuitExit()
        {

        }
        //Attack状态
        public virtual void AttackEnter()
        {
            canMove = false;
            animator.SetBool("Isrun", false);
            animator.SetTrigger("IsAttack");
            float soundDelay = attackSoundDelay >= 0f ? attackSoundDelay : attackDelay;
            if (soundDelay <= 0f) PlayAttackSound();
            else Invoke(nameof(PlayAttackSound), soundDelay);
            Invoke(nameof(ChangeAttackToPursuit), attackTime);        // 攻击状态时长 = Attack clip 长度
            Invoke(nameof(AttackBox), attackDelay);                   // 前摇：到命中帧才生成判定盒
        }

        public virtual void AttackUpdate()
        {
            // 兜底：万一攻击定时器丢了（物体被停用等），也不能永远卡在 Attack
            if (!IsInvoking(nameof(ChangeAttackToPursuit))) ChangeAttackToPursuit();
        }
        public virtual void AttackExit()
        {
            CancelInvoke(nameof(ChangeAttackToPursuit));
            CancelInvoke(nameof(AttackBox));          // 攻击被打断时，前摇里的判定盒不能再生成，否则会“隔空补刀”
            CancelInvoke(nameof(PlayAttackSound));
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
            GameObject go = Instantiate(EnemyAttackBox, point.position, point.rotation);
            go.transform.localScale = Vector3.one;
            var bx = go.GetComponent<EnemyAttackbox>();
            if (bx != null) bx.attacker = gameObject;      // 登记凶手：玩家格挡时反击用
        }

        // 目标是否已经不可用：从没发现过 / 被销毁 / 玩家已死亡
        bool TargetLost()
        {
            if (playerTarget == null) return true;
            if (playerScript == null && player != null) playerScript = player.GetComponent<PlayerController>();
            return playerScript != null && playerScript.IsDead;
        }
        //TakeDamage状态
        public virtual void TakeDamageEnter()
        {
            canMove = false;                       // 受击硬直：先站住
            animator.SetBool("Isrun", false);
            animator.SetTrigger("IsTakeDmg");
            Invoke(nameof(ChangeTakeDamageToPursuit), hurtTime);      // 受击硬直时长 = 受击动画长度
        }
        public virtual void TakeDamageUpdate()
        {

        }
        public virtual void TakeDamageExit()
        {
            CancelInvoke(nameof(ChangeTakeDamageToPursuit));
        }
        //Die状态
        public virtual void DieEnter()
        {
            animator.SetTrigger("IsDie");
            canMove = false;
            animator.SetBool("Isrun", false);
            CancelInvoke();            // 尸体不该再有前摇盒子/状态定时器冒出来
            Destroy(gameObject, dieTime);
            Invoke(nameof(DeadDrop), 1f);
        }
        public virtual void DieUpdate()
        {

        }
        public virtual void DieExit()
        {

        }
        #endregion
        public virtual void ChangeState(EnemyState newState, bool force = false)
        {
            if (newState == currentState) return;   
            if (currentState == EnemyState.Die) return;  
            if (!force && (currentState == EnemyState.Attack || currentState == EnemyState.Skill)) return;

            switch (currentState)
            {
                case EnemyState.Idle:
                    IdleExit();
                    break;
                case EnemyState.Move:
                    MoveExit();
                    break;
                case EnemyState.Pursuit:
                    PursuitExit();
                    break;
                case EnemyState.Attack:
                    AttackExit();
                    break;
                case EnemyState.TakeDamage:
                    TakeDamageExit();
                    break;
                case EnemyState.Die:
                    DieExit();
                    break;
                case EnemyState.Skill:
                    SkillExit();
                    break;
            }
            currentState = newState;
            switch (newState)
            {
                case EnemyState.Idle:
                    IdleEnter();
                    break;
                case EnemyState.Move:
                    MoveEnter();
                    break;
                case EnemyState.Pursuit:
                    PursuitEnter();
                    break;
                case EnemyState.Attack:
                    AttackEnter();
                    break;
                case EnemyState.TakeDamage:
                    TakeDamageEnter();
                    break;
                case EnemyState.Die:
                    DieEnter();
                    break;
                case EnemyState.Skill:
                    SkillEnter();
                    break;
            }
        }
        public virtual void SkillEnter() { }
        public virtual void SkillUpdate() { }
        public virtual void SkillExit() { }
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


        void SetDir(bool toRight)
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


            GameObject go = Instantiate(textPrefab, text.position, Quaternion.identity, text.parent);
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
                Instantiate(Drop1, transform.position, transform.rotation);

            if (Drop2 != null && Random.Range(0, 100) >= 50)
                Instantiate(Drop2, transform.position, transform.rotation);

            if (Drop3 != null && Random.Range(0, 100) >= 90)
                Instantiate(Drop3, transform.position, transform.rotation);
        }

    }
}
