using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class BossPursuitState : BossStateBase
    {
        public BossPursuitState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.Pursuit;
            Boss.CanMove = true;
            if (Boss.animator != null)
            {
                Boss.ResetActionTriggers();
                Boss.animator.SetFloat(BossController.HashAnimSpeed, Boss.EffectiveAttackSpeed);
                Boss.animator.SetBool(BossController.HashIsRun, true);
                if (Boss.animator.GetCurrentAnimatorStateInfo(0).shortNameHash != BossController.HashMoveState)
                    Boss.animator.Play(BossController.HashMoveState, 0, 0f);
            }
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