using Demo.Core;
using UnityEngine;

namespace Demo
{
  
    public class PlayerDashState : PlayerStateBase
    {
        private float _enterTime;
        private float _dashDir;

        public PlayerDashState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.playerState = PlayerState.Dash;
            Player.StopRunLoopSFX();
            Player.Animator.SetTrigger("Isdash");
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlaySFX(Player.dashSound, 1f, 0.95f, 1.06f);
            }
            Player.Animator.SetBool("IsAirborne", false);
            _enterTime = Time.time;
            _dashDir = Player.Isleft ? -1f : 1f;
        }
        

        public override void OnUpdate()
        {
            
            if(Player.IsDead)
            {
                Machine.ChangeState(Player.DeadState);
                return;
            }
            Player.XInput = Input.GetAxisRaw("Horizontal");
        
            if (Time.time - _enterTime >= Player.dashTime)
            {
                Player.dashCdEnd = Time.time + Player.dashCooldown;
                Machine.ChangeState(Player.XInput != 0f ? Player.RunState : Player.IdleState);
                return;
            }
        }

        public override void OnFixedUpdate()
        {
           
            Player.rb.linearVelocity = new Vector2(_dashDir * Player.dashlength, Player.rb.linearVelocity.y);
        }

        public override void OnExit()
        {
          
            Player.ResetAirborneFlag();
            
        }
    }
}
