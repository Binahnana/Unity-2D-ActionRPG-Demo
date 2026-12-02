using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo
{
    public class UIVictory : MonoBehaviour
    {
        public GameObject panel;          // 通关界面本体
        public float showDelay = 1.2f;    // 等 Boss 死亡动画播一会儿再弹

        public void Show()
        {
            if (panel != null) panel.SetActive(true);
        }

        public void Restart()
        {
            if (panel != null) panel.SetActive(false);

            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                if (!string.IsNullOrEmpty(gm.equippedId))
                    gm.SetItemNum(gm.equippedId, gm.GetItemNum(gm.equippedId) + 1);
                gm.Equipment = false;
                gm.equippedId = null;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitGame()
        {
            Application.Quit();
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #endif
        }
    }
}
