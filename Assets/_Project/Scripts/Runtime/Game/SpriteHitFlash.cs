using System.Collections;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 2D 角色/怪物受击闪白效果组件。
    /// 原理：所有怪物共享同一份纯白闪白材质（零材质实例化泄漏），受击时切到闪白材质 0.08 秒后再切回原材质。
    /// </summary>
    public class SpriteHitFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float defaultDuration = 0.08f;

        // 全游戏所有怪物共用同一份闪白材质，避免每次挨打 new Material 导致内存泄漏
        private static Material _sharedFlashMaterial;

        private Material _originalMaterial;
        private Color _originalColor = Color.white;
        private Coroutine _flashRoutine;
        private bool _isFlashing;

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                _originalMaterial = spriteRenderer.sharedMaterial;
                _originalColor = spriteRenderer.color;
            }
        }

        private void OnDisable()
        {
            RestoreOriginal();
        }

        /// <summary>
        /// 触发一次受击闪白（受击脚本只需调这一行）。
        /// </summary>
        public void TriggerFlash(float duration = -1f)
        {
            if (spriteRenderer == null || !isActiveAndEnabled) return;

            float time = duration > 0f ? duration : defaultDuration;
            if (_flashRoutine != null) StopCoroutine(_flashRoutine);
            _flashRoutine = StartCoroutine(FlashCoroutine(time));
        }

        private IEnumerator FlashCoroutine(float duration)
        {
            Material flashMat = GetOrCreateFlashMaterial();
            if (flashMat != null)
            {
                if (!_isFlashing)
                {
                    _originalMaterial = spriteRenderer.sharedMaterial;
                    _originalColor = spriteRenderer.color;
                    _isFlashing = true;
                }

                spriteRenderer.sharedMaterial = flashMat;
                spriteRenderer.color = flashColor;

                // 用真实时间等待：即使正好在顿帧期间也能利落闪白并及时恢复
                yield return new WaitForSecondsRealtime(duration);
            }

            RestoreOriginal();
            _flashRoutine = null;
        }

        private void RestoreOriginal()
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            if (_isFlashing && spriteRenderer != null)
            {
                if (_originalMaterial != null) spriteRenderer.sharedMaterial = _originalMaterial;
                spriteRenderer.color = _originalColor;
            }

            _isFlashing = false;
        }

        private static Material GetOrCreateFlashMaterial()
        {
            if (_sharedFlashMaterial != null) return _sharedFlashMaterial;

            // GUI/Text Shader 会用 color 填充整个像素的非透明区域，实现经典纯白受击剪影闪白
            Shader shader = Shader.Find("GUI/Text Shader");
            if (shader == null) return null;

            _sharedFlashMaterial = new Material(shader) { name = "Shared_SpriteHitFlash_Mat" };
            return _sharedFlashMaterial;
        }
    }
}
