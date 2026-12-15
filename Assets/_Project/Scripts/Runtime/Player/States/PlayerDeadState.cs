using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class PlayerDeadState : PlayerStateBase
    {
        public PlayerDeadState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.playerState = PlayerState.Dead;
            Player.StopRunLoopSFX();
            Player.XInput = 0;                       // 清掉残留的左右输入，否则尸体还会继续滑
            Player.rb.linearVelocity = new Vector2(0, 0);
            Player.rb.gravityScale = 0;
            Player.Isdead = true;
            Player.HPnow = 0f;
            Player.Animator.ResetTrigger("IsTakeDmg");
            Player.Animator.ResetTrigger("Isattack");
            Player.Animator.ResetTrigger("Isdash");
            Player.Animator.SetBool("Isdefend", false);
            Player.Animator.SetBool("Isrun", false);
            Player.Animator.SetBool("IsAirborne", false);
            Player.Animator.SetBool("Isdead", true);
            Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Player.deathSound, 1f, 0.97f, 1.03f);

            // 只广播"玩家死了"，怎么弹、弹多慢由 UI 自己决定（UIDeath 订阅）
            EventCenter.Publish(new PlayerDeadEvent());
        }

        public override void OnFixedUpdate()
        {
            Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
        }
    }
}
