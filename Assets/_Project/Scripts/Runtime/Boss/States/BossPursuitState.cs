using Demo.Core;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// Boss 追击状态：朝玩家移动；进入近战距离切 Attack，技能冷却好且在施法距离内切 Skill；
    /// 玩家死亡或目标丢失则清空目标并回 Idle 守关。
    /// </summary>
    public class BossPursuitState : BossStateBase
    {
        public BossPursuitState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

        public override void OnEnter()
        {
            Boss.currentState = BossState.Pursuit;
            Boss.CanMove = true;
            if (Boss.animator != null) Boss.animator.SetBool("Isrun", true);
        }

        public override void OnUpdate()
        {
            if (Boss.TargetLost())
            {
                Boss.ClearPlayerTarget();
                Boss.ChangeState(BossState.Idle);
                return;
            }

            Transform target = Boss.PlayerTarget;
            if (target == null)
            {
                Boss.ClearPlayerTarget();
                Boss.ChangeState(BossState.Idle);
                return;
            }

            Boss.SetDir(target.position.x >= Boss.transform.position.x);

            if (Mathf.Abs(target.position.x - Boss.transform.position.x) <= Boss.Attacklength)
            {
                Boss.ChangeState(BossState.Attack);
                return;
            }

            if (Boss.CanUseSkill() && Boss.IsPlayerInSkillRange())
            {
                Boss.MarkSkillUsed();
                Boss.ChangeState(BossState.Skill, true);
            }
        }
    }
}
