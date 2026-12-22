using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public class Menu : MonoBehaviour
    {
        public GameObject panel;
        [SerializeField] private Button loadButton;
        private void Start() => RefreshLoadButtonState();
        public void RefreshLoadButtonState()
        {
            if (loadButton != null && GameManager.Instance != null)
                loadButton.interactable = GameManager.Instance.HasSaveFile;
        }
        public void StartClick()
        {
            if (SceneLoadManager.IsBusy) return;
            if (GameManager.Instance != null) GameManager.Instance.ResetForNewGame();
            SceneLoadManager.Instance?.LoadGameplayScene();
        }
        public void LoadGame()
        {
            if (SceneLoadManager.IsBusy) return;
            if (GameManager.Instance == null || !GameManager.Instance.HasSaveFile)
            {
                Debug.LogWarning("[Menu] 当前没有可用存档，无法继续游戏。");
                return;
            }
            if (!GameManager.Instance.LoadGame()) return;
            SceneLoadManager.Instance?.LoadGameplayScene();
        }
        public void ExitGame() => Application.Quit();
    }
}
