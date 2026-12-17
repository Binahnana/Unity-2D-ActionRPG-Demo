using System;
using System.Collections.Generic;
using UnityEngine;
namespace Demo
{
    // 怪物配置仓库：解析 JSON 并构建 O(1) 查询字典
    public class EnemyConfigRepository
    {
        private readonly List<EnemyConfig> _allEnemies = new List<EnemyConfig>();
        private readonly Dictionary<string, EnemyConfig> _lookup = new Dictionary<string, EnemyConfig>();
        public IReadOnlyList<EnemyConfig> AllEnemies => _allEnemies;
        public int Count => _allEnemies.Count;
        public bool LoadFromTextAsset(TextAsset jsonAsset)
        {
            if (jsonAsset == null) { Debug.LogError("[EnemyConfigRepository] jsonAsset 为空"); return false; }
            return LoadFromJson(jsonAsset.text);
        }
        public bool LoadFromJson(string jsonText)
        {
            _allEnemies.Clear();
            _lookup.Clear();
            if (string.IsNullOrWhiteSpace(jsonText)) { Debug.LogError("[EnemyConfigRepository] JSON 文本为空"); return false; }
            EnemyConfigTable table;
            try { table = JsonUtility.FromJson<EnemyConfigTable>(jsonText); }
            catch (Exception ex) { Debug.LogError($"[EnemyConfigRepository] JSON 解析失败：{ex.Message}"); return false; }
            if (table == null || table.enemies == null) { Debug.LogWarning("[EnemyConfigRepository] 缺少 enemies 数组"); return false; }
            foreach (EnemyConfig enemy in table.enemies)
            {
                if (enemy == null || string.IsNullOrWhiteSpace(enemy.id)) continue;
                if (!_lookup.TryAdd(enemy.id, enemy)) { Debug.LogWarning($"[EnemyConfigRepository] 重复怪物 ID：{enemy.id}"); continue; }
                _allEnemies.Add(enemy);
            }
            return true;
        }
        public EnemyConfig GetById(string id) =>
            string.IsNullOrEmpty(id) ? null : _lookup.TryGetValue(id, out EnemyConfig config) ? config : null;
        public bool TryGetById(string id, out EnemyConfig config)
        {
            config = GetById(id);
            return config != null;
        }
    }
}
