using System;
using System.Collections.Generic;
namespace Demo
{
    // 单个怪物配置，字段名与 Enemies.json 一致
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
        public float phase2HpRatio;
        public float phase2SpeedMultiplier;
        public float phase2AttackSpeedMultiplier;
        public float phase2SkillInterval;
        public float phase2SkillDamageMultiplier;
    }
    // JsonUtility 不能直接解析裸数组，需要包一层外壳
    [Serializable]
    public class EnemyConfigTable
    {
        public List<EnemyConfig> enemies = new List<EnemyConfig>();
    }
}
