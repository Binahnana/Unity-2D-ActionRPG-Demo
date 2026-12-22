using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class PlayerDefendState : PlayerStateBase
    {
        private float _defendEnterTime;
        public PlayerDefendState(PlayerController player, StateMachine machine) : base(player, machine) { }
        public override void OnEnter()
        {
            Player.StopRunLoopSFX();
            if (Player.IsDead) return;
            Player.playerState = PlayerState.Defend;
            Player.candefend = false;
            _defendEnterTime = Time.time;
            Player.XInput = 0;
            Player.rb.linearVelocityX = 0;
            Player.CanAttack = false;
            Player.Animator.SetBool(PlayerController.HashIsDefend, true);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Player.defendSound, 0.9f, 0.96f, 1.05f);
        }
        public override void OnUpdate()
        {
            if (Player.IsDead) return;
            if (!Input.GetKey(KeyCode.K) || Time.time - _defendEnterTime >= Player.defendtime)
            {
                Player.XInput = Input.GetAxisRaw("Horizontal");
                Machine.ChangeState(Player.XInput != 0 ? Player.RunState : Player.IdleState);
                return;
            }
            // 反击斩播完、盾还没放下来时恢复举盾姿势
            if (!Player.Animator.GetBool(PlayerController.HashIsDefend))
            {
                AnimatorStateInfo st = Player.Animator.GetCurrentAnimatorStateInfo(0);
                if (st.shortNameHash != PlayerController.HashAttackState && !Player.Animator.IsInTransition(0))
                    Player.Animator.SetBool(PlayerController.HashIsDefend, true);
            }
        }
        public override void OnFixedUpdate() =>
            Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
        public override void OnExit()
        {
            Player.Animator.SetBool(PlayerController.HashIsDefend, false);
            Player.CanAttack = true;
            Player.StartDefendCooldown();
        }
    }
}