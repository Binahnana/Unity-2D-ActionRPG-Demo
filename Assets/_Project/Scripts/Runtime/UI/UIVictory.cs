using System.Collections;
using Demo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Demo
{
    public class UIVictory : MonoBehaviour
    {
        public GameObject panel;
        public float showDelay = 1.2f;
        private void OnEnable() => EventCenter.Subscribe<BossDefeatedEvent>(OnBossDefeated);
        private void OnDisable() => EventCenter.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
        private void OnBossDefeated(BossDefeatedEvent evt) => StartCoroutine(ShowAfterDelay());
        private IEnumerator ShowAfterDelay() { yield return new WaitForSeconds(showDelay); Show(); }
        public void Show()
        {
            if (UIManager.Instance != null) UIManager.Instance.OpenSystemPanel("Victory");
            else if (panel != null) panel.SetActive(true);
        }
        public void Restart()
        {
            if (panel != null) panel.SetActive(false);
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                if (!string.IsNullOrEmpty(gm.equippedId)) gm.SetItemNum(gm.equippedId, gm.GetItemNum(gm.equippedId) + 1);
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
