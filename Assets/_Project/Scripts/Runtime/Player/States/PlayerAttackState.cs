using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class PlayerAttackState : PlayerStateBase
    {
        private const float BaseClipDuration = 0.5f;
        private float _elapsed, _duration, _hitTime, _comboOpenTime, _lungeSpeed;
        private bool _hitboxSpawned, _isCounterSwing, _isAirAttack, _isHeavySwing;
        private Vector3 _baseScale;
        public PlayerAttackState(PlayerController player, StateMachine machine) : base(player, machine) { }
        public override void OnEnter()
        {
            _baseScale = Player.transform.localScale;
            Player.StopRunLoopSFX();
            if (Player.IsDead) return;
            Player.playerState = PlayerState.Attack;
            Player.CanAttack = false;
            _isCounterSwing = Player.counterSwing;
            if (_isCounterSwing)
            {
                _elapsed = 0f;
                _duration = BaseClipDuration / 1.35f;
                _hitTime = _duration;
                _comboOpenTime = _duration;
                _lungeSpeed = 0f;
                _hitboxSpawned = true;
                _isAirAttack = false;
                _isHeavySwing = false;
                Player.Animator.SetBool(PlayerController.HashIsAttacking, true);
                Player.Animator.SetFloat(PlayerController.HashAttackSpeed, 1.35f);
                Player.Animator.Play(PlayerController.HashAttackState, 0, 0f);
                return;
            }
            bool isHeavy = Player.NextAttackIsHeavy;
            Player.NextAttackIsHeavy = false;
            bool isAir = !Player.IsGrounded;
            if (!isAir && Time.time > Player.ComboResetUntil) Player.ComboStep = 0;
            StartSwing(isHeavy, isAir);
        }
        private void StartSwing(bool isHeavy, bool isAir)
        {
            _elapsed = 0f;
            _hitboxSpawned = false;
            _isAirAttack = isAir;
            _isCounterSwing = false;
            Player.transform.localScale = _baseScale;
            float animSpeed, dmgMult, boxScale, boxYOffset, hitstop, shake, shakeDur, minPitch, maxPitch;
            int stateHash = isAir ? PlayerController.HashAirAttackState : PlayerController.HashLight1State;
            if (isAir)
            {
                Player.ComboStep = 0;
                _isHeavySwing = isHeavy;
                _lungeSpeed = 0f;
                if (isHeavy)
                {
                    animSpeed = 0.95f; dmgMult = 1.35f; boxScale = 1.25f; boxYOffset = -0.20f;
                    hitstop = 0.075f; shake = 0.30f; shakeDur = 0.14f; minPitch = 0.85f; maxPitch = 0.94f;
                }
                else
                {
                    animSpeed = 1.25f; dmgMult = 1.10f; boxScale = 1.15f; boxYOffset = -0.15f;
                    hitstop = 0.055f; shake = 0.24f; shakeDur = 0.12f; minPitch = 1.12f; maxPitch = 1.22f;
                }
                // 每次腾空只给一次滞空托举，防止无限浮空
                if (!Player.UsedAirAttackStall)
                {
                    Player.UsedAirAttackStall = true;
                    if (Player.rb.linearVelocity.y < Player.airAttackLiftVelocity)
                        Player.rb.linearVelocity = new Vector2(Player.rb.linearVelocity.x * 0.8f, Player.airAttackLiftVelocity);
                }
            }
            else
            {
                int nextStep = isHeavy ? 3 : (Player.ComboStep == 1 ? 2 : (Player.ComboStep == 2 ? 3 : 1));
                Player.ComboStep = nextStep;
                stateHash = nextStep == 1 ? PlayerController.HashLight1State : nextStep == 2 ? PlayerController.HashLight2State : PlayerController.HashHeavyState;
                boxYOffset = 0f;
                if (nextStep == 1)
                {
                    _isHeavySwing = false;
                    animSpeed = 1.20f; dmgMult = 1.00f; boxScale = 1.00f; _lungeSpeed = 2.2f;
                    hitstop = 0.045f; shake = 0.18f; shakeDur = 0.12f; minPitch = 0.98f; maxPitch = 1.06f;
                }
                else if (nextStep == 2)
                {
                    _isHeavySwing = false;
                    animSpeed = 1.35f; dmgMult = 1.15f; boxScale = 1.08f; _lungeSpeed = 3.6f;
                    hitstop = 0.055f; shake = 0.23f; shakeDur = 0.12f; minPitch = 1.08f; maxPitch = 1.16f;
                }
                else
                {
                    _isHeavySwing = true;
                    animSpeed = 0.78f; dmgMult = 1.65f; boxScale = 1.35f; _lungeSpeed = 5.4f;
                    hitstop = 0.095f; shake = 0.38f; shakeDur = 0.16f; minPitch = 0.74f; maxPitch = 0.83f;
                }
            }
            Player.CurrentAttackDamageMultiplier = dmgMult;
            Player.CurrentAttackBoxScale = boxScale;
            Player.CurrentAttackBoxYOffset = boxYOffset;
            Player.CurrentAttackHitstop = hitstop;
            Player.CurrentAttackShake = shake;
            Player.CurrentAttackShakeDuration = shakeDur;
            Player.CurrentAttackIsHeavy = _isHeavySwing;
            _duration = BaseClipDuration / animSpeed;
            _hitTime = _duration * (stateHash == PlayerController.HashHeavyState ? 0.55f : 0.38f);
            _comboOpenTime = _duration * (_isHeavySwing ? 0.85f : 0.62f);
            if (!isAir) Player.ComboResetUntil = Time.time + _duration + Player.comboResetWindow;
            Player.Animator.SetBool(PlayerController.HashIsAttacking, true);
            Player.Animator.SetFloat(PlayerController.HashAttackSpeed, animSpeed);
            Player.Animator.Play(stateHash, 0, 0f);
            if (SoundManager.instance != null)
            {
                if (Player.attackSound != null) SoundManager.instance.PlaySFX(Player.attackSound, _isHeavySwing ? 1.08f : 1f, minPitch, maxPitch);
                else SoundManager.instance.PlaySFX(0);
            }
            EventCenter.Publish(new ComboStateChangedEvent(Player.ComboStep, _isHeavySwing, _isAirAttack));
        }
        public override void OnUpdate()
        {
            if (Player.IsDead) { Machine.ChangeState(Player.DeadState); return; }
            _elapsed += Time.deltaTime;
            // 重斩前摇微幅蓄力放大脉动，不碰颜色避免与受击闪白冲突
            if (_isHeavySwing && !_isCounterSwing)
            {
                float scaleFactor = _elapsed < _hitTime
                    ? Mathf.Lerp(1f, 1.07f, Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, _hitTime)))
                    : Mathf.Lerp(1.07f, 1f, Mathf.Clamp01((_elapsed - _hitTime) / Mathf.Max(0.01f, _duration - _hitTime)));
                Player.transform.localScale = _baseScale * scaleFactor;
            }
            if (!_hitboxSpawned && _elapsed >= _hitTime)
            {
                _hitboxSpawned = true;
                Player.AttackBox();
            }
            if (!_isCounterSwing && !_isAirAttack && _elapsed >= _comboOpenTime && Player.TryConsumeBufferedAttack(out bool nextHeavy))
            {
                float x = Input.GetAxisRaw("Horizontal");
                if (x != 0f) Player.SetFacing(x);
                StartSwing(nextHeavy, false);
                return;
            }
            if (_elapsed >= _duration)
            {
                if (!_isCounterSwing)
                {
                    if (_isAirAttack || Player.ComboStep >= 3 || _isHeavySwing) { Player.ComboStep = 0; Player.ComboResetUntil = 0f; }
                    else Player.ComboResetUntil = Time.time + Player.comboResetWindow;
                }
                if (!Player.IsGrounded)
                {
                    Player.SkipNextJumpImpulse = true;
                    Machine.ChangeState(Player.JumpState);
                }
                else
                {
                    Player.XInput = Input.GetAxisRaw("Horizontal");
                    Machine.ChangeState(Player.XInput != 0f ? Player.RunState : Player.IdleState);
                }
            }
        }
        public override void OnFixedUpdate()
        {
            if (_isCounterSwing)
            {
                Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
                return;
            }
            if (_isAirAttack)
            {
                Player.XInput = Input.GetAxisRaw("Horizontal");
                Player.rb.linearVelocity = new Vector2(Player.XInput * Player.movespeed * Player.airAttackControlMultiplier, Player.rb.linearVelocity.y);
                return;
            }
            float lungeWindow = _duration * 0.45f;
            if (_elapsed < lungeWindow && _lungeSpeed > 0f)
            {
                float dir = Player.Isleft ? -1f : 1f;
                float damp = 1f - Mathf.Clamp01(_elapsed / lungeWindow);
                Player.rb.linearVelocity = new Vector2(dir * _lungeSpeed * damp, Player.rb.linearVelocity.y);
            }
            else Player.rb.linearVelocity = new Vector2(0f, Player.rb.linearVelocity.y);
        }
        public override void OnExit()
        {
            Player.Animator.SetBool(PlayerController.HashIsAttacking, false);
            Player.Animator.SetFloat(PlayerController.HashAttackSpeed, 1f);
            Player.SyncAirborneFlag();
            Player.transform.localScale = _baseScale;
            Player.counterSwing = false;
            Player.CanAttack = true;
            EventCenter.Publish(new ComboStateChangedEvent(0, false, false));
        }
    }
}