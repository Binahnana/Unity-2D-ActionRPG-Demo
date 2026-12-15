using Demo.Core;

using UnityEngine;

namespace Demo
{

    public class PlayerAttackState : PlayerStateBase
    {
        private bool _attackingNow;
        private float _enterTime;

        public PlayerAttackState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.StopRunLoopSFX();
            Player.XInput = 0;
            if (Player.IsDead) return;
            Player.playerState = PlayerState.Attack;
            _attackingNow = false;
            Player.CanAttack = false;
            _enterTime = Time.time;
            Player.Animator.SetTrigger("Isattack");
            Player.ScheduleAttackBox(0.2f);
            if (!Player.counterSwing && SoundManager.instance != null)
            {
                if (Player.attackSound != null) SoundManager.instance.PlaySFX(Player.attackSound, 1f, 0.93f, 1.07f);
                else SoundManager.instance.PlaySFX(0);
            }
        }

        public override void OnUpdate()
        {
            if (Player.DetectAttack())
            {
                _attackingNow = true;
                return;
            }
            if (_attackingNow)
            {
                Machine.ChangeState(Machine.PreviousState ?? Player.IdleState);
                return;
            }
            if (Time.time - _enterTime > 0.5f)
            {
                Machine.ChangeState(Machine.PreviousState ?? Player.IdleState);
                return;
            }
        }

        public override void OnExit()
        {
            Player.CancelAttackBox();
            Player.counterSwing = false;
            _attackingNow = false;
            Player.CanAttack = true;
        }
    }
}
