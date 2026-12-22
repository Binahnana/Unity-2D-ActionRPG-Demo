using System;
using System.Collections;
using System.IO;
using Demo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Demo
{
    public class SceneLoadManager : MonoBehaviour
    {
        private static SceneLoadManager _instance;
        private static bool _isQuitting;
        public static SceneLoadManager Instance => EnsureInstance();
        public static bool IsBusy => _instance != null && _instance.IsLoading;
        public bool IsLoading { get; private set; }
        public float Progress { get; private set; }
        public event Action<float> OnProgressChanged;
        [SerializeField] private float fadeDuration = 0.18f;
        [SerializeField] private float minLoadingDuration = 0.25f;
        [SerializeField] private CanvasGroup overlayGroup;
        [SerializeField] private RectTransform progressFillRect;
        [SerializeField] private TMP_Text progressText;
        private int _lastDisplayedPercent = -1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState() { _instance = null; _isQuitting = false; }
        private static SceneLoadManager EnsureInstance()
        {
            if (_instance != null) return _instance;
            if (_isQuitting) return null;
            _instance = FindFirstObjectByType<SceneLoadManager>();
            if (_instance == null) _instance = new GameObject("[SceneLoadManager]").AddComponent<SceneLoadManager>();
            return _instance;
        }
        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        private void OnDestroy() { if (_instance == this) _instance = null; }
        private void OnApplicationQuit() => _isQuitting = true;
        public bool LoadScene(int buildIndex, Action onCompleted = null)
        {
            if (IsLoading) { Debug.LogWarning("[SceneLoadManager] 已有场景正在加载，忽略重复请求。"); return false; }
            if (buildIndex < 0 || buildIndex >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError($"[SceneLoadManager] 无效的场景构建索引：{buildIndex}");
                return false;
            }
            string path = SceneUtility.GetScenePathByBuildIndex(buildIndex);
            string sceneName = string.IsNullOrEmpty(path) ? string.Empty : Path.GetFileNameWithoutExtension(path);
            StartCoroutine(LoadSceneRoutine(true, buildIndex, sceneName, onCompleted));
            return true;
        }
        public bool LoadScene(string sceneName, Action onCompleted = null)
        {
            if (IsLoading) { Debug.LogWarning("[SceneLoadManager] 已有场景正在加载，忽略重复请求。"); return false; }
            if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[SceneLoadManager] 无效或未加入 Build Settings 的场景名：{sceneName}");
                return false;
            }
            StartCoroutine(LoadSceneRoutine(false, -1, sceneName, onCompleted));
            return true;
        }
        public bool ReloadCurrentScene(Action onCompleted = null) =>
            LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex, onCompleted);
        public bool LoadMainMenu(Action onCompleted = null) => LoadScene(0, onCompleted);
        public bool LoadGameplayScene(Action onCompleted = null) => LoadScene(1, onCompleted);
        private IEnumerator LoadSceneRoutine(bool useBuildIndex, int buildIndex, string sceneName, Action onCompleted)
        {
            IsLoading = true;
            bool loaded = false;
            Scene loadedScene = default;
            try
            {
                _lastDisplayedPercent = -1;
                Time.timeScale = 1f;
                EnsureOverlay();
                overlayGroup.gameObject.SetActive(true);
                overlayGroup.blocksRaycasts = true;
                SetProgress(0f);
                EventCenter.Publish(new SceneLoadStartedEvent(buildIndex, sceneName ?? string.Empty));
                yield return FadeOverlay(0f, 1f);
                // 确保黑屏遮罩至少完整渲染提交 1 帧再发起异步加载
                yield return null;
                AsyncOperation op = useBuildIndex
                    ? UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single)
                    : UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                if (op == null)
                {
                    Debug.LogError($"[SceneLoadManager] 异步加载场景失败：index={buildIndex}, name={sceneName}");
                    yield break;
                }
                op.allowSceneActivation = false;
                float elapsed = 0f, displayProgress = 0f;
                while (!(op.progress >= 0.9f && elapsed >= minLoadingDuration && displayProgress >= 0.995f))
                {
                    elapsed += Time.unscaledDeltaTime;
                    float raw = Mathf.Clamp01(op.progress / 0.9f);
                    float target = op.progress >= 0.9f && elapsed >= minLoadingDuration ? 1f : Mathf.Min(raw, 0.95f);
                    displayProgress = Mathf.MoveTowards(displayProgress, target, Time.unscaledDeltaTime * 2.5f);
                    SetProgress(displayProgress);
                    yield return null;
                }
                SetProgress(1f);
                op.allowSceneActivation = true;
                while (!op.isDone) yield return null;
                // 等 2 帧让新场景 Start 及存档延迟还原逻辑就位，避免淡出首帧跳变
                yield return null;
                yield return null;
                loadedScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                loaded = true;
                yield return FadeOverlay(1f, 0f);
            }
            finally
            {
                if (overlayGroup != null)
                {
                    overlayGroup.alpha = 0f;
                    overlayGroup.blocksRaycasts = false;
                    overlayGroup.gameObject.SetActive(false);
                }
                IsLoading = false;
            }
            if (loaded)
            {
                EventCenter.Publish(new SceneLoadCompletedEvent(loadedScene.buildIndex, loadedScene.name));
                onCompleted?.Invoke();
            }
        }
        private IEnumerator FadeOverlay(float from, float to)
        {
            if (fadeDuration <= 0f) { overlayGroup.alpha = to; yield break; }
            float t = 0f;
            overlayGroup.alpha = from;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                overlayGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / fadeDuration));
                yield return null;
            }
            overlayGroup.alpha = to;
        }
        private void SetProgress(float value)
        {
            Progress = Mathf.Clamp01(value);
            // 通过 anchorMax 缩放纯色条，避免 Image.Type.Filled 无 Sprite 时不显示
            if (progressFillRect != null) progressFillRect.anchorMax = new Vector2(Progress, 1f);
            int pct = Mathf.RoundToInt(Progress * 100f);
            if (pct != _lastDisplayedPercent)
            {
                _lastDisplayedPercent = pct;
                if (progressText != null) progressText.SetText("加载中... {0}%", pct);
            }
            OnProgressChanged?.Invoke(Progress);
            EventCenter.Publish(new SceneLoadProgressEvent(Progress));
        }
        private void EnsureOverlay()
        {
            if (overlayGroup != null) return;
            GameObject canvasGo = new GameObject("LoadingCanvas");
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            overlayGroup = canvasGo.AddComponent<CanvasGroup>();
            overlayGroup.alpha = 0f;
            overlayGroup.blocksRaycasts = false;
            overlayGroup.interactable = false;

            GameObject backdropGo = new GameObject("Backdrop");
            backdropGo.transform.SetParent(canvasGo.transform, false);
            RectTransform backdropRect = backdropGo.AddComponent<RectTransform>();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;
            Image backdropImg = backdropGo.AddComponent<Image>();
            backdropImg.color = Color.black;
            backdropImg.raycastTarget = true;

            GameObject barBgGo = new GameObject("ProgressBarBg");
            barBgGo.transform.SetParent(canvasGo.transform, false);
            RectTransform barBgRect = barBgGo.AddComponent<RectTransform>();
            barBgRect.anchorMin = new Vector2(0.5f, 0f);
            barBgRect.anchorMax = new Vector2(0.5f, 0f);
            barBgRect.pivot = new Vector2(0.5f, 0.5f);
            barBgRect.anchoredPosition = new Vector2(0f, 120f);
            barBgRect.sizeDelta = new Vector2(720f, 14f);
            Image barBgImg = barBgGo.AddComponent<Image>();
            barBgImg.color = new Color(0.18f, 0.18f, 0.22f, 0.9f);
            barBgImg.raycastTarget = false;

            GameObject barFillGo = new GameObject("ProgressBarFill");
            barFillGo.transform.SetParent(barBgGo.transform, false);
            progressFillRect = barFillGo.AddComponent<RectTransform>();
            progressFillRect.anchorMin = Vector2.zero;
            progressFillRect.anchorMax = new Vector2(0f, 1f);
            progressFillRect.offsetMin = Vector2.zero;
            progressFillRect.offsetMax = Vector2.zero;
            Image barFillImg = barFillGo.AddComponent<Image>();
            barFillImg.color = new Color(0.92f, 0.78f, 0.42f, 1f);
            barFillImg.raycastTarget = false;

            GameObject textGo = new GameObject("ProgressText");
            textGo.transform.SetParent(canvasGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0f);
            textRect.anchorMax = new Vector2(0.5f, 0f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = new Vector2(0f, 152f);
            textRect.sizeDelta = new Vector2(600f, 48f);
            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 32f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            progressText = tmp;

            overlayGroup.gameObject.SetActive(false);
        }
    }
}