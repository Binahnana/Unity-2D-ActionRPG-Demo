using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    // 物品提示框：跟随鼠标显示物品名 + 描述
    public class UIItemsShowMessage : MonoBehaviour
    {
        public Text ItemName;
        public Text Message;
        private RectTransform recttrans;
        private void Awake()
        {
            // 关闭射线检测，避免提示框挡住鼠标造成 PointerEnter/Exit 闪烁
            foreach (Graphic g in GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
        }
        private void Start() => recttrans = GetComponent<RectTransform>();
        private void Update() => recttrans.position = Input.mousePosition;
        public void ShowMessage(string itemName, string message)
        {
            ItemName.text = itemName;
            Message.text = message;
            gameObject.SetActive(true);
        }
        public void HideMessage() => gameObject.SetActive(false);
    }
}
