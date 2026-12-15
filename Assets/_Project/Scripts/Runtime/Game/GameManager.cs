using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Demo
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public PlayerController player;
        public ItemConfigRepository ItemConfigs { get; private set; }
        public EnemyConfigRepository EnemyConfigs { get; private set; }
        public InventoryModel Inventory { get; private set; }
        private bool pendingLoad;

        private string savePath;
        [SerializeField] private TextAsset itemsConfigJson;
        [SerializeField] private TextAsset enemiesConfigJson;
        public bool Equipment
        {
            get => Inventory != null && Inventory.HasEquippedWeapon;
            set { if (!value) Inventory?.SetEquippedWeaponDirect(null); }
        }
        public string equippedId
        {
            get => Inventory != null ? Inventory.EquippedWeaponId : null;
            set => Inventory?.SetEquippedWeaponDirect(value);
        }


       

        public int GetItemNum(string id)
        {
            return Inventory != null ? Inventory.GetCount(id) : 0;
        }

        public void SetItemNum(string id, int num)
        {
            Inventory?.SetCount(id, num);
        }
        public void AddItem(string id ,int amount = 1)
        {
            Inventory?.AddItem(id, amount);
        }


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);   
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ItemConfigs = new ItemConfigRepository();
            ItemConfigs.LoadFromTextAsset(itemsConfigJson);
            EnemyConfigs = new EnemyConfigRepository();
            EnemyConfigs.LoadFromTextAsset(enemiesConfigJson);
            Inventory = new InventoryModel(ItemConfigs);

            
            Inventory.SetCount("handle", 3);
            Inventory.SetCount("handlepro", 1);
            Inventory.SetCount("handlemax", 1);
            Inventory.SetCount("sword", 1);
            Inventory.SetCount("firesword", 1);
            Inventory.SetCount("holysword", 1);

            savePath = Path.Combine(Application.persistentDataPath, "Demo.txt");
            SceneManager.sceneLoaded += OnSceneLoaded;
            FindPlayer();
        }


        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            FindPlayer();


            if (pendingLoad && player != null)
            {
                pendingLoad = false;
                StartCoroutine(ApplySaveNextFrame());
            }
        }


        private System.Collections.IEnumerator ApplySaveNextFrame()
        {
            yield return null;
            ApplySave();
        }

        private void FindPlayer()
        {
            player = FindFirstObjectByType<PlayerController>();

        }


        public void SaveGame()
        {
            if (player == null) { Debug.LogWarning("没有 player，无法保存"); return; }

            List<string> lines = new List<string>
            {
                "hp=" + player.HPnow,
                "atk=" + player.BaseAttack,                     // 存裸攻击，武器加成靠 equip= 那一行还原
                "equip=" + (string.IsNullOrEmpty(equippedId) ? "" : equippedId),
                "posX=" + player.transform.position.x,
                "posY=" + player.transform.position.y,
            };

            // 遍历 JSON 配置表里的所有物品，自动全部存档
            if (ItemConfigs != null)
            {
                foreach (ItemConfig item in ItemConfigs.AllItems)
                    lines.Add("item_" + item.id + "=" + GetItemNum(item.id));
            }

            File.WriteAllLines(savePath, lines);
        }

        public void LoadGame()
        {
            if (!File.Exists(savePath)) { return; }

            if (player == null)
            {
                pendingLoad = true;
                return;
            }

            ApplySave();
        }

        private void ApplySave()
        {
            // 先清掉当前装备状态：加成要从裸数值重新加一遍，不能让它叠在旧状态上
            player.disequeip();
            Equipment = false;
            equippedId = null;

            float posX = player.transform.position.x, posY = player.transform.position.y;
            string equipId = null;

            foreach (string line in File.ReadAllLines(savePath))
            {
                string[] kv = line.Split('=');
                if (kv.Length != 2) continue;

                string key = kv[0].Trim();
                string val = kv[1].Trim();

                if (key == "hp" && float.TryParse(val, out float hp))
                {
                    player.HPnow = Mathf.Clamp(hp, 0f, player.HPmax);
                    if (player.Slider != null) player.Slider.value = player.HPnow / player.HPmax;   
                }
                else if (key == "atk" && float.TryParse(val, out float atk))
                {
                    player.attackDamage = atk;
                }
                else if (key == "equip")
                {
                    equipId = string.IsNullOrEmpty(val) ? null : val;
                }
                else if (key == "posX" && float.TryParse(val, out float px))
                {
                    posX = px;
                }
                else if (key == "posY" && float.TryParse(val, out float py))
                {
                    posY = py;
                }
                else if (key.StartsWith("item_") && int.TryParse(val, out int num))
                {
                    SetItemNum(key.Substring(5), num);       // "item_sword=1" → sword = 1
                }
            }

            player.transform.position = new Vector3(posX, posY, player.transform.position.z);
            if (player.rb != null) player.rb.linearVelocity = Vector2.zero;

            // 还原装备：只把攻击力加回去。
            // 存档里的 item_xxx 本来就是"背包里的数量"（身上那把不算），所以这里不能再动数量
            if (!string.IsNullOrEmpty(equipId))
            {
                player.Equip(equipId);
                Equipment = true;
                equippedId = equipId;
            }
        }

    }
}
