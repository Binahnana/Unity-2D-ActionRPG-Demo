using System;
using TMPro;
using UnityEngine;
namespace Demo
{
    public class NPCTalk : MonoBehaviour
    {
        public TextMeshProUGUI Content;
        public string[] ContentText;
        public event Action OnTalkFinished;
        private int currentIndex;
        public void StartFromFirst()
        {
            currentIndex = 0;
            StartTalk();
        }
        public void StartTalk()
        {
            if (Content == null) return;
            if (ContentText == null || ContentText.Length == 0) { gameObject.SetActive(true); return; }
            if (currentIndex < ContentText.Length)
            {
                gameObject.SetActive(true);
                Content.text = ContentText[currentIndex];
                currentIndex++;
            }
            else
            {
                gameObject.SetActive(false);
                OnTalkFinished?.Invoke();
            }
        }
        public void Onclick() => StartTalk();
    }
}
