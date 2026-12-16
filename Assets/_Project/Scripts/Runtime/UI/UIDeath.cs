using Demo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo
{
    public class UIDeath : MonoBehaviour
    {
        public GameObject panel;          // 死亡界面本体
        public float showDelay = 1.2f;    // 等死亡动画播完再弹

        // 订阅玩家死亡事件：由 UI 自己决定什么时候弹，PlayerController 不再反向 Find 界面
        private void OnEnable() => EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);
        private void OnDisable() => EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);

        private void OnPlayerDead(PlayerDeadEvent evt) => StartCoroutine(ShowAfterDelay());

        private System.Collections.IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSeconds(showDelay);
            Show();
        }

        public void Show()
        {
            if (UIManager.Instance != null)
                UIManager.Instance.OpenSystemPanel("Death");
            else if (panel != null)
                panel.SetActive(true);
        }

        public void Restart()
        {
            if (panel != null) panel.SetActive(false);

            // 身上的武器还回背包，不然重开后面板显示"已装备"但背包里没东西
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
