using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class PlayerDefendState : PlayerStateBase
    {
        private float _defendEnterTime;

        public PlayerDefendState(PlayerController player, StateMachine machine) : base(player, machine)
        {
        }

        public override void OnEnter()
        {
            Player.StopRunLoopSFX();
            if (Player.IsDead) return;
            Player.playerState = PlayerState.Defend;
            Player.candefend = false;                 // 举盾期间不能再次进防御
            _defendEnterTime = Time.time;
            Player.XInput = 0;
            Player.rb.linearVelocityX = 0;
            Player.CanAttack = false;
            Player.Animator.SetBool("Isdefend", true);
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(Player.defendSound, 0.9f, 0.96f, 1.05f);
        }

        public override void OnUpdate()
        {
            if (Player.IsDead) return;

            // 松开 K、或举盾到 defendtime 上限 → 收盾
            if (!Input.GetKey(KeyCode.K) || Time.time - _defendEnterTime >= Player.defendtime)
            {
                Player.XInput = Input.GetAxisRaw("Horizontal");
                Machine.ChangeState(Player.XInput != 0 ? Player.RunState : Player.IdleState);
                return;
            }

            // 反击斩播完、盾还没放下来 → 回到举盾姿势继续格挡
            if (!Player.Animator.GetBool("Isdefend"))
            {
                var st = Player.Animator.GetCurrentAnimatorStateInfo(0);
                if (!st.IsName("attack") && !Player.Animator.IsInTransition(0))
                    Player.Animator.SetBool("Isdefend", true);
            }
        }

        public override void OnFixedUpdate()
        {
            Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
        }

        public override void OnExit()
        {
            Player.Animator.SetBool("Isdefend", false);
            Player.CanAttack = true;
            // 冷却从"收盾"开始算，收盾 defendcooldowntime 秒后才能再举
            Player.ScheduleResetDefendCooldown();
        }
    }
}
