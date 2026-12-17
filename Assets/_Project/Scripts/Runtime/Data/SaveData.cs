using System;
using System.Collections.Generic;
namespace Demo
{
    // JsonUtility 不支持 Dictionary，背包用 List 承接键值对落盘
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
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public string savedAt;
        public float hp = 100f;
        public float baseAttack = 30f; // 存裸攻击力，武器加成读档后按 equippedWeaponId 重挂，避免叠加
        public string equippedWeaponId;
        public float posX;
        public float posY;
        public List<ItemStackData> items = new List<ItemStackData>();
        public List<string> completedMissions = new List<string>();
        public List<string> openedChests = new List<string>();
        public float bgmVolume = 1f;
        public float sfxVolume = 1f;
    }
}
