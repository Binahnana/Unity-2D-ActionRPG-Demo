using Demo.Core;
using TMPro;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 通用红点 UI 绑定组件：挂在任意按钮或红点图标上，填入 redDotPath（如 "Main/Backpack"），
    /// 即可自动根据 RedDotSystem 的计数控制红点显隐与数字文本，业务代码无需持有 UI 引用。
    /// </summary>
    public class UIRedDotBinder : MonoBehaviour
    {
        [Tooltip("监听的红点路径，例如 Main/Backpack 或 Main/Mission")]
        public string redDotPath;

        [Tooltip("红点视觉根物体（计数 > 0 时显示，== 0 时隐藏）")]
        public GameObject dotVisualRoot;

        [Tooltip("可选：显示具体数字的 TMP 文本（留空则只显示纯小红点）")]
        public TMP_Text countText;

        private void OnEnable()
        {
            if (!string.IsNullOrEmpty(redDotPath))
            {
                RedDotSystem.Subscribe(redDotPath, OnRedDotChanged);
            }
        }

        private void OnDisable()
        {
            if (!string.IsNullOrEmpty(redDotPath))
            {
                RedDotSystem.Unsubscribe(redDotPath, OnRedDotChanged);
            }
        }

        private void OnRedDotChanged(int count)
        {
            if (dotVisualRoot != null)
            {
                dotVisualRoot.SetActive(count > 0);
            }

            if (countText != null && count > 0)
            {
                countText.text = count > 99 ? "99+" : count.ToString();
            }
        }
    }
}
