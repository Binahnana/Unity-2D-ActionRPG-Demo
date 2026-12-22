using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class BossAttackState : BossStateBase
    {
        private const float DoubleSlashLungeDuration = 0.18f;
        private float _elapsed, _swingDuration, _hitDelay, _soundDelay;
        private bool _hitboxSpawned, _soundPlayed, _secondSlashStarted;
        public BossAttackState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.Attack;
            Boss.CanMove = false;
            Boss.LungeVelocityX = 0f;
            float speedMult = Boss.EffectiveAttackSpeed;
            _swingDuration = Boss.attackTime / speedMult;
            _hitDelay = Boss.attackDelay / speedMult;
            _soundDelay = (Boss.attackSoundDelay >= 0f ? Boss.attackSoundDelay : Boss.attackDelay) / speedMult;
            _elapsed = 0f;
            _hitboxSpawned = false;
            _soundPlayed = false;
            _secondSlashStarted = false;
            if (Boss.PlayerTarget != null) Boss.SetDir(Boss.PlayerTarget.position.x >= Boss.transform.position.x);
            if (Boss.animator != null)
            {
                Boss.ResetActionTriggers();
                Boss.animator.SetBool(BossController.HashIsRun, false);
                Boss.animator.SetFloat(BossController.HashAnimSpeed, speedMult);
                Boss.animator.Play(BossController.HashAttackState, 0, 0f);
            }
            if (_soundDelay <= 0f) { _soundPlayed = true; Boss.PlayAttackSound(0.95f, 1.05f); }
        }
        public override void OnUpdate()
        {
            _elapsed += Time.deltaTime;
            if (_secondSlashStarted)
                Boss.LungeVelocityX = _elapsed < DoubleSlashLungeDuration
                    ? (Boss.IsRight ? 1f : -1f) * Boss.phase2DoubleSlashLungeSpeed
                    : 0f;
            if (!_soundPlayed && _elapsed >= _soundDelay)
            {
                _soundPlayed = true;
                Boss.PlayAttackSound(_secondSlashStarted ? 1.08f : 0.95f, _secondSlashStarted ? 1.16f : 1.05f);
            }
            if (!_hitboxSpawned && _elapsed >= _hitDelay)
            {
                _hitboxSpawned = true;
                Boss.AttackBox();
            }
            // 二阶段第一刀收尾前衔接镰刀追击二连斩
            if (Boss.IsPhase2 && !_secondSlashStarted && _elapsed >= _swingDuration * 0.82f &&
                !Boss.TargetLost() && Boss.PlayerTarget != null &&
                Mathf.Abs(Boss.PlayerTarget.position.x - Boss.transform.position.x) <= Boss.Attacklength * 1.55f)
            {
                _secondSlashStarted = true;
                _elapsed = 0f;
                _hitboxSpawned = false;
                _soundPlayed = _soundDelay <= 0f;
                Boss.SetDir(Boss.PlayerTarget.position.x >= Boss.transform.position.x);
                Boss.LungeVelocityX = (Boss.IsRight ? 1f : -1f) * Boss.phase2DoubleSlashLungeSpeed;
                if (Boss.animator != null) Boss.animator.Play(BossController.HashAttackState, 0, 0f);
                if (_soundPlayed) Boss.PlayAttackSound(1.08f, 1.16f);
                return;
            }
            if (_elapsed >= _swingDuration) Boss.ChangeState(BossState.Pursuit, true);
        }
        public override void OnExit() => Boss.LungeVelocityX = 0f;
    }
}