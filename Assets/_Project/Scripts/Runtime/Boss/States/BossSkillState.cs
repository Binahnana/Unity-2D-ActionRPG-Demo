using Demo.Core;
namespace Demo
{
    public class BossSkillState : BossStateBase
    {
        public BossSkillState(BossController boss, StateMachine machine) : base(boss, machine) { }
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
            if (Boss.skillAimLockDelay > 0f) Boss.Invoke(nameof(Boss.LockSkillAim), Boss.skillAimLockDelay);
            else Boss.LockSkillAim();
            Boss.Invoke(nameof(Boss.SpawnSkillEffect), Boss.skillDelay);
            Boss.Invoke(nameof(Boss.ChangeSkillToPursuit), Boss.skillTime);
        }
        public override void OnUpdate()
        {
            if (!Boss.IsInvoking(nameof(Boss.ChangeSkillToPursuit))) Boss.ChangeSkillToPursuit();
        }
        public override void OnExit()
        {
            Boss.CancelInvoke(nameof(Boss.LockSkillAim));
            Boss.CancelInvoke(nameof(Boss.SpawnSkillEffect));
            Boss.CancelInvoke(nameof(Boss.ChangeSkillToPursuit));
        }
    }
}
