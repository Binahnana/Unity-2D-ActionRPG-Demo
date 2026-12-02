using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Demo
{
    public class UIMenu : MonoBehaviour
    {
        public Slider[] BGM;
        public Slider[] SFX;
        public GameObject SaveCanves;
        public void SetSliderValues()
        { 
        SoundManager.instance.SetVolume(BGM[0].value, SFX[0].value);

        }
        public void UIShow()
        {
            BGM[0].value = SoundManager.instance.BGM.volume;
            SFX[0].value = SoundManager.instance.SFX.volume;
        }

        public void Exit()
        {
            gameObject.SetActive(false);
        }
        public void BacktoStart()
        {
            SceneManager.LoadScene(0);
        }
        public void SaveButton()
        {
            GameManager.Instance.SaveGame();
            SaveCanves.SetActive(true);
            Invoke("Hidecanvas",1f);
        }
        public void LoadButton()
        {
            GameManager.Instance.LoadGame();
        }
        public void Hidecanvas()
        {
            SaveCanves.SetActive(false);
        }
    }
}
