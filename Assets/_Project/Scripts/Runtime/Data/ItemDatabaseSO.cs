using System.Collections.Generic;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 全游戏物品的“总图鉴”（ScriptableObject）。
    /// 在 Inspector 里把所有 ItemConfigSO 拖进列表，运行时自动转成 Dictionary 供 O(1) 快速查询。
    /// </summary>
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Demo/Config/Item Database")]
    public class ItemDatabaseSO : ScriptableObject
    {
        [SerializeField] private List<ItemConfigSO> _items = new List<ItemConfigSO>();

        // 运行时缓存的查询字典（不序列化，只用于加速查找）
        private Dictionary<string, ItemConfigSO> _lookup;

        /// <summary>
        /// 只读遍历所有已配置的物品（如背包/存档遍历）。
        /// </summary>
        public IReadOnlyList<ItemConfigSO> AllItems => _items;

        /// <summary>
        /// 根据物品 ID 查找配置卡片；找不到返回 null。
        /// </summary>
        public ItemConfigSO GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            EnsureLookupBuilt();
            _lookup.TryGetValue(id, out ItemConfigSO config);
            return config;
        }

        /// <summary>
        /// 安全查询版本（类似字典的 TryGetValue）。
        /// </summary>
        public bool TryGetById(string id, out ItemConfigSO config)
        {
            config = GetById(id);
            return config != null;
        }

        private void EnsureLookupBuilt()
        {
            if (_lookup != null) return;

            _lookup = new Dictionary<string, ItemConfigSO>(_items.Count);
            foreach (ItemConfigSO item in _items)
            {
                if (item == null || string.IsNullOrEmpty(item.Id)) continue;

                if (_lookup.ContainsKey(item.Id))
                {
                    Debug.LogWarning($"[ItemDatabaseSO] 发现重复的物品 ID: {item.Id}，已跳过重复项。", this);
                    continue;
                }

                _lookup.Add(item.Id, item);
            }
        }

        /// <summary>
        /// 编辑器下修改列表时自动清空缓存，保证下次查到最新配置。
        /// </summary>
        private void OnValidate()
        {
            _lookup = null;
        }
    }
}
