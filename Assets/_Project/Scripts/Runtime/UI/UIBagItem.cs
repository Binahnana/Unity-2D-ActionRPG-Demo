using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Demo
{
    public class UIBagItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public UIItemsShowMessage itemMessage;
        public UIUseItem UIUseItem;
        public UIBackpack backpack;
        public string itemName;
        public string itemDescription;
        public string itemId = "handle";
        public float healValue = 30f;
        public bool isEquipment = false;
        public bool equippedSlot = false;
        public Text count;
        public int itemNum;
        public void OnPointerEnter(PointerEventData eventData) => itemMessage.ShowMessage(itemName, itemDescription);
        public void OnPointerExit(PointerEventData eventData) => itemMessage.HideMessage();
        public void ItemClick() { itemMessage.HideMessage(); UIUseItem.use(equippedSlot ? "卸下" : (isEquipment ? "装备" : "使用"), equippedSlot ? "取消" : "丢弃", itemName, this); }
        public void itemcount(int Num) { count.text = Num.ToString(); itemNum = Num; }
        public void Button1Click()
        {
            if (equippedSlot) { Unequip(); return; }
            if (itemNum <= 0) return;
            if (isEquipment) { Equip(); return; }
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null) return;
            ItemConfig config = gm.ItemConfigs?.GetById(itemId);
            gm.player.AddHP(config != null ? config.healValue : healValue);
            gm.Inventory.TryConsumeItem(itemId);
        }
        public void Button2Click() { if (!equippedSlot && itemNum > 0) GameManager.Instance?.Inventory?.TryConsumeItem(itemId); }
        private void Equip()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null || !gm.Inventory.TryEquipWeapon(itemId, out ItemConfig weaponConfig)) return;
            gm.player.Equip(weaponConfig.id);
            if (backpack != null) backpack.backpacktext();
        }
        private void Unequip()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null || !gm.Inventory.TryUnequipWeapon(out _)) return;
            gm.player.disequeip();
            if (backpack != null) backpack.backpacktext();
        }
    }
}
