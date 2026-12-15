using System;
using System.Collections.Generic;

namespace Demo
{
    /// <summary>
    /// 单个怪物的 JSON 配置数据结构。
    /// 注意：Unity 的 JsonUtility 要求类必须贴 [Serializable]，且字段名必须与 Enemies.json 里的键名完全一致（区分大小写）。
    /// </summary>
    [Serializable]
    public class EnemyConfig
    {
        public string id;
        public string displayName;
        public float hpMax;
        public float speed;
        public float attackLength;
        public float attackDelay;
        public float attackTime;
        public float hurtTime;
        public float dieTime;
        public float knockbackForce;
        public float knockbackTime;
        public float skillDamage;
        public float skillDelay;
        public float skillTime;
        public float skillInterval;
        public float skillRange;
    }

    /// <summary>
    /// JSON 最外层外壳类：对应 Enemies.json 的 { "enemies": [ ... ] }。
    /// Unity 的 JsonUtility 不能直接解析裸数组，必须包这一层。
    /// </summary>
    [Serializable]
    public class EnemyConfigTable
    {
        public List<EnemyConfig> enemies = new List<EnemyConfig>();
    }
}
