using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class PlayerIdleState : PlayerStateBase
    {
        public PlayerIdleState(PlayerController player, StateMachine machine) : base(player, machine) { }
        public override void OnEnter()
        {
            Player.playerState = PlayerState.Idle;
            Player.Animator.SetBool("Isrun", false);
        }
        public override void OnUpdate()
        {
            Player.XInput = Input.GetAxisRaw("Horizontal");
            if (Input.GetKeyDown(KeyCode.J) && Player.CanAttack) { Machine.ChangeState(Player.AttackState); return; }
            if (Input.GetKeyDown(KeyCode.K) && Player.CanAttack && Player.candefend) { Machine.ChangeState(Player.DefendState); return; }
            if (Player.XInput != 0f) Machine.ChangeState(Player.RunState);
            else if (Player.CanJump()) Machine.ChangeState(Player.JumpState);
            else if (Player.CanDash()) Machine.ChangeState(Player.DashState);
        }
    }
}
