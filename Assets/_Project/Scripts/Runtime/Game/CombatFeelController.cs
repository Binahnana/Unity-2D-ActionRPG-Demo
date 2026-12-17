using System.Collections;
using Demo.Core;
using Unity.Cinemachine;
using UnityEngine;
namespace Demo
{
    // 打击感总控：顿帧 + Cinemachine 震屏；CameraOffset 在 Finalize 阶段叠加，绕过 PositionComposer 的阻尼与死区
    public class CombatFeelController : MonoBehaviour
    {
        [SerializeField] private CinemachineCameraOffset cameraOffset;
        [SerializeField] private float shakeMultiplier = 2.2f;
        [Range(0f, 0.2f)]
        [SerializeField] private float hitstopTimeScale = 0.04f;
        private Coroutine _hitstopRoutine, _shakeRoutine;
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
                if (_hitstopRoutine != null) StopCoroutine(_hitstopRoutine);
                _hitstopRoutine = StartCoroutine(HitstopCoroutine(evt.HitstopDuration));
            }
            if (evt.ShakeIntensity > 0f && evt.ShakeDuration > 0f && cameraOffset != null)
            {
                if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
                _shakeRoutine = StartCoroutine(ShakeCoroutine(evt.ShakeIntensity, evt.ShakeDuration));
            }
        }
        private IEnumerator HitstopCoroutine(float duration)
        {
            Time.timeScale = hitstopTimeScale;
            // 顿帧期间 timeScale 接近 0，必须用真实时间等待
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            _hitstopRoutine = null;
        }
        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            float scaledIntensity = intensity * shakeMultiplier;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float damp = 1f - Mathf.Clamp01(elapsed / duration);
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float mag = scaledIntensity * damp * Random.Range(0.65f, 1f);
                cameraOffset.Offset = new Vector3(Mathf.Cos(angle) * mag, Mathf.Sin(angle) * mag, 0f);
                yield return null;
                elapsed += Time.unscaledDeltaTime; // 顿帧期间画面也能抖动
            }
            cameraOffset.Offset = Vector3.zero;
            _shakeRoutine = null;
        }
        private void RestoreAll()
        {
            if (_hitstopRoutine != null) { StopCoroutine(_hitstopRoutine); _hitstopRoutine = null; Time.timeScale = 1f; }
            if (_shakeRoutine != null) { StopCoroutine(_shakeRoutine); _shakeRoutine = null; }
            if (cameraOffset != null) cameraOffset.Offset = Vector3.zero;
        }
    }
}
