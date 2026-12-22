using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class BossTakeDamageState : BossStateBase
    {
        private float _elapsed;
        public BossTakeDamageState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.TakeDamage;
            Boss.CanMove = false;
            _elapsed = 0f;
            if (Boss.animator != null)
            {
                Boss.ResetActionTriggers();
                Boss.animator.SetBool(BossController.HashIsRun, false);
                Boss.animator.Play(BossController.HashTakeDmgState, 0, 0f);
            }
        }
        public override void OnUpdate()
        {
            _elapsed += Time.deltaTime;
            if (_elapsed >= Boss.hurtTime) Boss.ChangeState(BossState.Pursuit);
        }
    }
}