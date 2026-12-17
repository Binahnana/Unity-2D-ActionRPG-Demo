using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Demo.Core;

namespace Demo
{
    public class UIMenu : MonoBehaviour
    {
        public Slider[] BGM;
        public Slider[] SFX;
        public GameObject SaveCanves;

        private void OnEnable()
        {
            UIShow();
        }

        public void SetSliderValues()
        {
            if (SoundManager.instance == null || BGM == null || BGM.Length == 0 || BGM[0] == null || SFX == null || SFX.Length == 0 || SFX[0] == null) return;

            SoundManager.instance.SetVolume(BGM[0].value, SFX[0].value);
        }
        public void UIShow()
        {
            if (SoundManager.instance == null) return;

            if (BGM != null && BGM.Length > 0 && BGM[0] != null)
                BGM[0].value = SoundManager.instance.BGM.volume;
            if (SFX != null && SFX.Length > 0 && SFX[0] != null)
                SFX[0].value = SoundManager.instance.SFX.volume;
        }

        public void Exit()
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ClosePopup("Setting");
            else
                gameObject.SetActive(false);
        }
        public void BacktoStart()
        {
            RedDotSystem.ResetAllCounts();
            SceneManager.LoadScene(0);
        }
        public void SaveButton()
        {
            if (GameManager.Instance == null) return;

            bool saved = GameManager.Instance.SaveGame();
            if (saved && SaveCanves != null)
            {
                CancelInvoke(nameof(Hidecanvas));
                SaveCanves.SetActive(true);
                Invoke(nameof(Hidecanvas), 1f);
            }
        }
        public void LoadButton()
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.LoadGame())
            {
                UIShow();
            }
        }
        public void Hidecanvas()
        {
            SaveCanves.SetActive(false);
        }
    }
}
