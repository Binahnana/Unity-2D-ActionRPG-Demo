using System;
using System.Collections.Generic;

namespace Demo
{
    /// <summary>
    /// 物品大类枚举。
    /// </summary>
    public enum ItemType
    {
        Consumable, // 消耗品（如治疗药剂）
        Weapon      // 武器装备（可穿戴/卸下，加攻击力）
    }

    /// <summary>
    /// 单件物品的 JSON 配置数据结构。
    /// 注意：Unity 的 JsonUtility 要求类必须贴 [Serializable]，且字段名必须与 Items.json 里的键名完全一致（区分大小写）。
    /// </summary>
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

        /// <summary>
        /// 将 JSON 里的文字 "Consumable" / "Weapon" 安全解析为 C# 枚举。
        /// </summary>
        public ItemType Type
        {
            get
            {
                if (Enum.TryParse(itemType, true, out ItemType parsed))
                {
                    return parsed;
                }
                return ItemType.Consumable;
            }
        }

        public bool IsWeapon => Type == ItemType.Weapon;
    }

    /// <summary>
    /// JSON 最外层外壳类：对应 Items.json 的 { "items": [ ... ] }。
    /// Unity 的 JsonUtility 不能直接解析裸数组，必须包这一层。
    /// </summary>
    [Serializable]
    public class ItemConfigTable
    {
        public List<ItemConfig> items = new List<ItemConfig>();
    }
}
