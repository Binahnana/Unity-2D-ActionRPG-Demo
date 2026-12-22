using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class PlayerRunState : PlayerStateBase
    {
        public PlayerRunState(PlayerController player, StateMachine machine) : base(player, machine) { }
        public override void OnEnter()
        {
            Player.playerState = PlayerState.Run;
            Player.Animator.SetBool(PlayerController.HashIsRun, true);
            Player.UpdateRunLoopSFX();
        }
        public override void OnUpdate()
        {
            if (Time.time > Player.ComboResetUntil) Player.ComboStep = 0;
            Player.XInput = Input.GetAxisRaw("Horizontal");
            if (Player.CanAttack && Player.TryConsumeBufferedAttack(out bool isHeavy))
            {
                Player.NextAttackIsHeavy = isHeavy;
                Machine.ChangeState(Player.AttackState);
                return;
            }
            if (Input.GetKeyDown(KeyCode.K) && Player.candefend) { Machine.ChangeState(Player.DefendState); return; }
            if (Player.XInput == 0) { Machine.ChangeState(Player.IdleState); return; }
            Player.SetFacing(Player.XInput);
            if (Player.CanJump()) Machine.ChangeState(Player.JumpState);
            else if (Player.CanDash()) Machine.ChangeState(Player.DashState);
        }
        public override void OnExit() => Player.StopRunLoopSFX();
    }
}