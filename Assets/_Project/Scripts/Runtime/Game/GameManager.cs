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

        private string savePath;
        public int HandleNum = 3;
        public int handleProNum = 0;     
        public int handleMaxNum = 0;
        public int swordNum = 1;
        public int fireswordNum = 1;
        public int holyswordNum = 1;       // 勇者圣剑
        public bool Equipment = false;
        public string equippedId;          // 身上装备的武器 id，空 = 没装备


        private bool pendingLoad;

        public int GetItemNum(string id)
        {
            switch (id)
            {
                case "handle":    return HandleNum;
                case "handlepro": return handleProNum;
                case "handlemax": return handleMaxNum;
                case "sword":     return swordNum;
                case "firesword":return fireswordNum;
                case "holysword": return holyswordNum;
                default:          return 0;          // 不认识的 id 别默认给药剂数量
            }
        }

        public void SetItemNum(string id, int num)
        {
            if (num < 0) num = 0;
            switch (id)
            {
                case "handle":    HandleNum = num;    break;
                case "handlepro": handleProNum = num; break;
                case "handlemax": handleMaxNum = num; break;
                case "sword":     swordNum = num;     break;
                case "firesword":  fireswordNum = num;break;
                case "holysword":  holyswordNum = num; break;
            }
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


        // 所有会被存档的物品 id；加新物品在这里加一个就行
        private static readonly string[] ItemIds = { "handle", "handlepro", "handlemax", "sword", "firesword", "holysword" };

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

            // 数量直接取 GameManager 自己记的：背包关着的时候格子并不存在，翻 UI 会存不到
            foreach (string id in ItemIds)
                lines.Add("item_" + id + "=" + GetItemNum(id));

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
