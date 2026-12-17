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
        public const string ItemsConfigAddress = "Config/Items", EnemiesConfigAddress = "Config/Enemies", SaveFileName = "save.json";
        public static GameManager Instance;
        public PlayerController player;
        public ItemConfigRepository ItemConfigs { get; private set; }
        public EnemyConfigRepository EnemyConfigs { get; private set; }
        public InventoryModel Inventory { get; private set; }
        [SerializeField] private TextAsset itemsConfigJson;
        [SerializeField] private TextAsset enemiesConfigJson;
        private string savePath;
        private bool pendingLoad;
        private SaveData pendingSaveData;
        private AsyncOperationHandle<TextAsset> _itemsConfigHandle;
        private AsyncOperationHandle<TextAsset> _enemiesConfigHandle;
        private readonly HashSet<string> _completedMissions = new HashSet<string>();
        private readonly HashSet<string> _openedChests = new HashSet<string>();
        public string SaveFilePath => savePath;
        public bool HasSaveFile => JsonSaveSystem.Exists(savePath);
        public IReadOnlyCollection<string> CompletedMissions => _completedMissions;
        public IReadOnlyCollection<string> OpenedChests => _openedChests;
        public bool IsUsingAddressableConfigs =>
            _itemsConfigHandle.IsValid() && _itemsConfigHandle.Status == AsyncOperationStatus.Succeeded &&
            _enemiesConfigHandle.IsValid() && _enemiesConfigHandle.Status == AsyncOperationStatus.Succeeded;
        public bool Equipment { get => Inventory != null && Inventory.HasEquippedWeapon; set { if (!value) Inventory?.SetEquippedWeaponDirect(null); } }
        public string equippedId { get => Inventory != null ? Inventory.EquippedWeaponId : null; set => Inventory?.SetEquippedWeaponDirect(value); }
        public int GetItemNum(string id) => Inventory != null ? Inventory.GetCount(id) : 0;
        public void SetItemNum(string id, int num) => Inventory?.SetCount(id, num);
        public void AddItem(string id, int amount = 1) => Inventory?.AddItem(id, amount);
        public void MarkChestOpened(string chestId) { if (!string.IsNullOrEmpty(chestId)) _openedChests.Add(chestId); }
        public bool IsChestOpened(string chestId) => !string.IsNullOrEmpty(chestId) && _openedChests.Contains(chestId);
        public bool IsMissionCompleted(string missionName) => !string.IsNullOrEmpty(missionName) && _completedMissions.Contains(missionName);
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ItemConfigs = new ItemConfigRepository();
            EnemyConfigs = new EnemyConfigRepository();
            // 兜底：直接从关卡启动时，避免首帧 Start 早于 Addressables 异步回调读到空表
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
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            EventCenter.Unsubscribe<MissionCompletedEvent>(OnMissionCompleted);
            ReleaseConfigHandles();
            Instance = null;
        }
        // Addressables 逻辑地址异步加载，句柄必须在 OnDestroy 成对 Release
        private IEnumerator LoadConfigsViaAddressablesRoutine()
        {
            _itemsConfigHandle = Addressables.LoadAssetAsync<TextAsset>(ItemsConfigAddress);
            yield return _itemsConfigHandle;
            if (_itemsConfigHandle.Status == AsyncOperationStatus.Succeeded) ItemConfigs.LoadFromTextAsset(_itemsConfigHandle.Result);
            _enemiesConfigHandle = Addressables.LoadAssetAsync<TextAsset>(EnemiesConfigAddress);
            yield return _enemiesConfigHandle;
            if (_enemiesConfigHandle.Status == AsyncOperationStatus.Succeeded) EnemyConfigs.LoadFromTextAsset(_enemiesConfigHandle.Result);
        }
        private void ReleaseConfigHandles()
        {
            if (_itemsConfigHandle.IsValid()) Addressables.Release(_itemsConfigHandle);
            if (_enemiesConfigHandle.IsValid()) Addressables.Release(_enemiesConfigHandle);
        }
        private void OnMissionCompleted(MissionCompletedEvent evt)
        {
            if (!string.IsNullOrEmpty(evt.MissionName)) _completedMissions.Add(evt.MissionName);
        }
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
            if (pendingLoad && player != null) { pendingLoad = false; StartCoroutine(ApplySaveNextFrame()); }
        }
        private IEnumerator ApplySaveNextFrame()
        {
            // 等 1 帧让新场景内组件的 Awake / Start 先跑完，再覆盖还原存档状态
            yield return null;
            if (pendingSaveData != null) { SaveData data = pendingSaveData; pendingSaveData = null; ApplySave(data); }
            else if (JsonSaveSystem.TryLoad(savePath, out SaveData diskData)) ApplySave(diskData);
        }
        private void FindPlayer() => player = FindFirstObjectByType<PlayerController>();
        public bool SaveGame()
        {
            if (player == null) FindPlayer();
            if (player == null) { Debug.LogWarning("[GameManager] 当前场景没有 PlayerController，无法保存存档。"); return false; }
            CaptureActiveSceneProgress();
            SaveData data = new SaveData
            {
                version = SaveData.CurrentVersion,
                savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                hp = player.HPnow,
                baseAttack = player.BaseAttack,
                equippedWeaponId = equippedId ?? string.Empty,
                posX = player.transform.position.x,
                posY = player.transform.position.y,
                bgmVolume = SoundManager.instance != null && SoundManager.instance.BGM != null ? SoundManager.instance.BGM.volume : 1f,
                sfxVolume = SoundManager.instance != null && SoundManager.instance.SFX != null ? SoundManager.instance.SFX.volume : 1f
            };
            Inventory?.ExportItems(data.items);
            data.completedMissions.AddRange(_completedMissions);
            data.openedChests.AddRange(_openedChests);
            bool ok = JsonSaveSystem.SaveAtomic(savePath, data);
            if (ok) Debug.Log($"[GameManager] 存档保存成功：{savePath}");
            return ok;
        }
        public bool LoadGame()
        {
            if (!JsonSaveSystem.TryLoad(savePath, out SaveData data))
            {
                Debug.LogWarning($"[GameManager] 未找到有效存档文件：{savePath}");
                return false;
            }
            if (data.version > SaveData.CurrentVersion)
                Debug.LogWarning($"[GameManager] 存档版本 ({data.version}) 高于当前客户端支持版本 ({SaveData.CurrentVersion})，尝试兼容读取。");
            FindPlayer();
            if (player == null) { pendingSaveData = data; pendingLoad = true; return true; }
            ApplySave(data);
            return true;
        }
        private void CaptureActiveSceneProgress()
        {
            Box[] boxes = FindObjectsByType<Box>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Box box in boxes) if (box != null && box.Isopen) MarkChestOpened(box.ChestId);
            Mission mission = FindFirstObjectByType<Mission>(FindObjectsInactive.Include);
            if (mission != null) mission.CollectCompletedMissions(_completedMissions);
        }
        private void ApplySave(SaveData data)
        {
            if (data == null) return;
            if (player == null) FindPlayer();
            if (player == null) return;
            RedDotSystem.ResetAllCounts();
            ResetSet(_completedMissions, data.completedMissions);
            ResetSet(_openedChests, data.openedChests);
            player.disequeip();
            if (data.baseAttack > 0f) player.attackDamage = data.baseAttack;
            player.HPnow = Mathf.Clamp(data.hp, 0f, player.HPmax);
            if (player.Slider != null) player.Slider.value = player.HPnow / player.HPmax;
            player.transform.position = new Vector3(data.posX, data.posY, player.transform.position.z);
            if (player.rb != null) player.rb.linearVelocity = Vector2.zero;
            if (!player.IsDead) player.ChangeState(PlayerState.Idle);
            Inventory?.LoadSnapshot(data.items, data.equippedWeaponId);
            if (!string.IsNullOrEmpty(data.equippedWeaponId)) player.Equip(data.equippedWeaponId);
            if (SoundManager.instance != null) SoundManager.instance.SetVolume(Mathf.Clamp01(data.bgmVolume), Mathf.Clamp01(data.sfxVolume));
            foreach (Box box in FindObjectsByType<Box>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (box != null) box.RestoreOpenedState(IsChestOpened(box.ChestId));
            Mission mission = FindFirstObjectByType<Mission>(FindObjectsInactive.Include);
            if (mission != null) mission.RestoreCompletedMissions(_completedMissions);
        }
        private static void ResetSet(HashSet<string> target, List<string> source)
        {
            target.Clear();
            if (source == null) return;
            foreach (string value in source) if (!string.IsNullOrEmpty(value)) target.Add(value);
        }
    }
}
