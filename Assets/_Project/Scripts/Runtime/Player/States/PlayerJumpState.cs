using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class PlayerJumpState : PlayerStateBase
    {
        private bool _jumpLeftGround;
        private float _jumpEnterTime;

        public PlayerJumpState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.playerState = PlayerState.Jump;
            Player.StopRunLoopSFX();
            Player.rb.linearVelocity = new Vector2(Player.rb.linearVelocity.x, Player.jumpVelocity);
            _jumpLeftGround = false;
            _jumpEnterTime = Time.time;
            Player.Animator.SetBool("IsAirborne", true);
            Player.SetAirborneFlag(true);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Player.jumpSound, 0.95f, 0.95f, 1.07f);
        }

        public override void OnUpdate()
        {
            if (Player.IsDead)
            {
                Machine.ChangeState(Player.DeadState);
                return;
            }

            Player.XInput = Input.GetAxisRaw("Horizontal");
            Player.SetFacing(Player.XInput);

            if (!Player.IsGrounded)
            {
                _jumpLeftGround = true;
            }
            else if (_jumpLeftGround)
            {
                Machine.ChangeState(Player.XInput != 0 ? Player.RunState : Player.IdleState);
                return;
            }
            else if (Time.time - _jumpEnterTime > Player.maxJumpTime)
            {
                Machine.ChangeState(Player.IdleState);
                return;
            }

            // 空中也要能冲刺：独立判断，不被上面落地那串 if/else 吃掉
            if (Player.CanDash())
            {
                Machine.ChangeState(Player.DashState);
                return;
            }
        }
    }
}
