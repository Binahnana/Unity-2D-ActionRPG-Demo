using System;
using System.Collections.Generic;
using UnityEngine;
namespace Demo
{
    // 物品配置仓库：解析 JSON 并构建 O(1) 查询字典
    public class ItemConfigRepository
    {
        private readonly List<ItemConfig> _allItems = new List<ItemConfig>();
        private readonly Dictionary<string, ItemConfig> _lookup = new Dictionary<string, ItemConfig>();
        public IReadOnlyList<ItemConfig> AllItems => _allItems;
        public int Count => _allItems.Count;
        public bool LoadFromTextAsset(TextAsset jsonAsset)
        {
            if (jsonAsset == null) { Debug.LogError("[ItemConfigRepository] jsonAsset 为空"); return false; }
            return LoadFromJson(jsonAsset.text);
        }
        public bool LoadFromJson(string jsonText)
        {
            _allItems.Clear();
            _lookup.Clear();
            if (string.IsNullOrWhiteSpace(jsonText)) { Debug.LogError("[ItemConfigRepository] JSON 文本为空"); return false; }
            ItemConfigTable table;
            try { table = JsonUtility.FromJson<ItemConfigTable>(jsonText); }
            catch (Exception ex) { Debug.LogError($"[ItemConfigRepository] JSON 解析失败：{ex.Message}"); return false; }
            if (table == null || table.items == null) { Debug.LogWarning("[ItemConfigRepository] 缺少 items 数组"); return false; }
            foreach (ItemConfig item in table.items)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.id)) continue;
                if (!_lookup.TryAdd(item.id, item)) { Debug.LogWarning($"[ItemConfigRepository] 重复物品 ID：{item.id}"); continue; }
                _allItems.Add(item);
            }
            return true;
        }
        public ItemConfig GetById(string id) =>
            string.IsNullOrEmpty(id) ? null : _lookup.TryGetValue(id, out ItemConfig config) ? config : null;
        public bool TryGetById(string id, out ItemConfig config)
        {
            config = GetById(id);
            return config != null;
        }
    }
}
