using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class PlayerTakeDamageState : PlayerStateBase
    {
        private float _takeDamageEnterTime;

        public PlayerTakeDamageState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.playerState = PlayerState.TakeDamage;
            Player.StopRunLoopSFX();
            Player.XInput = 0;
            Player.Animator.SetTrigger("IsTakeDmg");
            _takeDamageEnterTime = Time.time;
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Player.takeDamageSound, 1f, 0.94f, 1.06f);
        }

        public override void OnUpdate()
        {
            if (Player.IsDead) return;

            if (Time.time - _takeDamageEnterTime < Player.takeDamageTime) return;

            Player.XInput = Input.GetAxisRaw("Horizontal");
            Machine.ChangeState(Player.XInput != 0 ? Player.RunState : Player.IdleState);
        }
    }
}
