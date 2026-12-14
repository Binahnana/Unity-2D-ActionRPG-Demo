using TMPro;
using UnityEngine;
using Demo.Core;

namespace Demo
{
    public class UIBackpack: MonoBehaviour
    {
        public GameObject backpackUI;
        public TextMeshProUGUI[] playertext;
        public GameObject Handle;         // 小型治疗药剂
        public GameObject HandlePro;      // 中型治疗药剂
        public GameObject HandleMax;      // 强效治疗药剂
        public GameObject[] Weapons;      // 所有武器装备：加新武器拖进来就行
        public GameObject WeaponSlot;     // 装备栏那一格（只显示当前装备的那把）
        public Transform BackpackParent;
        public UIItemsShowMessage itemMessage;   
        public UIUseItem useitemMenu;
        private void OnEnable()
        {
            EventCenter.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        }

        private void OnDisable()
        {
            EventCenter.Unsubscribe<InventoryChangedEvent>(OnInventoryChanged);
        }
        private void OnInventoryChanged(InventoryChangedEvent evt)
        {
            // 只有背包面板当前打开着时才刷新，关着时不白费性能
            if (backpackUI != null && backpackUI.activeInHierarchy)
            {
                Refresh();
            }
        }
        public void backpackopen()
        {
            backpackUI.SetActive(true);
            Refresh();
        }

        // 打开背包、装备/卸下之后都走这里
        public void Refresh()
        {
            backpacktext();
            additems();
            UpdateWeaponSlot();
        }

        public void backpacktext()
        {
            if (playertext == null) return;              

            PlayerController p = FindFirstObjectByType<PlayerController>();
            int hp  = p != null ? Mathf.RoundToInt(p.HPnow) : 0;
            int atk = p != null ? Mathf.RoundToInt(p.attackDamage) : 0;

            for (int i = 0; i < playertext.Length; i++)
            {
                if (playertext[i] == null) continue;     

                switch (i)
                {
                    case 0: playertext[i].text = "ATK:" + atk; break; 
                    case 1: playertext[i].text = "HP:" + hp;   break;  
                }
            }
        }

        public void additems()
        {
            for (int i = BackpackParent.childCount - 1; i >= 0; i--)
            {
                Transform child = BackpackParent.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }

            AddOne(Handle,    "handle",    GameManager.Instance.GetItemNum("handle"));
            AddOne(HandlePro, "handlepro", GameManager.Instance.GetItemNum("handlepro"));
            AddOne(HandleMax, "handlemax", GameManager.Instance.GetItemNum("handlemax"));

            // 武器：有几把生成几格，id 从预制体自己身上取
            if (Weapons != null)
            {
                foreach (GameObject w in Weapons)
                {
                  
                    UIBagItem src = w != null ? w.GetComponent<UIBagItem>() : null;
                    if (src != null) AddOne(w, src.itemId, GameManager.Instance.GetItemNum(src.itemId));
                }
            }
        }

        void AddOne(GameObject prefab, string id, int num)
        {
            if (prefab == null || num <= 0) return;

            GameObject go = Instantiate(prefab, BackpackParent);
            UIBagItem bagItem = go.GetComponent<UIBagItem>();
            bagItem.itemMessage = itemMessage;
            bagItem.UIUseItem = useitemMenu;
            bagItem.backpack = this;
            bagItem.itemId = id;
            ItemConfig config = GameManager.Instance?.ItemConfigs?.GetById(id);
            if (config != null)
            {
                bagItem.itemName = config.displayName;
                bagItem.itemDescription = config.description;
            }
            bagItem.itemcount(num);
        }

        // 装备栏那一格：跟着 GameManager.equippedId 走，换武器不用改场景
        void UpdateWeaponSlot()
        {
            if (WeaponSlot == null) return;

            GameManager gm = GameManager.Instance;
            GameObject prefab = string.IsNullOrEmpty(gm.equippedId) ? null : WeaponPrefab(gm.equippedId);
            bool has = gm.Equipment && prefab != null;

            WeaponSlot.SetActive(has);
            if (!has) return;

            UIBagItem slotItem = WeaponSlot.GetComponent<UIBagItem>();
            UIBagItem srcItem = prefab.GetComponent<UIBagItem>();
            if (slotItem != null && srcItem != null)
            {
                slotItem.itemId = srcItem.itemId;
                slotItem.itemName = srcItem.itemName;
                slotItem.itemDescription = srcItem.itemDescription;
            }

            // 只换武器图标那一层（子物体）；最外层是按钮底板，所有武器共用，不能覆盖
            UnityEngine.UI.Image srcArt = ArtImage(prefab);
            UnityEngine.UI.Image slotArt = ArtImage(WeaponSlot);
            if (srcArt != null && slotArt != null) slotArt.sprite = srcArt.sprite;
        }

        // 跳过最外层背景框，取第一个有 sprite 的子 Image
        UnityEngine.UI.Image ArtImage(GameObject go)
        {
            UnityEngine.UI.Image rootImg = go.GetComponent<UnityEngine.UI.Image>();
            foreach (UnityEngine.UI.Image img in go.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            {
                if (img == rootImg) continue;
                if (img.sprite != null) return img;
            }
            return null;
        }

        GameObject WeaponPrefab(string id)
        {
            if (Weapons == null) return null;
            foreach (GameObject w in Weapons)
            {
                if (w == null) continue;
                UIBagItem bi = w.GetComponent<UIBagItem>();
                if (bi != null && bi.itemId == id) return w;
            }
            return null;
        }
    }
}
