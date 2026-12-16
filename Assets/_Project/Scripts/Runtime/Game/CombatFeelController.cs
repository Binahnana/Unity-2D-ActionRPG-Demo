using System.Collections;
using Demo.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 战斗打击感总控（顿帧 Hitstop + Cinemachine 相机震屏）。
    /// 挂在场景中常驻激活的 CinemachineCamera 物体上，通过 EventCenter 监听 HitFeedbackEvent。
    /// 震屏使用 CinemachineCameraOffset 在 Finalize 阶段直接叠加到输出画面，避免被 PositionComposer 的阻尼与死区吞掉。
    /// </summary>
    public class CombatFeelController : MonoBehaviour
    {
        [Header("相机偏移组件（留空会自动获取或挂载 CinemachineCameraOffset）")]
        [SerializeField] private CinemachineCameraOffset cameraOffset;

        [Header("震屏设置")]
        [Tooltip("震屏幅度全局倍率（2D 正交相机视口较大时用于放大事件里的原始幅度）")]
        [SerializeField] private float shakeMultiplier = 2.2f;

        [Header("顿帧设置")]
        [Tooltip("顿帧时的时间流速：0 = 完全冻结，0.05 = 极慢动作")]
        [Range(0f, 0.2f)]
        [SerializeField] private float hitstopTimeScale = 0.04f;

        private Coroutine _hitstopRoutine;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            if (cameraOffset == null)
            {
                cameraOffset = GetComponent<CinemachineCameraOffset>();
            }

            if (cameraOffset == null)
            {
                cameraOffset = gameObject.AddComponent<CinemachineCameraOffset>();
            }

            // Finalize 阶段位于 PositionComposer 的阻尼与死区计算之后，偏移会直接叠加到最终输出
            cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
            cameraOffset.PreserveComposition = false;
            cameraOffset.Offset = Vector3.zero;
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
            if (evt.ShakeIntensity > 0f && evt.ShakeDuration > 0f && cameraOffset != null)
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
            float scaledIntensity = intensity * shakeMultiplier;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float damp = 1f - Mathf.Clamp01(elapsed / duration); // 随时间线性衰减，首帧即给足峰值冲击

                // 随机角度 + 最小保底半径，避免短脉冲偶发随机到接近 (0,0) 而看不出抖动
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float mag = scaledIntensity * damp * Random.Range(0.65f, 1f);
                cameraOffset.Offset = new Vector3(Mathf.Cos(angle) * mag, Mathf.Sin(angle) * mag, 0f);

                // 用 unscaledDeltaTime，保证顿帧期间画面也能干脆利落地抖动
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            cameraOffset.Offset = Vector3.zero;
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

            if (cameraOffset != null)
            {
                cameraOffset.Offset = Vector3.zero;
            }
        }
    }
}
