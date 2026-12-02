using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Demo
{
    public class UIBagItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public UIItemsShowMessage itemMessage;
        public UIUseItem UIUseItem;
        public UIBackpack backpack;        // 生成它的背包，改完数量要刷新
        public string itemName;
        public string itemDescription;
        public string itemId = "handle";   // 存档/计数用的唯一 id：handle / handlepro / handlemax / sword
        public float healValue = 30f;      // 这个药剂回多少血
        public bool isEquipment = false;   // true = 武器装备：点"使用"变成装备，不消耗数量
        public bool equippedSlot = false;  // true = 装备栏那一格：点"使用"是卸下
        public Text count;
        public int itemNum;

        public void OnPointerEnter(PointerEventData eventData)
        {
            itemMessage.ShowMessage(itemName, itemDescription);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            itemMessage.HideMessage();
        }
        public void ItemClick()
        {
            itemMessage.HideMessage();
            string label = equippedSlot ? "卸下" : (isEquipment ? "装备" : "使用");
            UIUseItem.use(label, equippedSlot ? "取消" : "丢弃", itemName, this); 
        }
        public void itemcount(int Num)
        {
            count.text = Num.ToString();
            itemNum = Num;
        }
        public void Button1Click()                
        {
            if (equippedSlot) { Unequip(); return; }     // 装备栏那一格：卸下
            if (itemNum <= 0) return;

            if (isEquipment)
            {
                Equip();                                 // 装备武器：不消耗数量
            }
            else
            {
                GameManager.Instance.player.AddHP(healValue);
                UseOne();
            }
        }
        public void Button2Click()           
        {
            if (equippedSlot) return;              
            if (itemNum <= 0) return;
            UseOne();
        }


        private void UseOne()
        {
            itemNum -= 1;
            if (itemNum < 0) itemNum = 0;

            GameManager.Instance.SetItemNum(itemId, itemNum);
            if (backpack != null) backpack.Refresh();
            else if (count != null) count.text = itemNum.ToString();
        }

        private void Equip()
        {
            var gm = GameManager.Instance;

            // 已经装着这把（重复点），直接结束，免得又给背包塞一把
            if (gm.equippedId == itemId) return;

            // 换武器时把旧的那把还回背包，不然它数量是 0、装没装都找不到
            if (!string.IsNullOrEmpty(gm.equippedId))
                gm.SetItemNum(gm.equippedId, gm.GetItemNum(gm.equippedId) + 1);

            gm.player.Equip(itemId);
            gm.SetItemNum(itemId, gm.GetItemNum(itemId) - 1);   // 只拿走一把，别把整叠清空
            gm.Equipment = true;
            gm.equippedId = itemId;                      
            if (backpack != null) backpack.Refresh();
        }


        private void Unequip()
        {
            var gm = GameManager.Instance;

            // 身上什么都没装备时点这一格，什么都不做（否则会凭空多出一把）
            if (string.IsNullOrEmpty(gm.equippedId)) return;
            string id = gm.equippedId;

            gm.player.disequeip();
            gm.SetItemNum(id, gm.GetItemNum(id) + 1);           // 只还回一把，别把已有数量覆盖成 1
            gm.Equipment = false;
            gm.equippedId = null;
            if (backpack != null) backpack.Refresh();
        }
    }
}
