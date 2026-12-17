using System;
using System.Collections.Generic;
using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 背包与装备的运行时数据模型（纯 C# 类，不继承 MonoBehaviour）。
    /// 职责：只管理“背包里有什么、各有多少个、当前装备了哪把武器”，不碰任何场景物体或 UI。
    /// 数据变化时通过 EventCenter 广播 InventoryChangedEvent。
    /// </summary>
    public class InventoryModel
    {
        private readonly ItemConfigRepository _configRepo;
        private readonly Dictionary<string, int> _itemCounts = new Dictionary<string, int>();
        private string _equippedWeaponId;

        public ItemConfigRepository ConfigRepo => _configRepo;
        public string EquippedWeaponId => _equippedWeaponId;
        public bool HasEquippedWeapon => !string.IsNullOrEmpty(_equippedWeaponId);
        public IReadOnlyDictionary<string, int> ItemCounts => _itemCounts;

        public InventoryModel(ItemConfigRepository configRepo)
        {
            _configRepo = configRepo;
        }

        /// <summary>
        /// 查询某件物品在背包中的数量；不存在时安全返回 0。
        /// </summary>
        public int GetCount(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return 0;
            return _itemCounts.TryGetValue(itemId, out int count) ? count : 0;
        }

        /// <summary>
        /// 直接设置某件物品的数量（常用于初始化、读档），自动限制不小于 0。
        /// </summary>
        public void SetCount(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId)) return;

            int oldCount = GetCount(itemId);
            int clamped = SetCountInternal(itemId, count);
            EventCenter.Publish(new InventoryChangedEvent(itemId, clamped, clamped - oldCount));
        }

        /// <summary>
        /// 增加物品数量（如拾取掉落物、卸下武器还回背包）。
        /// </summary>
        public void AddItem(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0) return;
            SetCount(itemId, GetCount(itemId) + amount);
        }

        /// <summary>
        /// 尝试消耗指定数量的物品（如喝药、丢弃）。数量不足时返回 false，不做修改。
        /// </summary>
        public bool TryConsumeItem(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0) return false;

            int current = GetCount(itemId);
            if (current < amount) return false;

            SetCount(itemId, current - amount);
            return true;
        }

        /// <summary>
        /// 获取当前装备武器的配置数据；未装备或配置缺失时返回 null。
        /// </summary>
        public ItemConfig GetEquippedWeaponConfig()
        {
            if (!HasEquippedWeapon || _configRepo == null) return null;
            return _configRepo.GetById(_equippedWeaponId);
        }

        /// <summary>
        /// 从背包中装备一把武器：
        /// 1. 校验配置表里确实是武器且背包里有货；
        /// 2. 如果身上原本有旧武器，自动把旧武器还回背包 +1；
        /// 3. 从背包扣掉 1 把新武器并记录为当前装备，最后统一广播一次事件。
        /// </summary>
        public bool TryEquipWeapon(string weaponId, out ItemConfig weaponConfig)
        {
            weaponConfig = null;
            if (string.IsNullOrEmpty(weaponId)) return false;
            if (_equippedWeaponId == weaponId) return false;
            if (_configRepo == null || !_configRepo.TryGetById(weaponId, out weaponConfig)) return false;
            if (!weaponConfig.IsWeapon) return false;
            if (GetCount(weaponId) <= 0) return false;

            // 先把内部数据全部改完，再统一发一次事件（保证监听者看到的永远是完整一致的状态）
            if (HasEquippedWeapon)
            {
                SetCountInternal(_equippedWeaponId, GetCount(_equippedWeaponId) + 1);
            }

            int newCount = SetCountInternal(weaponId, GetCount(weaponId) - 1);
            _equippedWeaponId = weaponId;
            EventCenter.Publish(new InventoryChangedEvent(weaponId, newCount));
            return true;
        }

        /// <summary>
        /// 卸下当前装备的武器，并还回背包 +1。
        /// </summary>
        public bool TryUnequipWeapon(out string previousWeaponId)
        {
            previousWeaponId = _equippedWeaponId;
            if (!HasEquippedWeapon) return false;

            _equippedWeaponId = null;
            int newCount = SetCountInternal(previousWeaponId, GetCount(previousWeaponId) + 1);
            EventCenter.Publish(new InventoryChangedEvent(previousWeaponId, newCount));
            return true;
        }

        /// <summary>
        /// 仅直接修改当前装备记录，不动背包数量。
        /// 专门用于读档还原（存档里的背包数量本来就不包含身上那把）以及旧 UI 过渡兼容。
        /// </summary>
        public void SetEquippedWeaponDirect(string weaponId)
        {
            _equippedWeaponId = string.IsNullOrEmpty(weaponId) ? null : weaponId;
            EventCenter.Publish(new InventoryChangedEvent(_equippedWeaponId ?? string.Empty, GetCount(_equippedWeaponId)));
        }

        /// <summary>
        /// 清空整个背包与装备状态。
        /// </summary>
        public void Clear()
        {
            _itemCounts.Clear();
            _equippedWeaponId = null;
            EventCenter.Publish(new InventoryChangedEvent(string.Empty, 0));
        }

        /// <summary>
        /// 导出当前背包中所有数量大于 0 的物品到存档列表（将 Dictionary 转为 JsonUtility 支持的 List）。
        /// </summary>
        public void ExportItems(List<ItemStackData> targetList)
        {
            if (targetList == null) return;
            targetList.Clear();

            foreach (KeyValuePair<string, int> kv in _itemCounts)
            {
                if (!string.IsNullOrEmpty(kv.Key) && kv.Value > 0)
                {
                    targetList.Add(new ItemStackData(kv.Key, kv.Value));
                }
            }
        }

        /// <summary>
        /// 从存档快照一次性还原背包与当前装备状态。
        /// 注意广播事件的 delta 传 0：既通知已打开的背包刷新界面，又避免误触发“新拾取物品”的背包红点。
        /// </summary>
        public void LoadSnapshot(IReadOnlyList<ItemStackData> items, string equippedWeaponId)
        {
            _itemCounts.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    ItemStackData entry = items[i];
                    if (!string.IsNullOrEmpty(entry.itemId) && entry.count > 0)
                    {
                        _itemCounts[entry.itemId] = entry.count;
                    }
                }
            }

            _equippedWeaponId = string.IsNullOrEmpty(equippedWeaponId) ? null : equippedWeaponId;
            EventCenter.Publish(new InventoryChangedEvent(string.Empty, 0, 0));
        }

        private int SetCountInternal(string itemId, int count)
        {
            int clamped = Math.Max(0, count);
            if (clamped == 0)
            {
                _itemCounts.Remove(itemId);
            }
            else
            {
                _itemCounts[itemId] = clamped;
            }

            return clamped;
        }
    }
}
