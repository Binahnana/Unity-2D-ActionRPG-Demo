using UnityEngine;

namespace Demo
{
    public class UISetting : MonoBehaviour
    {
       public GameObject settingUI;

        public void ShowSettingUI()
        {

            settingUI.SetActive(true);
            settingUI.GetComponent<UIMenu>().UIShow();

        }
    }
}
