using System;
using System.Collections.Generic;
using Demo.Core;
namespace Demo
{
    // 背包与装备运行时模型：只管数据，变化时通过 InventoryChangedEvent 广播
    public class InventoryModel
    {
        private readonly ItemConfigRepository _configRepo;
        private readonly Dictionary<string, int> _itemCounts = new Dictionary<string, int>();
        private string _equippedWeaponId;
        public ItemConfigRepository ConfigRepo => _configRepo;
        public string EquippedWeaponId => _equippedWeaponId;
        public bool HasEquippedWeapon => !string.IsNullOrEmpty(_equippedWeaponId);
        public IReadOnlyDictionary<string, int> ItemCounts => _itemCounts;
        public InventoryModel(ItemConfigRepository configRepo) => _configRepo = configRepo;
        public int GetCount(string itemId) => !string.IsNullOrEmpty(itemId) && _itemCounts.TryGetValue(itemId, out int count) ? count : 0;
        public void SetCount(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            int oldCount = GetCount(itemId);
            int clamped = SetCountInternal(itemId, count);
            EventCenter.Publish(new InventoryChangedEvent(itemId, clamped, clamped - oldCount));
        }
        public void AddItem(string itemId, int amount = 1) { if (!string.IsNullOrEmpty(itemId) && amount > 0) SetCount(itemId, GetCount(itemId) + amount); }
        public bool TryConsumeItem(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0 || GetCount(itemId) < amount) return false;
            SetCount(itemId, GetCount(itemId) - amount);
            return true;
        }
        public ItemConfig GetEquippedWeaponConfig() => HasEquippedWeapon && _configRepo != null ? _configRepo.GetById(_equippedWeaponId) : null;
        // 先改完所有内部数据，再统一广播一次事件，保证监听者看到完整一致的状态
        public bool TryEquipWeapon(string weaponId, out ItemConfig weaponConfig)
        {
            weaponConfig = null;
            if (string.IsNullOrEmpty(weaponId) || _equippedWeaponId == weaponId) return false;
            if (_configRepo == null || !_configRepo.TryGetById(weaponId, out weaponConfig) || !weaponConfig.IsWeapon) return false;
            if (GetCount(weaponId) <= 0) return false;
            if (HasEquippedWeapon) SetCountInternal(_equippedWeaponId, GetCount(_equippedWeaponId) + 1);
            int newCount = SetCountInternal(weaponId, GetCount(weaponId) - 1);
            _equippedWeaponId = weaponId;
            EventCenter.Publish(new InventoryChangedEvent(weaponId, newCount));
            return true;
        }
        public bool TryUnequipWeapon(out string previousWeaponId)
        {
            previousWeaponId = _equippedWeaponId;
            if (!HasEquippedWeapon) return false;
            _equippedWeaponId = null;
            EventCenter.Publish(new InventoryChangedEvent(previousWeaponId, SetCountInternal(previousWeaponId, GetCount(previousWeaponId) + 1)));
            return true;
        }
        // 仅直接改装备记录，不动背包数量（读档快照不含身上武器）
        public void SetEquippedWeaponDirect(string weaponId)
        {
            _equippedWeaponId = string.IsNullOrEmpty(weaponId) ? null : weaponId;
            EventCenter.Publish(new InventoryChangedEvent(_equippedWeaponId ?? string.Empty, GetCount(_equippedWeaponId)));
        }
        public void Clear() { _itemCounts.Clear(); _equippedWeaponId = null; EventCenter.Publish(new InventoryChangedEvent(string.Empty, 0)); }
        public void ExportItems(List<ItemStackData> targetList)
        {
            if (targetList == null) return;
            targetList.Clear();
            foreach (KeyValuePair<string, int> kv in _itemCounts)
                if (!string.IsNullOrEmpty(kv.Key) && kv.Value > 0) targetList.Add(new ItemStackData(kv.Key, kv.Value));
        }
        // 广播 delta = 0：刷新已打开背包，但不误触发新拾取物品的背包红点
        public void LoadSnapshot(IReadOnlyList<ItemStackData> items, string equippedWeaponId)
        {
            _itemCounts.Clear();
            if (items != null) for (int i = 0; i < items.Count; i++)
                if (!string.IsNullOrEmpty(items[i].itemId) && items[i].count > 0) _itemCounts[items[i].itemId] = items[i].count;
            _equippedWeaponId = string.IsNullOrEmpty(equippedWeaponId) ? null : equippedWeaponId;
            EventCenter.Publish(new InventoryChangedEvent(string.Empty, 0, 0));
        }
        private int SetCountInternal(string itemId, int count)
        {
            int clamped = Math.Max(0, count);
            if (clamped == 0) _itemCounts.Remove(itemId); else _itemCounts[itemId] = clamped;
            return clamped;
        }
    }
}
