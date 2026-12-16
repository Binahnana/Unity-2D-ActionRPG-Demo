using UnityEngine;

namespace Demo
{
    public class UISetting : MonoBehaviour
    {
       public GameObject settingUI;

        public void ShowSettingUI()
        {
            if (settingUI == null) return;

            if (UIManager.Instance != null)
                UIManager.Instance.OpenPopup("Setting");
            else
                settingUI.SetActive(true);

            UIMenu menu = settingUI.GetComponent<UIMenu>();
            if (menu != null) menu.UIShow();
        }
    }
}
