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
            if(equippedSlot)
            {
                Unequip();return;
            }
            if (itemNum <= 0) return;
            if(isEquipment)
            {
                Equip();
            }else
            {
                var gm = GameManager.Instance;
                if (gm == null || gm.Inventory == null) return;
                ItemConfig config = gm.ItemConfigs?.GetById(itemId);
                float heal = config != null ? config.healValue : healValue;
                gm.player.AddHP(heal);
                gm.Inventory.TryConsumeItem(itemId);
            }
        }
        public void Button2Click()
        {
            if (equippedSlot) return;
            if (itemNum <= 0) return;
            GameManager.Instance?.Inventory?.TryConsumeItem(itemId);
        }
        private void Equip()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null) return;
            if(gm.Inventory.TryEquipWeapon(itemId,out ItemConfig weaponConfig))
            {
                gm.player.Equip(weaponConfig.id);
                if (backpack != null) backpack.backpacktext();
            }
        }
        private void Unequip()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null) return;
            if(gm.Inventory.TryUnequipWeapon(out _))
            {
                gm.player.disequeip();
                if (backpack != null) backpack.backpacktext();
            }

        }
    }
}

