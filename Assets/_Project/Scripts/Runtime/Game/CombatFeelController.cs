using System.Collections;
using Demo.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 战斗打击感总控（顿帧 Hitstop + Cinemachine 相机震屏）。
    /// 挂在场景中常驻激活的 CinemachineCamera 物体上，通过 EventCenter 监听 HitFeedbackEvent。
    /// </summary>
    public class CombatFeelController : MonoBehaviour
    {
        [Header("相机组件（留空会自动获取当前物体上的 CinemachinePositionComposer）")]
        [SerializeField] private CinemachinePositionComposer positionComposer;

        [Header("顿帧设置")]
        [Tooltip("顿帧时的时间流速：0 = 完全冻结，0.05 = 极慢动作")]
        [Range(0f, 0.2f)]
        [SerializeField] private float hitstopTimeScale = 0.04f;

        private Vector3 _baseTargetOffset;
        private bool _hasBaseOffset;
        private Coroutine _hitstopRoutine;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            if (positionComposer == null)
            {
                positionComposer = GetComponent<CinemachinePositionComposer>();
            }

            if (positionComposer != null)
            {
                _baseTargetOffset = positionComposer.TargetOffset;
                _hasBaseOffset = true;
            }
        }

        private void OnEnable()
        {
            EventCenter.Subscribe<HitFeedbackEvent>(OnHitFeedback);
        }

        private void OnDisable()
        {
            EventCenter.Unsubscribe<HitFeedbackEvent>(OnHitFeedback);
            RestoreAll();
        }

        private void OnHitFeedback(HitFeedbackEvent evt)
        {
            // 1. 触发顿帧（Hitstop）
            if (evt.HitstopDuration > 0f)
            {
                if (_hitstopRoutine != null) StopCoroutine(_hitstopRoutine);
                _hitstopRoutine = StartCoroutine(HitstopCoroutine(evt.HitstopDuration));
            }

            // 2. 触发相机震屏（Camera Shake）
            if (evt.ShakeIntensity > 0f && evt.ShakeDuration > 0f && positionComposer != null)
            {
                if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
                _shakeRoutine = StartCoroutine(ShakeCoroutine(evt.ShakeIntensity, evt.ShakeDuration));
            }
        }

        private IEnumerator HitstopCoroutine(float duration)
        {
            Time.timeScale = hitstopTimeScale;

            // 【面试必考坑】顿帧期间游戏时间几乎暂停了，绝不能用 WaitForSeconds！
            // 必须用 WaitForSecondsRealtime（按现实世界真实秒数计时）！
            yield return new WaitForSecondsRealtime(duration);

            Time.timeScale = 1f;
            _hitstopRoutine = null;
        }

        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            if (!_hasBaseOffset)
            {
                _baseTargetOffset = positionComposer.TargetOffset;
                _hasBaseOffset = true;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                // 用 unscaledDeltaTime，保证顿帧期间画面也能干脆利落地抖动
                elapsed += Time.unscaledDeltaTime;
                float damp = 1f - Mathf.Clamp01(elapsed / duration); // 随时间线性衰减，手感更自然
                Vector2 rand = Random.insideUnitCircle * (intensity * damp);
                positionComposer.TargetOffset = _baseTargetOffset + new Vector3(rand.x, rand.y, 0f);
                yield return null;
            }

            positionComposer.TargetOffset = _baseTargetOffset;
            _shakeRoutine = null;
        }

        /// <summary>
        /// 切场景或组件关闭时强制恢复时间流速和镜头偏移，防止游戏卡在慢动作或镜头偏歪。
        /// </summary>
        private void RestoreAll()
        {
            if (_hitstopRoutine != null)
            {
                StopCoroutine(_hitstopRoutine);
                _hitstopRoutine = null;
                Time.timeScale = 1f;
            }

            if (_shakeRoutine != null)
            {
                StopCoroutine(_shakeRoutine);
                _shakeRoutine = null;
            }

            if (_hasBaseOffset && positionComposer != null)
            {
                positionComposer.TargetOffset = _baseTargetOffset;
            }
        }
    }
}
