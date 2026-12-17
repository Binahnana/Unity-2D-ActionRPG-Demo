using System;
using UnityEngine;
namespace Demo
{
    public enum UILayer { HUD = 0, Popup = 1, System = 2 }
    // 挂在受 UIManager 管控的面板根节点上
    public class UIPanel : MonoBehaviour
    {
        public string panelId;
        public UILayer layer = UILayer.Popup;
        public bool closeOnEscape = true;
        public event Action OnOpened;
        public event Action OnClosed;
        public bool IsOpen => gameObject.activeSelf;
        internal void InternalOpen() { if (!gameObject.activeSelf) gameObject.SetActive(true); OnOpened?.Invoke(); }
        internal void InternalClose() { if (gameObject.activeSelf) gameObject.SetActive(false); OnClosed?.Invoke(); }
    }
}
