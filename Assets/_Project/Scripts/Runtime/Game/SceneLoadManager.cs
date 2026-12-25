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
        [SerializeField] private float minLoadingDuration = 0.8f;
        [SerializeField] private float runnerFrameRate = 10f;
        [SerializeField] private float dotInterval = 0.35f;
        [SerializeField] private TMP_FontAsset loadingFont;
        [SerializeField] private Sprite[] runnerFrames;
        [SerializeField] private CanvasGroup overlayGroup;
        [SerializeField] private Image runnerImage;
        [SerializeField] private TMP_Text loadingText;
        private static readonly string[] LoadingLabels = { "加载中.", "加载中..", "加载中..." };
        private float _frameTimer;
        private int _frameIndex;
        private float _dotTimer;
        private int _dotIndex;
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
        private void Update()
        {
            if (overlayGroup == null || !overlayGroup.gameObject.activeSelf) return;
            float dt = Time.unscaledDeltaTime;
            if (runnerImage != null && runnerFrames != null && runnerFrames.Length > 0 && runnerFrameRate > 0f)
            {
                float frameStep = 1f / runnerFrameRate;
                _frameTimer += dt;
                if (_frameTimer >= frameStep)
                {
                    int steps = Mathf.FloorToInt(_frameTimer / frameStep);
                    _frameTimer -= steps * frameStep;
                    _frameIndex = (_frameIndex + steps) % runnerFrames.Length;
                    runnerImage.sprite = runnerFrames[_frameIndex];
                }
            }
            if (loadingText != null && dotInterval > 0f)
            {
                _dotTimer += dt;
                if (_dotTimer >= dotInterval)
                {
                    int steps = Mathf.FloorToInt(_dotTimer / dotInterval);
                    _dotTimer -= steps * dotInterval;
                    _dotIndex = (_dotIndex + steps) % LoadingLabels.Length;
                    loadingText.SetText(LoadingLabels[_dotIndex]);
                }
            }
        }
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
                Time.timeScale = 1f;
                EnsureOverlay();
                ResetLoadingAnimation();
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
        private void ResetLoadingAnimation()
        {
            _frameTimer = 0f;
            _frameIndex = 0;
            _dotTimer = 0f;
            _dotIndex = 0;
            if (runnerImage != null && runnerFrames != null && runnerFrames.Length > 0) runnerImage.sprite = runnerFrames[0];
            if (loadingText != null) loadingText.SetText(LoadingLabels[0]);
        }
        private void SetProgress(float value)
        {
            Progress = Mathf.Clamp01(value);
            OnProgressChanged?.Invoke(Progress);
            EventCenter.Publish(new SceneLoadProgressEvent(Progress));
        }
        private void EnsureOverlay()
        {
            TMP_FontAsset resolvedFont = loadingFont != null ? loadingFont : Resources.Load<TMP_FontAsset>("Fonts & Materials/SimHei SDF");
            if (overlayGroup != null)
            {
                if (loadingText != null && loadingText.font == null && resolvedFont != null) loadingText.font = resolvedFont;
                if (runnerImage != null && runnerImage.sprite == null && runnerFrames != null && runnerFrames.Length > 0) runnerImage.sprite = runnerFrames[0];
                return;
            }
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
            backdropImg.color = new Color(0.039f, 0.043f, 0.059f, 1f);
            backdropImg.raycastTarget = true;

            GameObject clusterGo = new GameObject("BottomLeftCluster");
            clusterGo.transform.SetParent(canvasGo.transform, false);
            RectTransform clusterRect = clusterGo.AddComponent<RectTransform>();
            clusterRect.anchorMin = Vector2.zero;
            clusterRect.anchorMax = Vector2.zero;
            clusterRect.pivot = Vector2.zero;
            clusterRect.anchoredPosition = new Vector2(36f, 40f);
            clusterRect.sizeDelta = new Vector2(520f, 180f);

            GameObject runnerGo = new GameObject("RunnerImage");
            runnerGo.transform.SetParent(clusterGo.transform, false);
            RectTransform runnerRect = runnerGo.AddComponent<RectTransform>();
            runnerRect.anchorMin = Vector2.zero;
            runnerRect.anchorMax = Vector2.zero;
            runnerRect.pivot = new Vector2(0.5f, 0.5f);
            runnerRect.anchoredPosition = new Vector2(126f, 90f);
            runnerRect.sizeDelta = new Vector2(252f, 180f);
            // 原图朝左，水平翻转使主角朝右奔跑
            runnerRect.localScale = new Vector3(-1f, 1f, 1f);
            runnerImage = runnerGo.AddComponent<Image>();
            runnerImage.preserveAspect = true;
            runnerImage.raycastTarget = false;
            if (runnerFrames != null && runnerFrames.Length > 0) runnerImage.sprite = runnerFrames[0];

            GameObject textGo = new GameObject("LoadingText");
            textGo.transform.SetParent(clusterGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.zero;
            textRect.pivot = Vector2.zero;
            textRect.anchoredPosition = new Vector2(182f, 40f);
            textRect.sizeDelta = new Vector2(300f, 56f);
            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            if (resolvedFont != null) tmp.font = resolvedFont;
            tmp.fontSize = 36f;
            tmp.color = new Color(0.937f, 0.894f, 0.808f, 1f);
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
            tmp.text = "加载中...";
            loadingText = tmp;

            GameObject groundGo = new GameObject("GroundAccent");
            groundGo.transform.SetParent(clusterGo.transform, false);
            RectTransform groundRect = groundGo.AddComponent<RectTransform>();
            groundRect.anchorMin = Vector2.zero;
            groundRect.anchorMax = Vector2.zero;
            groundRect.pivot = Vector2.zero;
            groundRect.anchoredPosition = new Vector2(62f, 6f);
            groundRect.sizeDelta = new Vector2(280f, 2f);
            Image groundImg = groundGo.AddComponent<Image>();
            groundImg.color = new Color(0.78f, 0.714f, 0.608f, 0.35f);
            groundImg.raycastTarget = false;

            overlayGroup.gameObject.SetActive(false);
        }
    }
}