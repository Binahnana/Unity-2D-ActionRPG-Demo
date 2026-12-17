using System.Collections;
using UnityEngine;
namespace Demo
{
    // 受击闪白：全怪物共用一份静态材质，避免每次受击实例化材质导致泄漏
    public class SpriteHitFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float defaultDuration = 0.08f;
        private static Material _sharedFlashMaterial;
        private Material _originalMaterial;
        private Color _originalColor = Color.white;
        private Coroutine _flashRoutine;
        private bool _isFlashing;
        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null) { _originalMaterial = spriteRenderer.sharedMaterial; _originalColor = spriteRenderer.color; }
        }
        private void OnDisable() => RestoreOriginal();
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
                if (!_isFlashing) { _originalMaterial = spriteRenderer.sharedMaterial; _originalColor = spriteRenderer.color; _isFlashing = true; }
                spriteRenderer.sharedMaterial = flashMat;
                spriteRenderer.color = flashColor;
                yield return new WaitForSecondsRealtime(duration); // 顿帧期间也能按时恢复
            }
            RestoreOriginal();
            _flashRoutine = null;
        }
        private void RestoreOriginal()
        {
            if (_flashRoutine != null) { StopCoroutine(_flashRoutine); _flashRoutine = null; }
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
            Shader shader = Shader.Find("GUI/Text Shader");
            return shader == null ? null : _sharedFlashMaterial = new Material(shader) { name = "Shared_SpriteHitFlash_Mat" };
        }
    }
}
