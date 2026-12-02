using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    // 点击物品后弹出的"使用 / 丢弃"小菜单，由 UIBagItem.ItemClick() 调起。
    public class UIUseItem : MonoBehaviour
    {
        public Text Button1;
        public Text Button2;
        public RectTransform rect;
        private string Name;
        public UIBagItem UIBagItem;

        public void use(string Button1text, string Button2text, string itemname,UIBagItem item)
        {
            Button1.text = Button1text;
            Button2.text = Button2text;
            Name = itemname;
            UIBagItem = item;

            gameObject.SetActive(true);              // 先打开再定位，关着的物体算位置不准
            if (rect != null) rect.position = Input.mousePosition;
        }

        public void Button1Click()                  
        {
            UIBagItem.Button1Click();
            gameObject.SetActive(false);
        }

        public void Button2Click()            
        {
            UIBagItem.Button2Click();
            gameObject.SetActive(false);
        }
    }
}
