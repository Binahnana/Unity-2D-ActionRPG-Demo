using System;
using System.Collections.Generic;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 怪物配置表仓库（纯 C# 类）：负责读取 Enemies.json 并缓存在 Dictionary 中供 O(1) 快速查询。
    /// </summary>
    public class EnemyConfigRepository
    {
        private readonly List<EnemyConfig> _allEnemies = new List<EnemyConfig>();
        private readonly Dictionary<string, EnemyConfig> _lookup = new Dictionary<string, EnemyConfig>();

        /// <summary>
        /// 只读遍历表里所有怪物配置。
        /// </summary>
        public IReadOnlyList<EnemyConfig> AllEnemies => _allEnemies;

        /// <summary>
        /// 已加载的怪物配置总数。
        /// </summary>
        public int Count => _allEnemies.Count;

        /// <summary>
        /// 从 Unity 的 TextAsset（拖进 Inspector 的 Enemies.json）加载配置表。
        /// </summary>
        public bool LoadFromTextAsset(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("[EnemyConfigRepository] jsonAsset 为空，无法加载怪物配置表！");
                return false;
            }

            return LoadFromJson(jsonAsset.text);
        }

        /// <summary>
        /// 从原始 JSON 字符串解析并构建查询字典。
        /// </summary>
        public bool LoadFromJson(string jsonText)
        {
            _allEnemies.Clear();
            _lookup.Clear();

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                Debug.LogError("[EnemyConfigRepository] JSON 文本为空，加载失败！");
                return false;
            }

            EnemyConfigTable table;
            try
            {
                table = JsonUtility.FromJson<EnemyConfigTable>(jsonText);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EnemyConfigRepository] JSON 格式错误，解析失败：{ex.Message}");
                return false;
            }

            if (table == null || table.enemies == null)
            {
                Debug.LogWarning("[EnemyConfigRepository] JSON 里没有找到 enemies 数组。");
                return false;
            }

            foreach (EnemyConfig enemy in table.enemies)
            {
                if (enemy == null || string.IsNullOrWhiteSpace(enemy.id)) continue;

                if (_lookup.ContainsKey(enemy.id))
                {
                    Debug.LogWarning($"[EnemyConfigRepository] 发现重复的怪物 ID: {enemy.id}，已跳过重复项。");
                    continue;
                }

                _allEnemies.Add(enemy);
                _lookup.Add(enemy.id, enemy);
            }

            return true;
        }

        /// <summary>
        /// 按 ID 查询怪物配置；找不到返回 null。
        /// </summary>
        public EnemyConfig GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _lookup.TryGetValue(id, out EnemyConfig config);
            return config;
        }

        /// <summary>
        /// 安全查询版本（类似字典的 TryGetValue）。
        /// </summary>
        public bool TryGetById(string id, out EnemyConfig config)
        {
            config = GetById(id);
            return config != null;
        }
    }
}
