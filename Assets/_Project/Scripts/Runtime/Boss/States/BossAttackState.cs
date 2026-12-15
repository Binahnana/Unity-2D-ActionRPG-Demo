using Demo.Core;

namespace Demo
{
    /// <summary>
    /// Boss 近战镰刀挥砍状态：按 attackSoundDelay 预约音效、attackDelay 预约判定盒、attackTime 回 Pursuit；
    /// 被打断时取消全部预约，防止隔空补刀。
    /// </summary>
    public class BossAttackState : BossStateBase
    {
        public BossAttackState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

        public override void OnEnter()
        {
            Boss.currentState = BossState.Attack;
            Boss.CanMove = false;
            if (Boss.animator != null)
            {
                Boss.animator.SetBool("Isrun", false);
                Boss.animator.SetTrigger("IsAttack");
            }

            float soundDelay = Boss.attackSoundDelay >= 0f ? Boss.attackSoundDelay : Boss.attackDelay;
            if (soundDelay <= 0f) Boss.PlayAttackSound();
            else Boss.Invoke(nameof(Boss.PlayAttackSound), soundDelay);

            Boss.Invoke(nameof(Boss.ChangeAttackToPursuit), Boss.attackTime);
            Boss.Invoke(nameof(Boss.AttackBox), Boss.attackDelay);
        }

        public override void OnUpdate()
        {
            // 兜底：定时器意外丢失时也不能永远卡在 Attack
            if (!Boss.IsInvoking(nameof(Boss.ChangeAttackToPursuit)))
            {
                Boss.ChangeAttackToPursuit();
            }
        }

        public override void OnExit()
        {
            Boss.CancelInvoke(nameof(Boss.ChangeAttackToPursuit));
            Boss.CancelInvoke(nameof(Boss.AttackBox));
            Boss.CancelInvoke(nameof(Boss.PlayAttackSound));
        }
    }
}
