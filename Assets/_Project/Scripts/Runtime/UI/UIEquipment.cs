using UnityEngine;

namespace Demo
{
    // 装备栏里的武器格：点一下卸下，大剑回到背包
    public class UIEquipment : MonoBehaviour
    {
        public string itemname;
        public UIBackpack backpack;

        public void oncilck()
        {
            GameManager gm = GameManager.Instance;
            gm.player.disequeip();            
            gm.SetItemNum("sword", 1);          
            gm.Equipment = false;
            if (backpack != null) backpack.Refresh();   
        }
    }
}
