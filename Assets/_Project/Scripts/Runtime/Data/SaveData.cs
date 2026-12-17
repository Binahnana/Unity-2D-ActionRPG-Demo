using System;
using System.Collections.Generic;

namespace Demo
{
    /// <summary>
    /// 背包单个物品条目的序列化结构。
    /// 面试考点：Unity 内置的 JsonUtility 不支持直接序列化 Dictionary&lt;K, V&gt;，
    /// 因此工程中标准做法是用 List&lt;ItemStackData&gt; 承接字典键值对落盘。
    /// </summary>
    [Serializable]
    public struct ItemStackData
    {
        public string itemId;
        public int count;

        public ItemStackData(string itemId, int count)
        {
            this.itemId = itemId;
            this.count = count;
        }
    }

    /// <summary>
    /// 结构化 JSON 存档根数据模型（替代旧版 Demo.txt 手拼 key=value）。
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        // 1. 存档元信息（version 用于跨版本存档迁移兼容，savedAt 记录可读保存时间）
        public int version = CurrentVersion;
        public string savedAt;

        // 2. 玩家状态（存裸攻击力 baseAttack，武器加成在读档后通过 equippedWeaponId 重新挂载，防止攻击力翻倍叠加）
        public float hp = 100f;
        public float baseAttack = 30f;
        public string equippedWeaponId;
        public float posX;
        public float posY;

        // 3. 背包物品快照（仅记录背包内的数量，不含已穿在身上的那把武器）
        public List<ItemStackData> items = new List<ItemStackData>();

        // 4. 关卡世界与任务进度
        public List<string> completedMissions = new List<string>();
        public List<string> openedChests = new List<string>();

        // 5. 音频音量设置
        public float bgmVolume = 1f;
        public float sfxVolume = 1f;
    }
}
