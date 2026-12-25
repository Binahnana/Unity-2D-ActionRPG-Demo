using System.Collections.Generic;
using Demo.Core;
using TMPro;
using UnityEngine;
namespace Demo
{
    public class UIBackpack : MonoBehaviour
    {
        public const string RedDotPath = "Main/Backpack";
        public GameObject backpackUI;
        public TextMeshProUGUI[] playertext;
        public GameObject Handle, HandlePro, HandleMax;
        public GameObject[] Weapons;
        public GameObject WeaponSlot;
        public Transform BackpackParent;
        public UIItemsShowMessage itemMessage;
        public UIUseItem useitemMenu;
        [Header("空槽位网格设置")]
        [SerializeField] private int minSlotCount = 20;
        [SerializeField] private int columnCount = 4;
        [SerializeField] private Sprite emptySlotSprite;
        [SerializeField] private Color emptySlotColor = new Color(0.60f, 0.54f, 0.49f, 0.78f);
        [SerializeField] private float emptySlotPpu = 2.6f;
        private bool _readyForRedDot, _cleanedInitialChildren;
        private UIPanel _backpackPanel;
        private readonly Dictionary<string, UIBagItem> _slotCache = new Dictionary<string, UIBagItem>();
        private readonly HashSet<string> _activeSlotIds = new HashSet<string>();
        private readonly List<GameObject> _emptySlotPool = new List<GameObject>();
        private void Start()
        {
            _readyForRedDot = true;
            if (backpackUI == null) return;
            _backpackPanel = backpackUI.GetComponent<UIPanel>();
            if (_backpackPanel != null) _backpackPanel.OnClosed += HideSubMenus;
        }
        private void OnDestroy() { if (_backpackPanel != null) _backpackPanel.OnClosed -= HideSubMenus; }
        private void OnEnable() => EventCenter.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        private void OnDisable() => EventCenter.Unsubscribe<InventoryChangedEvent>(OnInventoryChanged);
        private void HideSubMenus()
        {
            if (itemMessage != null) itemMessage.HideMessage();
            if (useitemMenu != null) useitemMenu.gameObject.SetActive(false);
        }
        private void OnInventoryChanged(InventoryChangedEvent evt)
        {
            if (backpackUI != null && backpackUI.activeInHierarchy) Refresh();
            else if (_readyForRedDot && evt.Delta > 0) RedDotSystem.AddCount(RedDotPath, evt.Delta);
        }
        public void backpackopen()
        {
            if (UIManager.Instance != null) UIManager.Instance.OpenPopup("Backpack");
            else if (backpackUI != null) backpackUI.SetActive(true);
            RedDotSystem.Clear(RedDotPath);
            Refresh();
        }
        public void Refresh() { backpacktext(); additems(); UpdateWeaponSlot(); }
        public void backpacktext()
        {
            if (playertext == null) return;
            PlayerController p = GameManager.Instance != null && GameManager.Instance.player != null ? GameManager.Instance.player : FindFirstObjectByType<PlayerController>();
            if (playertext.Length > 0 && playertext[0] != null) playertext[0].text = "ATK:" + (p != null ? Mathf.RoundToInt(p.attackDamage) : 0);
            if (playertext.Length > 1 && playertext[1] != null) playertext[1].text = "HP:" + (p != null ? Mathf.RoundToInt(p.HPnow) : 0);
        }
        public void additems()
        {
            if (BackpackParent == null) return;
            if (!_cleanedInitialChildren)
            {
                _cleanedInitialChildren = true;
                for (int i = BackpackParent.childCount - 1; i >= 0; i--)
                {
                    Transform child = BackpackParent.GetChild(i); child.SetParent(null); Destroy(child.gameObject);
                }
            }
            _activeSlotIds.Clear();
            GameManager gm = GameManager.Instance;
            AddOne(Handle, "handle", gm.GetItemNum("handle"));
            AddOne(HandlePro, "handlepro", gm.GetItemNum("handlepro"));
            AddOne(HandleMax, "handlemax", gm.GetItemNum("handlemax"));
            if (Weapons != null)
                foreach (GameObject w in Weapons)
                {
                    UIBagItem src = w != null ? w.GetComponent<UIBagItem>() : null;
                    if (src != null) AddOne(w, src.itemId, gm.GetItemNum(src.itemId));
                }
            foreach (KeyValuePair<string, UIBagItem> kv in _slotCache)
                if (kv.Value != null && !_activeSlotIds.Contains(kv.Key)) kv.Value.gameObject.SetActive(false);
            RefreshEmptySlots(_activeSlotIds.Count);
        }
        // 池化复用空槽框，保证物品栏始终维持固定列数与最少格数
        private void RefreshEmptySlots(int activeCount)
        {
            int cols = Mathf.Max(1, columnCount);
            int totalSlots = Mathf.Max(minSlotCount, ((activeCount + cols - 1) / cols) * cols);
            int neededEmpty = Mathf.Max(0, totalSlots - activeCount);
            while (_emptySlotPool.Count < neededEmpty)
            {
                GameObject slot = new GameObject("EmptySlot_" + _emptySlotPool.Count, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                slot.transform.SetParent(BackpackParent, false);
                UnityEngine.UI.Image img = slot.GetComponent<UnityEngine.UI.Image>();
                img.sprite = emptySlotSprite;
                img.type = UnityEngine.UI.Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = emptySlotPpu;
                img.color = emptySlotColor;
                img.raycastTarget = false;
                _emptySlotPool.Add(slot);
            }
            for (int i = 0; i < _emptySlotPool.Count; i++)
            {
                GameObject slot = _emptySlotPool[i];
                if (slot == null) continue;
                bool show = i < neededEmpty;
                if (slot.activeSelf != show) slot.SetActive(show);
                if (!show) continue;
                UnityEngine.UI.Image img = slot.GetComponent<UnityEngine.UI.Image>();
                if (img != null)
                {
                    img.sprite = emptySlotSprite;
                    img.pixelsPerUnitMultiplier = emptySlotPpu;
                    img.color = emptySlotColor;
                }
                slot.transform.SetAsLastSibling();
            }
        }
        private void AddOne(GameObject prefab, string id, int num)
        {
            if (prefab == null || string.IsNullOrEmpty(id) || num <= 0) return;
            _activeSlotIds.Add(id);
            if (!_slotCache.TryGetValue(id, out UIBagItem bagItem) || bagItem == null)
            {
                GameObject go = Instantiate(prefab, BackpackParent);
                bagItem = go.GetComponent<UIBagItem>();
                if (bagItem == null) { Destroy(go); return; }
                bagItem.itemMessage = itemMessage; bagItem.UIUseItem = useitemMenu; bagItem.backpack = this; bagItem.itemId = id;
                ItemConfig config = GameManager.Instance?.ItemConfigs?.GetById(id);
                if (config != null) { bagItem.itemName = config.displayName; bagItem.itemDescription = config.description; }
                _slotCache[id] = bagItem;
            }
            if (!bagItem.gameObject.activeSelf) bagItem.gameObject.SetActive(true);
            bagItem.transform.SetAsLastSibling();
            bagItem.itemcount(num);
        }
        private void UpdateWeaponSlot()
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
                slotItem.itemId = srcItem.itemId; slotItem.itemName = srcItem.itemName; slotItem.itemDescription = srcItem.itemDescription;
            }
            UnityEngine.UI.Image srcArt = ArtImage(prefab);
            UnityEngine.UI.Image slotArt = ArtImage(WeaponSlot);
            if (srcArt != null && slotArt != null) slotArt.sprite = srcArt.sprite;
        }
        private UnityEngine.UI.Image ArtImage(GameObject go)
        {
            UnityEngine.UI.Image rootImg = go.GetComponent<UnityEngine.UI.Image>();
            foreach (UnityEngine.UI.Image img in go.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                if (img != rootImg && img.sprite != null) return img;
            return null;
        }
        private GameObject WeaponPrefab(string id)
        {
            if (Weapons == null) return null;
            foreach (GameObject w in Weapons)
                if (w != null && w.GetComponent<UIBagItem>() is UIBagItem bi && bi.itemId == id) return w;
            return null;
        }
    }
}
