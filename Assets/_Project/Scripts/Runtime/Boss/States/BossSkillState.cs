using Demo.Core;

namespace Demo
{
    /// <summary>
    /// Boss 专属紫环法术状态：起手锁落点、skillDelay 预约特效、skillTime 回 Pursuit；
    /// 被打断时取消落点锁定、特效生成与结束定时器。
    /// </summary>
    public class BossSkillState : BossStateBase
    {
        public BossSkillState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

        public override void OnEnter()
        {
            Boss.currentState = BossState.Skill;
            Boss.CanMove = false;
            if (Boss.animator != null)
            {
                Boss.animator.SetBool("Isrun", false);
                Boss.animator.SetTrigger("IsSkill");
            }
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Boss.skillCastSound);

            if (Boss.skillAimLockDelay > 0f)
                Boss.Invoke(nameof(Boss.LockSkillAim), Boss.skillAimLockDelay);
            else
                Boss.LockSkillAim();

            Boss.Invoke(nameof(Boss.SpawnSkillEffect), Boss.skillDelay);
            Boss.Invoke(nameof(Boss.ChangeSkillToPursuit), Boss.skillTime);
        }

        public override void OnUpdate()
        {
            // 兜底：定时器意外丢失时也不能永远卡在 Skill
            if (!Boss.IsInvoking(nameof(Boss.ChangeSkillToPursuit)))
            {
                Boss.ChangeSkillToPursuit();
            }
        }

        public override void OnExit()
        {
            Boss.CancelInvoke(nameof(Boss.LockSkillAim));
            Boss.CancelInvoke(nameof(Boss.SpawnSkillEffect));
            Boss.CancelInvoke(nameof(Boss.ChangeSkillToPursuit));
        }
    }
}
