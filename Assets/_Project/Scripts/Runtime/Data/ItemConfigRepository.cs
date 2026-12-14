using System;
using System.Collections.Generic;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 物品配置表仓库（纯 C# 类）：负责读取 Items.json 并缓存在 Dictionary 中供 O(1) 快速查询。
    /// </summary>
    public class ItemConfigRepository
    {
        private readonly List<ItemConfig> _allItems = new List<ItemConfig>();
        private readonly Dictionary<string, ItemConfig> _lookup = new Dictionary<string, ItemConfig>();

        /// <summary>
        /// 只读遍历表里所有物品（如背包/存档遍历）。
        /// </summary>
        public IReadOnlyList<ItemConfig> AllItems => _allItems;

        /// <summary>
        /// 已加载的物品总数。
        /// </summary>
        public int Count => _allItems.Count;

        /// <summary>
        /// 从 Unity 的 TextAsset（拖进 Inspector 的 Items.json）加载配置表。
        /// </summary>
        public bool LoadFromTextAsset(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("[ItemConfigRepository] jsonAsset 为空，无法加载物品配置表！");
                return false;
            }

            return LoadFromJson(jsonAsset.text);
        }

        /// <summary>
        /// 从原始 JSON 字符串解析并构建查询字典。
        /// </summary>
        public bool LoadFromJson(string jsonText)
        {
            _allItems.Clear();
            _lookup.Clear();

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                Debug.LogError("[ItemConfigRepository] JSON 文本为空，加载失败！");
                return false;
            }

            ItemConfigTable table;
            try
            {
                table = JsonUtility.FromJson<ItemConfigTable>(jsonText);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ItemConfigRepository] JSON 格式错误，解析失败：{ex.Message}");
                return false;
            }

            if (table == null || table.items == null)
            {
                Debug.LogWarning("[ItemConfigRepository] JSON 里没有找到 items 数组。");
                return false;
            }

            foreach (ItemConfig item in table.items)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.id)) continue;

                if (_lookup.ContainsKey(item.id))
                {
                    Debug.LogWarning($"[ItemConfigRepository] 发现重复的物品 ID: {item.id}，已跳过重复项。");
                    continue;
                }

                _allItems.Add(item);
                _lookup.Add(item.id, item);
            }

            return true;
        }

        /// <summary>
        /// 按 ID 查询物品配置；找不到返回 null。
        /// </summary>
        public ItemConfig GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _lookup.TryGetValue(id, out ItemConfig config);
            return config;
        }

        /// <summary>
        /// 安全查询版本（类似字典的 TryGetValue）。
        /// </summary>
        public bool TryGetById(string id, out ItemConfig config)
        {
            config = GetById(id);
            return config != null;
        }
    }
}
