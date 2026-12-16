using System.Collections.Generic;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 分层栈式 UI 管理器（挂在主 Canvas 上）。
    /// 解决痛点：
    /// 1. 统一管理 Popup 弹窗栈（后进先出 LIFO），新打开的弹窗自动排到最前面，不再被兄弟面板遮挡；
    /// 2. 支持按 Esc 键逐层关闭栈顶弹窗，无弹窗时按 Esc 自动呼出设置菜单；
    /// 3. System 结算层（死亡 / 通关）弹出时自动清空底下所有 Popup，且层级永远压在最上方。
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("空栈时按 Esc 默认弹出的面板（通常拖 Setting 面板）")]
        [SerializeField] private UIPanel defaultEscapePopup;

        [Header("场景内受管面板列表（留空时 Awake 会自动扫描子节点的 UIPanel）")]
        [SerializeField] private List<UIPanel> registeredPanels = new List<UIPanel>();

        // 用 List 模拟弹窗栈（尾部 = 栈顶）：既具备 Stack 的后进先出，也支持玩家手动点 X 关闭中间某层弹窗
        private readonly List<UIPanel> _popupStack = new List<UIPanel>(8);
        private readonly Dictionary<string, UIPanel> _panelMap = new Dictionary<string, UIPanel>();
        private readonly List<UIPanel> _systemPanels = new List<UIPanel>(4);

        public int OpenPopupCount => _popupStack.Count;

        public bool HasActiveSystemPanel
        {
            get
            {
                for (int i = 0; i < _systemPanels.Count; i++)
                {
                    if (_systemPanels[i] != null && _systemPanels[i].IsOpen) return true;
                }
                return false;
            }
        }

        private void Awake()
        {
            Instance = this;
            RebuildRegistry();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleEscapeKey();
            }
        }

        /// <summary>
        /// 响应键盘 Esc 键的栈式导航逻辑（留给你亲手完成！）。
        /// </summary>
        private void HandleEscapeKey()
        {
            // TODO【第6课练习1 - Esc 栈式弹窗导航】：
            // 1. 如果当前有死亡/通关等系统结算界面开着（HasActiveSystemPanel 为 true），直接 return 不响应 Esc；
            // 2. 如果当前弹窗栈里有打开的弹窗（_popupStack.Count > 0），调用 CloseTopPopup() 关掉最后打开的那个栈顶弹窗并 return；
            // 3. 如果当前一个弹窗都没开，且 defaultEscapePopup != null，调用 OpenPopup(defaultEscapePopup) 呼出设置菜单！、
            if (HasActiveSystemPanel) return;
            if(_popupStack.Count > 0)
            {
                CloseTopPopup();
                return;
            }
            if(_popupStack.Count == 0 && defaultEscapePopup != null)
            {
                OpenPopup(defaultEscapePopup);
            }
            
        }

        public UIPanel GetPanel(string panelId)
        {
            if (string.IsNullOrEmpty(panelId)) return null;
            return _panelMap.TryGetValue(panelId, out UIPanel panel) ? panel : null;
        }

        /// <summary>
        /// 打开（或置顶）一个 Popup 弹窗。
        /// </summary>
        public void OpenPopup(string panelId) => OpenPopup(GetPanel(panelId));

        public void OpenPopup(UIPanel panel)
        {
            if (panel == null) return;
            if (panel.layer == UILayer.System)
            {
                OpenSystemPanel(panel);
                return;
            }

            // 若已在栈中，先抽出来重新压到栈顶（实现点击已打开面板对应的按钮时自动置顶）
            _popupStack.Remove(panel);
            _popupStack.Add(panel);

            panel.InternalOpen();
            RefreshSiblingOrder();
        }

        /// <summary>
        /// 切换弹窗开关：如果它已经是当前栈顶就关掉，否则打开并置顶。
        /// </summary>
        public void TogglePopup(string panelId)
        {
            UIPanel panel = GetPanel(panelId);
            if (panel == null) return;

            if (_popupStack.Count > 0 && _popupStack[_popupStack.Count - 1] == panel && panel.IsOpen)
                ClosePopup(panel);
            else
                OpenPopup(panel);
        }

        /// <summary>
        /// 关闭指定弹窗并从栈中移除。
        /// </summary>
        public void ClosePopup(string panelId) => ClosePopup(GetPanel(panelId));

        public void ClosePopup(UIPanel panel)
        {
            if (panel == null) return;
            _popupStack.Remove(panel);
            panel.InternalClose();
        }

        /// <summary>
        /// 关闭栈顶（最后打开的）那个可被 Esc 关闭的弹窗。
        /// </summary>
        public bool CloseTopPopup()
        {
            // 顺手清理栈里可能已经被外部隐藏的残留项
            for (int i = _popupStack.Count - 1; i >= 0; i--)
            {
                UIPanel top = _popupStack[i];
                if (top == null || !top.IsOpen)
                {
                    _popupStack.RemoveAt(i);
                    continue;
                }

                if (!top.closeOnEscape) return false;

                _popupStack.RemoveAt(i);
                top.InternalClose();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 一键关闭所有已打开的 Popup 弹窗。
        /// </summary>
        public void CloseAllPopups()
        {
            for (int i = _popupStack.Count - 1; i >= 0; i--)
            {
                if (_popupStack[i] != null) _popupStack[i].InternalClose();
            }
            _popupStack.Clear();
        }

        /// <summary>
        /// 打开最高优先级的 System 结算面板（如死亡 / 通关），自动收起所有普通弹窗。
        /// </summary>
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
            {
                registeredPanels = new List<UIPanel>(GetComponentsInChildren<UIPanel>(true));
            }

            for (int i = 0; i < registeredPanels.Count; i++)
            {
                UIPanel p = registeredPanels[i];
                if (p == null) continue;

                if (!string.IsNullOrEmpty(p.panelId))
                {
                    _panelMap[p.panelId] = p;
                }

                if (p.layer == UILayer.System)
                {
                    _systemPanels.Add(p);
                }

                if (defaultEscapePopup == null && p.panelId == "Setting")
                {
                    defaultEscapePopup = p;
                }
            }
        }

        /// <summary>
        /// 保证渲染遮挡顺序永远是：HUD 在最底 -> Popup 按入栈先后递增 -> System 结算层永远压在最顶上。
        /// </summary>
        private void RefreshSiblingOrder()
        {
            for (int i = 0; i < _popupStack.Count; i++)
            {
                if (_popupStack[i] != null)
                {
                    _popupStack[i].transform.SetAsLastSibling();
                }
            }

            for (int i = 0; i < _systemPanels.Count; i++)
            {
                if (_systemPanels[i] != null)
                {
                    _systemPanels[i].transform.SetAsLastSibling();
                }
            }
        }
    }
}
