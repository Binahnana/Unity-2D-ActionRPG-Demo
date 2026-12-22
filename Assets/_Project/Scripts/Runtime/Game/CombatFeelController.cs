using Demo.Core;
using Unity.Cinemachine;
using UnityEngine;
namespace Demo
{
    // 打击感总控：顿帧 + Cinemachine 震屏，Update/unscaledDeltaTime 驱动实现零 GC 并保留最强反馈
    public class CombatFeelController : MonoBehaviour
    {
        [SerializeField] private CinemachineCameraOffset cameraOffset;
        [SerializeField] private float shakeMultiplier = 2.2f;
        [Range(0f, 0.2f)]
        [SerializeField] private float hitstopTimeScale = 0.04f;
        private bool _hitstopActive, _shakeActive;
        private float _hitstopRemaining, _shakeRemaining, _shakeDuration, _shakeIntensity;
        private void Awake()
        {
            if (cameraOffset == null) cameraOffset = GetComponent<CinemachineCameraOffset>();
            if (cameraOffset == null) cameraOffset = gameObject.AddComponent<CinemachineCameraOffset>();
            cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
            cameraOffset.PreserveComposition = false;
            cameraOffset.Offset = Vector3.zero;
        }
        private void OnEnable() => EventCenter.Subscribe<HitFeedbackEvent>(OnHitFeedback);
        private void OnDisable() { EventCenter.Unsubscribe<HitFeedbackEvent>(OnHitFeedback); RestoreAll(); }
        private void OnHitFeedback(HitFeedbackEvent evt)
        {
            if (evt.HitstopDuration > 0f)
            {
                _hitstopRemaining = Mathf.Max(_hitstopRemaining, evt.HitstopDuration);
                if (!_hitstopActive)
                {
                    _hitstopActive = true;
                    Time.timeScale = hitstopTimeScale;
                }
            }
            if (evt.ShakeIntensity > 0f && evt.ShakeDuration > 0f && cameraOffset != null)
            {
                float scaled = evt.ShakeIntensity * shakeMultiplier;
                if (!_shakeActive)
                {
                    _shakeActive = true;
                    _shakeIntensity = scaled;
                    _shakeRemaining = evt.ShakeDuration;
                    _shakeDuration = evt.ShakeDuration;
                }
                else
                {
                    _shakeIntensity = Mathf.Max(_shakeIntensity, scaled);
                    _shakeRemaining = Mathf.Max(_shakeRemaining, evt.ShakeDuration);
                    _shakeDuration = Mathf.Max(_shakeDuration, _shakeRemaining);
                }
            }
        }
        private void Update()
        {
            float dt = Time.unscaledDeltaTime; // 顿帧期间 timeScale 接近 0，必须用真实时间
            if (_hitstopActive)
            {
                _hitstopRemaining -= dt;
                if (_hitstopRemaining <= 0f)
                {
                    _hitstopActive = false;
                    _hitstopRemaining = 0f;
                    Time.timeScale = 1f;
                }
            }
            if (_shakeActive && cameraOffset != null)
            {
                _shakeRemaining -= dt;
                if (_shakeRemaining <= 0f)
                {
                    _shakeActive = false;
                    _shakeRemaining = 0f;
                    _shakeDuration = 0f;
                    _shakeIntensity = 0f;
                    cameraOffset.Offset = Vector3.zero;
                }
                else
                {
                    float damp = _shakeDuration > 0f ? Mathf.Clamp01(_shakeRemaining / _shakeDuration) : 0f;
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float mag = _shakeIntensity * damp * Random.Range(0.65f, 1f);
                    cameraOffset.Offset = new Vector3(Mathf.Cos(angle) * mag, Mathf.Sin(angle) * mag, 0f);
                }
            }
        }
        private void RestoreAll()
        {
            if (_hitstopActive) Time.timeScale = 1f;
            _hitstopActive = false;
            _hitstopRemaining = 0f;
            _shakeActive = false;
            _shakeRemaining = 0f;
            _shakeDuration = 0f;
            _shakeIntensity = 0f;
            if (cameraOffset != null) cameraOffset.Offset = Vector3.zero;
        }
    }
}