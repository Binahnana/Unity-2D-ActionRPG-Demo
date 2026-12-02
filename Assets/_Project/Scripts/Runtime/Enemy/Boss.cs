using UnityEngine;

namespace Demo
{
    // Boss 复用 Monster1 的全部 AI（巡逻、检测盒随朝向镜像、追击、攻击前摇、受击硬直、死亡销毁、
    // 玩家死亡后停手、攻击期间锁状态），这里只加"技能"这一件事。
    //
    // 时间轴必须对着 Boss 自己的动画填（实测自 Assets/Animation/enemy/Boss 1/）：
    //   Attack 1.250s，武器 t=0.5 起伸到 4.17~4.78 单位 → attackDelay=0.5、attackTime=1.25
    //   Skill  1.125s，法术图形在 t=0.625(_44) 成形 → skillDelay=0.6
    //          落点在起手那一刻锁定（skillAimLockDelay=0），所以玩家的躲避窗口 = 0.6 前摇 + 0.5 紫环预警 ≈ 1.1 秒
    //   Hurt   0.300s（Assets/Boss/Animation/Hurt.anim）→ hurtTime=0.3
    //   Dead   1.750s → dieTime=2
    public class Boss : EnemyController
    {
        [Header("Boss 技能")]
        [Tooltip("施法起手音效，0.6 秒处与 skillDelay 的法术成形对齐")]
        public AudioClip skillCastSound;
        [Tooltip("技能特效预制体，会被生成在“起手瞬间”锁定的玩家位置（Bosseffect.prefab）")]
        public GameObject SkillEffect;
        [Tooltip("技能伤害")]
        public float skillDamage = 35f;
        [Tooltip("特效生成在锁定落点上方多高。紫环要在头顶打开，所以要比玩家中心高")]
        public float skillEffectHeight = 1.5f;
        [Tooltip("施法前摇：从进入 Skill 到生成特效的时间。Skill 动画 t=0.625 法术成形")]
        public float skillDelay = 0.6f;
        [Tooltip("落点提前锁定：进入 Skill 后过这么久取玩家位置当落点。0 = 起手瞬间就锁死（玩家能靠走位躲）；设成 skillDelay 则等于施法期间一直跟踪玩家（躲不掉，别这么设）")]
        public float skillAimLockDelay = 0f;
        [Tooltip("施法总时长，应等于 Skill clip 长度(1.125s)")]
        public float skillTime = 1.125f;
        [Tooltip("两次施法的最小间隔（秒）")]
        public float skillInterval = 6f;
        [Tooltip("玩家在这个水平距离内才会施法；0 = 不限距离")]
        public float skillRange = 18f;

        private float lastSkillTime = -999f;
        private Vector3 skillAimPos;      // 本轮施法的落点：起手时就锁定，之后不再跟玩家跑

        // Boss 不吃击退（Monster1 里 ApplyKnockback 会看这个开关）
        protected override bool CanBeKnockedBack => false;

        // —— 技能状态 ——
        public override void SkillEnter()
        {
            canMove = false;                                  // 施法时站住
            animator.SetBool("Isrun", false);
            animator.SetTrigger("IsSkill");
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(skillCastSound);
            // 落点在起手那一刻定死，玩家靠走位就能走出去。
            // 以前是到生成那一刻才现取玩家坐标，等于紫环会跟着人瞬移，前摇 0.6 秒白给，只能靠 warnTime 那 0.5 秒硬躲。
            if (skillAimLockDelay > 0f) Invoke(nameof(LockSkillAim), skillAimLockDelay);
            else skillAimPos = AimAtPlayer();
            Invoke(nameof(SpawnSkillEffect), skillDelay);      // 前摇结束在锁定落点生成特效
            Invoke(nameof(ChangeSkillToPursuit), skillTime);   // 施法结束交回控制权
        }

        public override void SkillUpdate()
        {
            // 兜底：定时器丢了也不能卡在 Skill 态（和 Attack 的兜底同一套路）
            if (!IsInvoking(nameof(ChangeSkillToPursuit))) ChangeSkillToPursuit();
        }

        public override void SkillExit()
        {
            CancelInvoke(nameof(LockSkillAim));       // 起手后还没落子就被打断，锁定也别再执行
            CancelInvoke(nameof(SpawnSkillEffect));   // 施法中途被打断就不该再放出特效
            CancelInvoke(nameof(ChangeSkillToPursuit));
        }

        void LockSkillAim()
        {
            skillAimPos = AimAtPlayer();
        }

        // 取玩家碰撞体中心当落点（没有玩家时丢在自己脚下，别让技能空转）
        Vector3 AimAtPlayer()
        {
            if (playerTarget == null) return transform.position;
            var pc = playerTarget.GetComponent<Collider2D>();
            return pc != null ? pc.bounds.center : playerTarget.position;
        }

        public void ChangeSkillToPursuit()
        {
            ChangeState(EnemyState.Pursuit, true);  // Skill 态本身也是锁死的，需要 force 解锁
        }

        public void SpawnSkillEffect()
        {
            if (currentState != EnemyState.Skill) return;      // 双保险：只有本轮施法还有效才生成
            if (SkillEffect == null)
            {
                Debug.LogError("Boss.SkillEffect 没有赋值，技能放不出特效！");
                return;
            }

            // 落在 skillAimPos（起手那一刻的玩家位置）上方 skillEffectHeight：紫环在头顶开，环里的东西掉下来砸人。
            // 这里故意不再读 playerTarget.position——玩家在这 0.6 秒里走开就该躲掉。
            Vector3 pos = skillAimPos + Vector3.up * skillEffectHeight;
            GameObject go = Instantiate(SkillEffect, pos, Quaternion.identity);
            go.transform.localScale = Vector3.one;               // 尺寸由 prefab 决定，不抄 marker

            var eff = go.GetComponent<BossSkillEffect>();
            if (eff != null) { eff.damage = skillDamage; eff.attacker = gameObject; }   // 技能伤害与凶手由 Boss 说了算
        }

        // 追击时判断要不要放技能
        public override void PursuitUpdate()
        {
            base.PursuitUpdate();                               // 基类负责：目标丢失/贴脸就转 Attack
            if (currentState != EnemyState.Pursuit) return;   // 已经切去 Attack 了就先打普攻

            if (Time.time - lastSkillTime < skillInterval) return;
            if (skillRange > 0f && Mathf.Abs(playerTarget.position.x - transform.position.x) > skillRange) return;

            lastSkillTime = Time.time;
            ChangeState(EnemyState.Skill, true);
        }

        // Boss 死 → 弹通关界面（用 Invoke 而不是协程：尸体 dieTime 后会被销毁，协程也会跟着停）
        public override void DieEnter()
        {
            base.DieEnter();
            Invoke(nameof(ShowVictory), 1f);
        }

        private void ShowVictory()
        {
            UIVictory ui = FindFirstObjectByType<UIVictory>(FindObjectsInactive.Include);
            if (ui != null) ui.Show();
        }
    }
}
