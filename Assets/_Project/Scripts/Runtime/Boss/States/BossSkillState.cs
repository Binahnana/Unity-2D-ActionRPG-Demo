using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class BossSkillState : BossStateBase
    {
        private float _elapsed, _aimDelay, _nextSpawnTime, _endTime;
        private int _totalCount, _spawnedCount;
        private bool _aimLocked;
        public BossSkillState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.Skill;
            Boss.CanMove = false;
            Boss.LungeVelocityX = 0f;
            float speedMult = Boss.EffectiveAttackSpeed;
            _elapsed = 0f;
            _aimDelay = Boss.skillAimLockDelay / speedMult;
            float firstSpawn = Boss.skillDelay / speedMult;
            _totalCount = Boss.IsPhase2 ? Mathf.Max(1, Boss.phase2SkillPillarCount) : 1;
            _spawnedCount = 0;
            _nextSpawnTime = firstSpawn;
            _endTime = Mathf.Max(Boss.skillTime / speedMult, firstSpawn + (_totalCount - 1) * Boss.phase2SkillPillarInterval + 0.35f);
            _aimLocked = false;
            if (Boss.animator != null)
            {
                Boss.ResetActionTriggers();
                Boss.animator.SetBool(BossController.HashIsRun, false);
                Boss.animator.SetFloat(BossController.HashAnimSpeed, speedMult);
                Boss.animator.Play(BossController.HashSkillState, 0, 0f);
            }
            if (SoundManager.instance != null && Boss.skillCastSound != null) SoundManager.instance.PlaySFX(Boss.skillCastSound);
            if (_aimDelay <= 0f) { _aimLocked = true; Boss.LockSkillAim(); }
        }
        public override void OnUpdate()
        {
            _elapsed += Time.deltaTime;
            if (!_aimLocked && _elapsed >= _aimDelay)
            {
                _aimLocked = true;
                Boss.LockSkillAim();
            }
            // 二阶段错峰重新锁定玩家位置，连续落下三根暗影柱
            if (_spawnedCount < _totalCount && _elapsed >= _nextSpawnTime)
            {
                if (Boss.TargetLost()) { _spawnedCount = _totalCount; }
                else
                {
                    if (_spawnedCount > 0)
                    {
                        Boss.LockSkillAim();
                        float pitch = 1.0f + _spawnedCount * 0.12f;
                        if (SoundManager.instance != null && Boss.skillCastSound != null)
                            SoundManager.instance.PlaySFX(Boss.skillCastSound, 0.95f, pitch, pitch + 0.04f);
                    }
                    Boss.SpawnSkillEffect();
                    _spawnedCount++;
                    _nextSpawnTime += Boss.phase2SkillPillarInterval;
                }
            }
            if (_elapsed >= _endTime) Boss.ChangeState(BossState.Pursuit, true);
        }
    }
}