using Demo.Core;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public class UIMenu : MonoBehaviour
    {
        public Slider[] BGM;
        public Slider[] SFX;
        public GameObject SaveCanves;
        [SerializeField] private UIDisplaySettingsView displaySettingsView;
        private void OnEnable() => UIShow();
        public void SetSliderValues()
        {
            if (SoundManager.instance != null && BGM != null && BGM.Length > 0 && BGM[0] != null && SFX != null && SFX.Length > 0 && SFX[0] != null)
                SoundManager.instance.SetVolume(BGM[0].value, SFX[0].value);
        }
        public void UIShow()
        {
            displaySettingsView?.RefreshVisuals();
            SoundManager s = SoundManager.instance;
            if (s == null) return;
            Sync(BGM, s.BGMVolume);
            Sync(SFX, s.SFXVolume);
        }
        private static void Sync(Slider[] sliders, float value) { if (sliders != null && sliders.Length > 0 && sliders[0] != null) sliders[0].value = value; }
        public void Exit() { if (UIManager.Instance != null) UIManager.Instance.ClosePopup("Setting"); else gameObject.SetActive(false); }
        public void BacktoStart() { if (SceneLoadManager.IsBusy) return; RedDotSystem.ResetAllCounts(); SceneLoadManager.Instance?.LoadMainMenu(); }
        public void SaveButton()
        {
            if (GameManager.Instance == null || !GameManager.Instance.SaveGame() || SaveCanves == null) return;
            CancelInvoke(nameof(Hidecanvas)); SaveCanves.SetActive(true); Invoke(nameof(Hidecanvas), 1f);
        }
        public void LoadButton() { if (GameManager.Instance != null && GameManager.Instance.LoadGame()) UIShow(); }
        public void Hidecanvas() { if (SaveCanves != null) SaveCanves.SetActive(false); }
    }
}
