using System.Collections.Generic;
using UnityEngine;
namespace Demo
{
    // 分层栈式 UI：Popup 后进先出 + Esc 逐层关闭 + System 结算层永远置顶
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField] private UIPanel defaultEscapePopup;
        [SerializeField] private List<UIPanel> registeredPanels = new List<UIPanel>();
        private readonly List<UIPanel> _popupStack = new List<UIPanel>(8);
        private readonly Dictionary<string, UIPanel> _panelMap = new Dictionary<string, UIPanel>();
        private readonly List<UIPanel> _systemPanels = new List<UIPanel>(4);
        public int OpenPopupCount => _popupStack.Count;
        public bool HasActiveSystemPanel
        {
            get
            {
                foreach (UIPanel p in _systemPanels) if (p != null && p.IsOpen) return true;
                return false;
            }
        }
        private void Awake() { Instance = this; RebuildRegistry(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }
        private void Update() { if (Input.GetKeyDown(KeyCode.Escape)) HandleEscapeKey(); }
        private void HandleEscapeKey()
        {
            if (HasActiveSystemPanel) return;
            if (_popupStack.Count > 0) CloseTopPopup();
            else if (defaultEscapePopup != null) OpenPopup(defaultEscapePopup);
        }
        public UIPanel GetPanel(string panelId) =>
            !string.IsNullOrEmpty(panelId) && _panelMap.TryGetValue(panelId, out UIPanel panel) ? panel : null;
        public void OpenPopup(string panelId) => OpenPopup(GetPanel(panelId));
        public void OpenPopup(UIPanel panel)
        {
            if (panel == null) return;
            if (panel.layer == UILayer.System) { OpenSystemPanel(panel); return; }
            _popupStack.Remove(panel);
            _popupStack.Add(panel);
            panel.InternalOpen();
            RefreshSiblingOrder();
        }
        public void TogglePopup(string panelId)
        {
            UIPanel panel = GetPanel(panelId);
            if (panel == null) return;
            if (_popupStack.Count > 0 && _popupStack[_popupStack.Count - 1] == panel && panel.IsOpen) ClosePopup(panel);
            else OpenPopup(panel);
        }
        public void ClosePopup(string panelId) => ClosePopup(GetPanel(panelId));
        public void ClosePopup(UIPanel panel)
        {
            if (panel == null) return;
            _popupStack.Remove(panel);
            panel.InternalClose();
        }
        public bool CloseTopPopup()
        {
            for (int i = _popupStack.Count - 1; i >= 0; i--)
            {
                UIPanel top = _popupStack[i];
                if (top == null || !top.IsOpen) { _popupStack.RemoveAt(i); continue; }
                if (!top.closeOnEscape) return false;
                _popupStack.RemoveAt(i);
                top.InternalClose();
                return true;
            }
            return false;
        }
        public void CloseAllPopups()
        {
            for (int i = _popupStack.Count - 1; i >= 0; i--)
                _popupStack[i]?.InternalClose();
            _popupStack.Clear();
        }
        public void OpenSystemPanel(string panelId) => OpenSystemPanel(GetPanel(panelId));
        public void OpenSystemPanel(UIPanel systemPanel)
        {
            if (systemPanel == null) return;
            CloseAllPopups();
            systemPanel.InternalOpen();
            RefreshSiblingOrder();
        }
        private void RebuildRegistry()
        {
            _panelMap.Clear();
            _systemPanels.Clear();
            if (registeredPanels == null || registeredPanels.Count == 0)
                registeredPanels = new List<UIPanel>(GetComponentsInChildren<UIPanel>(true));
            foreach (UIPanel p in registeredPanels)
            {
                if (p == null) continue;
                if (!string.IsNullOrEmpty(p.panelId)) _panelMap[p.panelId] = p;
                if (p.layer == UILayer.System) _systemPanels.Add(p);
                if (defaultEscapePopup == null && p.panelId == "Setting") defaultEscapePopup = p;
            }
        }
        private void RefreshSiblingOrder()
        {
            foreach (UIPanel p in _popupStack) if (p != null) p.transform.SetAsLastSibling();
            foreach (UIPanel p in _systemPanels) if (p != null) p.transform.SetAsLastSibling();
        }
    }
}
