using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Demo
{
    public class Menu : MonoBehaviour
    {
        public GameObject panel;
        [SerializeField] private Button loadButton;

        private void Start()
        {
            RefreshLoadButtonState();
        }

        public void RefreshLoadButtonState()
        {
            if (loadButton != null && GameManager.Instance != null)
                loadButton.interactable = GameManager.Instance.HasSaveFile;
        }

        public void StartClick()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ResetForNewGame();

            if (panel != null) panel.SetActive(true);
            SceneManager.LoadScene(1);
        }
        public void LoadGame()
        {
            if (GameManager.Instance == null || !GameManager.Instance.HasSaveFile)
            {
                Debug.LogWarning("[Menu] 当前没有可用存档，无法继续游戏。");
                return;
            }

            if (!GameManager.Instance.LoadGame()) return;

            if (panel != null) panel.SetActive(true);
            SceneManager.LoadScene(1);
        }

        public void ExitGame()
        { Application.Quit(); }

    }
}
