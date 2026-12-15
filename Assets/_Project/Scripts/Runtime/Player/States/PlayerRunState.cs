using Demo.Core;
using UnityEngine;


namespace Demo
{
 
    public class PlayerRunState : PlayerStateBase
    {
        public PlayerRunState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.playerState = PlayerState.Run;
            Player.Animator.SetBool("Isrun", true);
            Player.UpdateRunLoopSFX();
        }

        public override void OnUpdate()
        {
          
            Player.XInput = Input.GetAxisRaw("Horizontal");
            
            if(Input.GetKeyDown(KeyCode.J )&& Player.CanAttack)
            {
                Machine.ChangeState(Player.AttackState);
                return;
            }
            if(Input.GetKeyDown(KeyCode.K)&&Player.candefend)
            {
                Machine.ChangeState(Player.DefendState);
                return;
            }
            if (Player.XInput == 0)
            {
                Machine.ChangeState(Player.IdleState);
                return;
            }
            else
            {
               
                Player.SetFacing(Player.XInput);
            }
            if (Player.CanJump())
            {
                Machine.ChangeState(Player.JumpState);
            }
            else if (Player.CanDash())
            {
                Machine.ChangeState(Player.DashState);
            }

        }

        public override void OnExit()
        {
         
         
                Player.StopRunLoopSFX();
            
        }
    }
}
