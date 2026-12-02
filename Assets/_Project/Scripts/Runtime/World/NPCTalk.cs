using TMPro;
using UnityEngine;

namespace Demo
{
    public class NPCTalk : MonoBehaviour
    {
        public TextMeshProUGUI Content;
        public string[] ContentText;
        private int currentIndex = 0;

        // 从第一句开始（按 E 打开对话时用）
        public void StartFromFirst()
        {
            currentIndex = 0;
            StartTalk();
        }

        // 显示下一句（点击对话框继续）
        public void StartTalk()
        {
            if (Content == null) return;

            gameObject.SetActive(true);
            if (ContentText == null || ContentText.Length == 0) return;

            if (currentIndex < ContentText.Length)
            {
                Content.text = ContentText[currentIndex];
                currentIndex++;
            }
        }

        public void Onclick()
        {
            StartTalk();
        }
    }
}
