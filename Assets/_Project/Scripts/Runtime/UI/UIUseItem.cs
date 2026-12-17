using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    // 点击物品后的"使用 / 丢弃"小菜单
    public class UIUseItem : MonoBehaviour
    {
        public Text Button1;
        public Text Button2;
        public RectTransform rect;
        public UIBagItem UIBagItem;
        public void use(string Button1text, string Button2text, string itemname, UIBagItem item)
        {
            Button1.text = Button1text;
            Button2.text = Button2text;
            UIBagItem = item;
            gameObject.SetActive(true);
            if (rect != null) rect.position = Input.mousePosition;
        }
        public void Button1Click() { UIBagItem.Button1Click(); gameObject.SetActive(false); }
        public void Button2Click() { UIBagItem.Button2Click(); gameObject.SetActive(false); }
    }
}
