using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo
{
    public class Menu : MonoBehaviour
    {
        public GameObject panel;
        public void StartClick()
        {
            panel.SetActive(true);
            SceneManager.LoadScene(1);

        }
        public void LoadGame()
        {
            if (GameManager.Instance == null)
            {

                return;
            }
            panel.SetActive(true);
            SceneManager.LoadScene(1);
            GameManager.Instance.LoadGame();
        }

        public void ExitGame()
        { Application.Quit(); }

    }
}
