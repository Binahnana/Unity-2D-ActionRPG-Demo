using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    // 画面设置视图（显示模式切换 + 可滑动去重分辨率列表）
    public class UIDisplaySettingsView : MonoBehaviour
    {
        private sealed class ResolutionItemRef
        {
            public GameObject Root;
            public Button Button;
            public Image Background;
            public TMP_Text Label;
            public int Width;
            public int Height;
        }

        [Header("状态与模式按钮")]
        [SerializeField] private TMP_Text currentStatusText;
        [SerializeField] private Button borderlessButton;
        [SerializeField] private Button fullscreenButton;
        [SerializeField] private Button windowedButton;

        [Header("分辨率滑动列表")]
        [SerializeField] private ScrollRect resolutionScrollRect;
        [SerializeField] private RectTransform resolutionContent;
        [SerializeField] private GameObject resolutionItemTemplate;

        [Header("配色与按钮贴图")]
        [SerializeField] private Sprite normalButtonSprite;
        [SerializeField] private Sprite selectedButtonSprite;
        [SerializeField] private Color normalBgColor = new Color(0.72f, 0.66f, 0.60f, 0.94f);
        [SerializeField] private Color selectedBgColor = new Color(1.00f, 0.87f, 0.62f, 1.00f);
        [SerializeField] private Color normalTextColor = new Color(0.84f, 0.78f, 0.68f, 1.00f);
        [SerializeField] private Color selectedTextColor = new Color(1.00f, 0.89f, 0.54f, 1.00f);

        private readonly List<ResolutionItemRef> _items = new();
        private bool _poolInitialized;
        private bool _pendingScroll;

        private void Awake()
        {
            BindModeButton(borderlessButton, FullScreenMode.FullScreenWindow);
            BindModeButton(fullscreenButton, FullScreenMode.ExclusiveFullScreen);
            BindModeButton(windowedButton, FullScreenMode.Windowed);

            if (resolutionItemTemplate != null)
                resolutionItemTemplate.SetActive(false);
        }

        private void OnEnable()
        {
            DisplaySettingsManager.EnsureInitialized();
            DisplaySettingsManager.OnSettingsChanged += HandleSettingsChanged;
            BuildOrReuseResolutionItems();
            RefreshVisuals();
            // 延迟到同帧 LateUpdate：等待子级 ScrollRect / LayoutGroup 完成 OnEnable 后再精确滚动
            _pendingScroll = true;
        }

        private void OnDisable()
        {
            _pendingScroll = false;
            DisplaySettingsManager.OnSettingsChanged -= HandleSettingsChanged;
        }

        private void LateUpdate()
        {
            if (!_pendingScroll) return;
            _pendingScroll = false;
            ScrollToCurrentResolution();
        }

        private void HandleSettingsChanged(int width, int height, FullScreenMode mode) => RefreshVisuals();

        private void BindModeButton(Button button, FullScreenMode mode)
        {
            if (button == null) return;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => DisplaySettingsManager.SetFullScreenMode(mode));
        }

        private void BuildOrReuseResolutionItems()
        {
            if (resolutionContent == null || resolutionItemTemplate == null) return;

            // 首次初始化时清理 Content 内残留的静态子节点，防止重复项
            if (!_poolInitialized)
            {
                _poolInitialized = true;
                for (int i = resolutionContent.childCount - 1; i >= 0; i--)
                {
                    Transform child = resolutionContent.GetChild(i);
                    if (child.gameObject == resolutionItemTemplate) continue;
                    Destroy(child.gameObject);
                }
            }

            IReadOnlyList<DisplaySettingsManager.ResolutionOption> options = DisplaySettingsManager.AvailableResolutions;
            while (_items.Count < options.Count)
            {
                GameObject go = Instantiate(resolutionItemTemplate, resolutionContent);
                go.name = $"ResolutionItem_{_items.Count}";
                var item = new ResolutionItemRef
                {
                    Root = go,
                    Button = go.GetComponent<Button>(),
                    Background = go.GetComponent<Image>(),
                    Label = go.GetComponentInChildren<TMP_Text>(true)
                };
                _items.Add(item);
            }

            for (int i = 0; i < _items.Count; i++)
            {
                ResolutionItemRef item = _items[i];
                bool active = i < options.Count;
                item.Root.SetActive(active);
                if (!active) continue;

                int w = options[i].Width;
                int h = options[i].Height;
                item.Width = w;
                item.Height = h;
                if (item.Button != null)
                {
                    item.Button.onClick.RemoveAllListeners();
                    item.Button.onClick.AddListener(() => DisplaySettingsManager.SetResolution(w, h));
                }
            }
        }

        public void RefreshVisuals()
        {
            DisplaySettingsManager.EnsureInitialized();
            int curW = DisplaySettingsManager.CurrentWidth;
            int curH = DisplaySettingsManager.CurrentHeight;
            FullScreenMode curMode = DisplaySettingsManager.CurrentMode;

            if (currentStatusText != null)
                currentStatusText.text = $"当前：{curW} × {curH}（{DisplaySettingsManager.GetModeDisplayName(curMode)}）";

            ApplyButtonColors(borderlessButton, curMode == FullScreenMode.FullScreenWindow);
            ApplyButtonColors(fullscreenButton, curMode == FullScreenMode.ExclusiveFullScreen);
            ApplyButtonColors(windowedButton, curMode == FullScreenMode.Windowed);

            for (int i = 0; i < _items.Count; i++)
            {
                ResolutionItemRef item = _items[i];
                if (!item.Root.activeSelf) continue;
                bool isSelected = item.Width == curW && item.Height == curH;
                if (item.Label != null)
                    item.Label.text = isSelected ? $"{item.Width} × {item.Height}  [当前]" : $"{item.Width} × {item.Height}";
                ApplyVisualState(item.Background, item.Label, isSelected);
            }
        }

        private void ApplyButtonColors(Button button, bool isSelected)
        {
            if (button == null) return;
            Image bg = button.targetGraphic as Image ?? button.GetComponent<Image>();
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            ApplyVisualState(bg, label, isSelected);
        }

        private void ApplyVisualState(Image bg, TMP_Text label, bool isSelected)
        {
            if (bg != null)
            {
                Sprite targetSprite = isSelected ? selectedButtonSprite : normalButtonSprite;
                if (targetSprite != null) bg.sprite = targetSprite;
                bg.color = isSelected ? selectedBgColor : normalBgColor;
            }
            if (label != null)
                label.color = isSelected ? selectedTextColor : normalTextColor;
        }

        private void ScrollToCurrentResolution()
        {
            if (resolutionScrollRect == null || resolutionContent == null) return;
            int index = DisplaySettingsManager.GetCurrentResolutionIndex();
            int total = DisplaySettingsManager.AvailableResolutions.Count;
            if (index < 0 || total <= 1)
            {
                resolutionScrollRect.verticalNormalizedPosition = 1f;
                return;
            }

            // 首次打开时强制立即重建布局并清零惯性速度，确保定位准确
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(resolutionContent);
            Canvas.ForceUpdateCanvases();
            resolutionScrollRect.velocity = Vector2.zero;

            RectTransform viewport = resolutionScrollRect.viewport != null
                ? resolutionScrollRect.viewport
                : resolutionScrollRect.GetComponent<RectTransform>();
            float contentHeight = resolutionContent.rect.height;
            float viewportHeight = viewport != null ? viewport.rect.height : 0f;
            float scrollable = contentHeight - viewportHeight;
            if (scrollable <= 1f || index >= _items.Count)
            {
                resolutionScrollRect.verticalNormalizedPosition = 1f;
                return;
            }

            RectTransform itemRect = _items[index].Root.transform as RectTransform;
            if (itemRect == null)
            {
                resolutionScrollRect.verticalNormalizedPosition = Mathf.Clamp01(1f - (float)index / (total - 1));
                return;
            }

            // 兼容任意 pivot 的顶部距离换算，将当前分辨率项居中对齐到视口
            float itemCenterFromTop = -itemRect.localPosition.y + (itemRect.pivot.y - 0.5f) * itemRect.rect.height;
            float targetOffset = Mathf.Clamp(itemCenterFromTop - viewportHeight * 0.5f, 0f, scrollable);
            resolutionScrollRect.verticalNormalizedPosition = 1f - targetOffset / scrollable;
        }
    }
}
