using UnityEngine;
namespace Demo
{
    // 受击闪白：共用静态材质 + Update/unscaledDeltaTime 零 GC 驱动
    public class SpriteHitFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float defaultDuration = 0.08f;
        private static Material _sharedFlashMaterial;
        private Material _originalMaterial;
        private Color _originalColor = Color.white;
        private bool _isFlashing, _hasCustomBaseColor;
        private float _flashRemaining;
        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null) { _originalMaterial = spriteRenderer.sharedMaterial; _originalColor = spriteRenderer.color; }
        }
        private void Update()
        {
            if (!_isFlashing) return;
            _flashRemaining -= Time.unscaledDeltaTime;
            if (_flashRemaining <= 0f) RestoreOriginal();
        }
        private void OnDisable() => RestoreOriginal();
        public void SetBaseColor(Color color)
        {
            _originalColor = color;
            _hasCustomBaseColor = true;
            if (!_isFlashing && spriteRenderer != null) spriteRenderer.color = color;
        }
        public void TriggerFlash(float duration = -1f)
        {
            if (spriteRenderer == null || !isActiveAndEnabled) return;
            Material flashMat = GetOrCreateFlashMaterial();
            if (flashMat == null) return;
            float time = duration > 0f ? duration : defaultDuration;
            if (!_isFlashing)
            {
                _originalMaterial = spriteRenderer.sharedMaterial;
                if (!_hasCustomBaseColor) _originalColor = spriteRenderer.color;
                _isFlashing = true;
            }
            spriteRenderer.sharedMaterial = flashMat;
            spriteRenderer.color = flashColor;
            _flashRemaining = Mathf.Max(_flashRemaining, time);
        }
        private void RestoreOriginal()
        {
            if (_isFlashing && spriteRenderer != null)
            {
                if (_originalMaterial != null) spriteRenderer.sharedMaterial = _originalMaterial;
                spriteRenderer.color = _originalColor;
            }
            _isFlashing = false;
            _flashRemaining = 0f;
        }
        private static Material GetOrCreateFlashMaterial()
        {
            if (_sharedFlashMaterial != null) return _sharedFlashMaterial;
            Shader shader = Shader.Find("GUI/Text Shader");
            return shader == null ? null : _sharedFlashMaterial = new Material(shader) { name = "Shared_SpriteHitFlash_Mat" };
        }
    }
}