using UnityEngine;

namespace Demo
{
    public class UIClose : MonoBehaviour
    {public GameObject Menu1;
    public void CloseMenu()
        {
            Menu1.SetActive(false);
        }
    }
}
