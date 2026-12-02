using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    // 物品提示框：跟随鼠标显示"物品名 + 描述"，由 UIBagItem 调用。
    public class UIItemsShowMessage : MonoBehaviour
    {
        public Text ItemName;
        public Text Message;
        RectTransform recttrans;

        private void Awake()
        {
            // 提示框跟着鼠标走，会把鼠标"挡住"：射线打到提示框 → 物品收到 PointerExit → 隐藏 → 又 PointerEnter → 闪烁。
            // 全关掉射线检测，提示框只负责显示
            foreach (Graphic g in GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
        }

        private void Start()
        {
            recttrans = gameObject.GetComponent<RectTransform>();
        }
        private void Update()
        {
            recttrans.position = Input.mousePosition;
        }

        public void ShowMessage(string itemName, string message)
        {
            ItemName.text = itemName;
            Message.text = message;
            gameObject.SetActive(true);
        }

        public void HideMessage()
        {
            gameObject.SetActive(false);
        }
    }
}
