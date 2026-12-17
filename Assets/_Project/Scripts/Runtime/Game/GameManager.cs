using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Demo.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace Demo
{
    public class GameManager : MonoBehaviour
    {
        public const string ItemsConfigAddress = "Config/Items";
        public const string EnemiesConfigAddress = "Config/Enemies";
        public const string SaveFileName = "save.json";

        public static GameManager Instance;
        public PlayerController player;

        public ItemConfigRepository ItemConfigs { get; private set; }
        public EnemyConfigRepository EnemyConfigs { get; private set; }
        public InventoryModel Inventory { get; private set; }

        [Header("离线兜底引用（Addressables 加载接管前的开发期备份）")]
        [SerializeField] private TextAsset itemsConfigJson;
        [SerializeField] private TextAsset enemiesConfigJson;

        private string savePath;
        private bool pendingLoad;
        private SaveData pendingSaveData;

        // Addressables 异步加载句柄：必须在 OnDestroy 中成对 Release，否则引用计数不归零会导致内存泄漏！
        private AsyncOperationHandle<TextAsset> _itemsConfigHandle;
        private AsyncOperationHandle<TextAsset> _enemiesConfigHandle;

        // 关卡世界与任务进度账本（跨场景常驻保存）
        private readonly HashSet<string> _completedMissions = new HashSet<string>();
        private readonly HashSet<string> _openedChests = new HashSet<string>();

        public string SaveFilePath => savePath;
        public bool HasSaveFile => JsonSaveSystem.Exists(savePath);
        public IReadOnlyCollection<string> CompletedMissions => _completedMissions;
        public IReadOnlyCollection<string> OpenedChests => _openedChests;

        /// <summary>
        /// 供验收与调试查看：两份配置表是否均已通过 Addressables 异步句柄加载成功。
        /// </summary>
        public bool IsUsingAddressableConfigs =>
            _itemsConfigHandle.IsValid() && _itemsConfigHandle.Status == AsyncOperationStatus.Succeeded &&
            _enemiesConfigHandle.IsValid() && _enemiesConfigHandle.Status == AsyncOperationStatus.Succeeded;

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

        public void AddItem(string id, int amount = 1)
        {
            Inventory?.AddItem(id, amount);
        }

        public void MarkChestOpened(string chestId)
        {
            if (!string.IsNullOrEmpty(chestId))
            {
                _openedChests.Add(chestId);
            }
        }

        public bool IsChestOpened(string chestId)
        {
            return !string.IsNullOrEmpty(chestId) && _openedChests.Contains(chestId);
        }

        public bool IsMissionCompleted(string missionName)
        {
            return !string.IsNullOrEmpty(missionName) && _completedMissions.Contains(missionName);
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
            EnemyConfigs = new EnemyConfigRepository();

            // 开发期兜底：防止直接从关卡场景启动时第 1 帧怪物 Start() 早于异步回调读到空表
            if (itemsConfigJson != null) ItemConfigs.LoadFromTextAsset(itemsConfigJson);
            if (enemiesConfigJson != null) EnemyConfigs.LoadFromTextAsset(enemiesConfigJson);

            Inventory = new InventoryModel(ItemConfigs);
            ResetStarterInventory();

            savePath = Path.Combine(Application.persistentDataPath, SaveFileName);
            SceneManager.sceneLoaded += OnSceneLoaded;
            EventCenter.Subscribe<MissionCompletedEvent>(OnMissionCompleted);

            FindPlayer();
            StartCoroutine(LoadConfigsViaAddressablesRoutine());
        }

        private void OnDestroy()
        {
            // 重要：SampleScene 里的重复 GameManager 在 Awake 被 Destroy 时不能误注销真正单例的事件和句柄！
            if (Instance != this) return;

            SceneManager.sceneLoaded -= OnSceneLoaded;
            EventCenter.Unsubscribe<MissionCompletedEvent>(OnMissionCompleted);
            ReleaseConfigHandles();
            Instance = null;
        }

        /// <summary>
        /// 通过 Addressables 逻辑地址异步加载 Items.json 与 Enemies.json（留给你亲手完成！）。
        /// </summary>
        private IEnumerator LoadConfigsViaAddressablesRoutine()
        {
  
            _itemsConfigHandle = Addressables.LoadAssetAsync<TextAsset>(ItemsConfigAddress);
            yield return _itemsConfigHandle;
            if(_itemsConfigHandle.Status == AsyncOperationStatus.Succeeded) ItemConfigs.LoadFromTextAsset(_itemsConfigHandle.Result);
            _enemiesConfigHandle = Addressables.LoadAssetAsync<TextAsset>(EnemiesConfigAddress);
            yield return _enemiesConfigHandle;
           if( _enemiesConfigHandle.Status == AsyncOperationStatus.Succeeded) EnemyConfigs.LoadFromTextAsset(_enemiesConfigHandle.Result);
            yield break;
        }

        /// <summary>
        /// 释放 Addressables 异步句柄，让底层 AssetBundle 引用计数正确归零（留给你亲手完成！）。
        /// </summary>
        private void ReleaseConfigHandles()
        {
            if (_itemsConfigHandle.IsValid()) Addressables.Release(_itemsConfigHandle);
            if (_enemiesConfigHandle.IsValid()) Addressables.Release(_enemiesConfigHandle);
        }

        private void OnMissionCompleted(MissionCompletedEvent evt)
        {
            if (!string.IsNullOrEmpty(evt.MissionName))
            {
                _completedMissions.Add(evt.MissionName);
            }
        }

        /// <summary>
        /// 从主菜单点击“开始新游戏”时调用：清空上局残留的任务、宝箱、红点与背包数据，重置为开局初始物资。
        /// </summary>
        public void ResetForNewGame()
        {
            pendingLoad = false;
            pendingSaveData = null;
            _completedMissions.Clear();
            _openedChests.Clear();
            ResetStarterInventory();
            RedDotSystem.ResetAllCounts();
        }

        private void ResetStarterInventory()
        {
            if (Inventory == null) return;
            Inventory.Clear();
            Inventory.SetCount("handle", 3);
            Inventory.SetCount("handlepro", 1);
            Inventory.SetCount("handlemax", 1);
            Inventory.SetCount("sword", 1);
            Inventory.SetCount("firesword", 1);
            Inventory.SetCount("holysword", 1);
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

        private IEnumerator ApplySaveNextFrame()
        {
            // 等 1 帧让新场景内所有组件的 Awake / Start 先跑完（如怪物、UI、宝箱初始化），再覆盖还原存档状态
            yield return null;
            if (pendingSaveData != null)
            {
                SaveData data = pendingSaveData;
                pendingSaveData = null;
                ApplySave(data);
            }
            else if (JsonSaveSystem.TryLoad(savePath, out SaveData diskData))
            {
                ApplySave(diskData);
            }
        }

        private void FindPlayer()
        {
            player = FindFirstObjectByType<PlayerController>();
        }

        /// <summary>
        /// 组装当前全量游戏状态并通过原子写入落盘到 save.json。
        /// </summary>
        public bool SaveGame()
        {
            if (player == null) FindPlayer();
            if (player == null)
            {
                Debug.LogWarning("[GameManager] 当前场景没有 PlayerController，无法保存存档。");
                return false;
            }

            CaptureActiveSceneProgress();

            SaveData data = new SaveData
            {
                version = SaveData.CurrentVersion,
                savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                hp = player.HPnow,
                baseAttack = player.BaseAttack,
                equippedWeaponId = string.IsNullOrEmpty(equippedId) ? string.Empty : equippedId,
                posX = player.transform.position.x,
                posY = player.transform.position.y,
                bgmVolume = SoundManager.instance != null && SoundManager.instance.BGM != null
                    ? SoundManager.instance.BGM.volume
                    : 1f,
                sfxVolume = SoundManager.instance != null && SoundManager.instance.SFX != null
                    ? SoundManager.instance.SFX.volume
                    : 1f
            };

            Inventory?.ExportItems(data.items);
            data.completedMissions.AddRange(_completedMissions);
            data.openedChests.AddRange(_openedChests);

            bool ok = JsonSaveSystem.SaveAtomic(savePath, data);
            if (ok)
            {
                Debug.Log($"[GameManager] 存档保存成功：{savePath}");
            }
            return ok;
        }

        /// <summary>
        /// 读取 save.json（主档损坏时自动回退 .bak）；若当前在主菜单场景，则标记跨场景切入关卡后自动还原。
        /// </summary>
        public bool LoadGame()
        {
            if (!JsonSaveSystem.TryLoad(savePath, out SaveData data))
            {
                Debug.LogWarning($"[GameManager] 未找到有效存档文件：{savePath}");
                return false;
            }

            if (data.version > SaveData.CurrentVersion)
            {
                Debug.LogWarning($"[GameManager] 存档版本 ({data.version}) 高于当前客户端支持版本 ({SaveData.CurrentVersion})，尝试兼容读取。");
            }

            FindPlayer();
            if (player == null)
            {
                pendingSaveData = data;
                pendingLoad = true;
                return true;
            }

            ApplySave(data);
            return true;
        }

        private void CaptureActiveSceneProgress()
        {
            Box[] boxes = FindObjectsByType<Box>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < boxes.Length; i++)
            {
                if (boxes[i] != null && boxes[i].Isopen)
                {
                    MarkChestOpened(boxes[i].ChestId);
                }
            }

            Mission mission = FindFirstObjectByType<Mission>(FindObjectsInactive.Include);
            if (mission != null)
            {
                mission.CollectCompletedMissions(_completedMissions);
            }
        }

        private void ApplySave(SaveData data)
        {
            if (data == null) return;
            if (player == null) FindPlayer();
            if (player == null) return;

            RedDotSystem.ResetAllCounts();

            // 1. 同步任务与宝箱账本
            _completedMissions.Clear();
            if (data.completedMissions != null)
            {
                for (int i = 0; i < data.completedMissions.Count; i++)
                {
                    if (!string.IsNullOrEmpty(data.completedMissions[i]))
                        _completedMissions.Add(data.completedMissions[i]);
                }
            }

            _openedChests.Clear();
            if (data.openedChests != null)
            {
                for (int i = 0; i < data.openedChests.Count; i++)
                {
                    if (!string.IsNullOrEmpty(data.openedChests[i]))
                        _openedChests.Add(data.openedChests[i]);
                }
            }

            // 2. 先卸下旧装备加成，还原裸属性、血量与坐标
            player.disequeip();
            if (data.baseAttack > 0f)
            {
                player.attackDamage = data.baseAttack;
            }

            player.HPnow = Mathf.Clamp(data.hp, 0f, player.HPmax);
            if (player.Slider != null)
            {
                player.Slider.value = player.HPnow / player.HPmax;
            }

            player.transform.position = new Vector3(data.posX, data.posY, player.transform.position.z);
            if (player.rb != null)
            {
                player.rb.linearVelocity = Vector2.zero;
            }
            if (!player.IsDead)
            {
                player.ChangeState(PlayerState.Idle);
            }

            // 3. 一次性还原背包物品与装备记录（delta=0 不误触背包红点），再把武器攻击力加回玩家身上
            Inventory?.LoadSnapshot(data.items, data.equippedWeaponId);
            if (!string.IsNullOrEmpty(data.equippedWeaponId))
            {
                player.Equip(data.equippedWeaponId);
            }

            // 4. 还原音频音量
            if (SoundManager.instance != null)
            {
                SoundManager.instance.SetVolume(Mathf.Clamp01(data.bgmVolume), Mathf.Clamp01(data.sfxVolume));
            }

            // 5. 同步当前场景内宝箱开关贴图与任务列表完成状态
            Box[] boxes = FindObjectsByType<Box>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < boxes.Length; i++)
            {
                if (boxes[i] != null)
                {
                    boxes[i].RestoreOpenedState(IsChestOpened(boxes[i].ChestId));
                }
            }

            Mission mission = FindFirstObjectByType<Mission>(FindObjectsInactive.Include);
            if (mission != null)
            {
                mission.RestoreCompletedMissions(_completedMissions);
            }
        }
    }
}
