using TMPro;
using UnityEngine;
namespace Demo
{
    public class NPCTalk : MonoBehaviour
    {
        public TextMeshProUGUI Content;
        public string[] ContentText;
        private int currentIndex;
        public void StartFromFirst()
        {
            currentIndex = 0;
            StartTalk();
        }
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
        public void Onclick() => StartTalk();
    }
}
