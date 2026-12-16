using UnityEngine;

namespace Demo
{
    public class UIClose : MonoBehaviour
    {public GameObject Menu1;
    public void CloseMenu()
        {
            if (Menu1 == null) return;

            var panel = Menu1.GetComponent<UIPanel>();
            if (UIManager.Instance != null && panel != null)
                UIManager.Instance.ClosePopup(panel);
            else
                Menu1.SetActive(false);
        }
    }
}
