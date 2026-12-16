using System;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// UI 分层定义（从底到顶）：
    /// HUD    = 常驻主界面（玩家血条、Boss 血条、右上角快捷按钮）；
    /// Popup  = 可交互栈式弹窗（背包、任务、设置，按打开先后压栈，支持置顶与 Esc 逐层关闭）；
    /// System = 最高优先级系统结算层（死亡面板、通关面板，弹出时自动收起底下所有 Popup）。
    /// </summary>
    public enum UILayer
    {
        HUD = 0,
        Popup = 1,
        System = 2
    }

    /// <summary>
    /// 挂在每个受 UIManager 管控的面板根节点上（如 Setting、Backpack、Mission、DeathPanel、VictoryPanel）。
    /// </summary>
    public class UIPanel : MonoBehaviour
    {
        [Tooltip("面板唯一标识（如 Setting / Backpack / Mission / Death / Victory）")]
        public string panelId;

        [Tooltip("面板所属层级")]
        public UILayer layer = UILayer.Popup;

        [Tooltip("是否允许按 Esc 键关闭本弹窗（仅 Popup 层有效）")]
        public bool closeOnEscape = true;

        public event Action OnOpened;
        public event Action OnClosed;

        public bool IsOpen => gameObject.activeSelf;

        internal void InternalOpen()
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            OnOpened?.Invoke();
        }

        internal void InternalClose()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
            OnClosed?.Invoke();
        }
    }
}
