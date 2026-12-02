using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 物品大类枚举：在 Inspector 里会自动变成下拉选择框。
    /// </summary>
    public enum ItemType
    {
        Consumable, // 消耗品（如治疗药剂）
        Weapon      // 武器装备（可穿戴/卸下，加攻击力）
    }

    /// <summary>
    /// 单件物品的“数据卡片”（ScriptableObject）。
    /// 不挂在场景物体上，而是直接保存在 Project 文件夹里作为 .asset 配置文件。
    /// </summary>
    [CreateAssetMenu(fileName = "Item_New", menuName = "Demo/Config/Item Config")]
    public class ItemConfigSO : ScriptableObject
    {
        [Header("基础信息")]
        [Tooltip("唯一英文 ID，必须和存档/逻辑对应，如 handle / sword / firesword")]
        [SerializeField] private string _id;

        [Tooltip("UI 上显示的中文名字，如 小型治疗药剂")]
        [SerializeField] private string _displayName;

        [TextArea(2, 4)]
        [SerializeField] private string _description;

        [SerializeField] private Sprite _icon;
        [SerializeField] private ItemType _itemType = ItemType.Consumable;

        [Header("数值效果")]
        [Tooltip("消耗品回血量（仅 Consumable 生效）")]
        [Min(0f)]
        [SerializeField] private float _healValue;

        [Tooltip("武器攻击力加成（仅 Weapon 生效）")]
        [Min(0)]
        [SerializeField] private int _attackBonus;

        // 对外只开放“只读属性”：别的脚本只能看数值，不能在运行时把配置改乱
        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public ItemType ItemType => _itemType;
        public float HealValue => _healValue;
        public int AttackBonus => _attackBonus;
    }
}
