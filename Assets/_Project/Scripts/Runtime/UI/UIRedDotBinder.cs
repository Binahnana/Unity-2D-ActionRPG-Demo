using Demo.Core;
using TMPro;
using UnityEngine;
namespace Demo
{
    // 通用红点绑定：按 redDotPath 自动控制红点显隐与数字
    public class UIRedDotBinder : MonoBehaviour
    {
        public string redDotPath;
        public GameObject dotVisualRoot;
        public TMP_Text countText;
        private void OnEnable() { if (!string.IsNullOrEmpty(redDotPath)) RedDotSystem.Subscribe(redDotPath, OnRedDotChanged); }
        private void OnDisable() { if (!string.IsNullOrEmpty(redDotPath)) RedDotSystem.Unsubscribe(redDotPath, OnRedDotChanged); }
        private void OnRedDotChanged(int count)
        {
            if (dotVisualRoot != null) dotVisualRoot.SetActive(count > 0);
            if (countText != null && count > 0) countText.text = count > 99 ? "99+" : count.ToString();
        }
    }
}
