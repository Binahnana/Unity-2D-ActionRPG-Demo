using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 攻击状态：播攻击动画，预约攻击音效、前摇后出判定盒、攻击时长结束回 Pursuit；
    /// 被打断时取消所有预约，防止“隔空补刀”。
    /// </summary>
    public class EnemyAttackState : EnemyStateBase
    {
        public EnemyAttackState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Attack;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.animator.SetTrigger("IsAttack");

            float soundDelay = Enemy.attackSoundDelay >= 0f ? Enemy.attackSoundDelay : Enemy.attackDelay;
            if (soundDelay <= 0f) Enemy.PlayAttackSound();
            else Enemy.Invoke(nameof(Enemy.PlayAttackSound), soundDelay);

            Enemy.Invoke(nameof(Enemy.ChangeAttackToPursuit), Enemy.attackTime);   // 攻击状态时长 = Attack clip 长度
            Enemy.Invoke(nameof(Enemy.AttackBox), Enemy.attackDelay);              // 前摇：到命中帧才生成判定盒
        }

        public override void OnUpdate()
        {
            // 兜底：万一攻击定时器丢了（物体被停用等），也不能永远卡在 Attack
            if (!Enemy.IsInvoking(nameof(Enemy.ChangeAttackToPursuit)))
            {
                Enemy.ChangeAttackToPursuit();
            }
        }

        public override void OnExit()
        {
            Enemy.CancelInvoke(nameof(Enemy.ChangeAttackToPursuit));
            Enemy.CancelInvoke(nameof(Enemy.AttackBox));          // 被断招时前摇判定盒不能再生成
            Enemy.CancelInvoke(nameof(Enemy.PlayAttackSound));
        }
    }
}
