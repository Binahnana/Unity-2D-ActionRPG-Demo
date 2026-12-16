using Demo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo
{
    public class UIVictory : MonoBehaviour
    {
        public GameObject panel;          // 通关界面本体
        public float showDelay = 1.2f;    // 等 Boss 死亡动画播一会儿再弹

        // 订阅 Boss 击败事件：通关界面自己管节奏，Boss 只管广播
        private void OnEnable() => EventCenter.Subscribe<BossDefeatedEvent>(OnBossDefeated);
        private void OnDisable() => EventCenter.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);

        private void OnBossDefeated(BossDefeatedEvent evt) => StartCoroutine(ShowAfterDelay());

        private System.Collections.IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSeconds(showDelay);
            Show();
        }

        public void Show()
        {
            if (UIManager.Instance != null)
                UIManager.Instance.OpenSystemPanel("Victory");
            else if (panel != null)
                panel.SetActive(true);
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
            RedDotSystem.ResetAllCounts();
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
