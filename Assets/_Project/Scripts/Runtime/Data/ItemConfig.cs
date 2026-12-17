using System;
using System.Collections.Generic;
namespace Demo
{
    public enum ItemType { Consumable, Weapon }
    // 单件物品配置，字段名与 Items.json 一致
    [Serializable]
    public class ItemConfig
    {
        public string id;
        public string displayName;
        public string description;
        public string itemType;
        public float healValue;
        public int attackBonus;
        public string iconPath;
        public ItemType Type => Enum.TryParse(itemType, true, out ItemType parsed) ? parsed : ItemType.Consumable;
        public bool IsWeapon => Type == ItemType.Weapon;
    }
    // JsonUtility 不能直接解析裸数组，需要包一层外壳
    [Serializable]
    public class ItemConfigTable
    {
        public List<ItemConfig> items = new List<ItemConfig>();
    }
}
