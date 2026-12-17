using UnityEngine;
using Demo.Core;
namespace Demo
{
    public class Box : MonoBehaviour
    {
        public Sprite open;
        public SpriteRenderer SpriteRenderer;
        public GameObject[] items;
        public string missionName = "主线任务二";
        public bool Isopen = false;
        public bool PlayerEnter = false;
        [SerializeField] private string chestId;
        private Sprite _closedSprite;
        private int inside;
        public string ChestId => string.IsNullOrEmpty(chestId) ? gameObject.name : chestId;
        private void Awake()
        {
            if (SpriteRenderer == null) SpriteRenderer = GetComponent<SpriteRenderer>();
            if (SpriteRenderer != null) _closedSprite = SpriteRenderer.sprite;
        }
        private void OnTriggerEnter2D(Collider2D other) { if (!other.CompareTag("Player")) return; inside++; PlayerEnter = true; }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (--inside <= 0) { inside = 0; PlayerEnter = false; }
        }
        private void Update() { if (PlayerEnter && !Isopen && Input.GetKeyDown(KeyCode.E)) Open(); }
        public void Open()
        {
            if (Isopen) return;
            Isopen = true;
            if (GameManager.Instance != null) GameManager.Instance.MarkChestOpened(ChestId);
            if (items != null) for (int i = 0; i < items.Length; i++) if (items[i] != null) GameObjectPool.Get(items[i], transform.position, Quaternion.identity);
            if (SpriteRenderer != null && open != null) SpriteRenderer.sprite = open;
            CompleteMission();
        }
        public void RestoreOpenedState(bool opened)
        {
            Isopen = opened;
            if (SpriteRenderer == null) return;
            if (opened && open != null) SpriteRenderer.sprite = open;
            else if (!opened && _closedSprite != null) SpriteRenderer.sprite = _closedSprite;
        }
        private void CompleteMission() { if (!string.IsNullOrEmpty(missionName)) EventCenter.Publish(new MissionCompletedEvent(missionName)); }
    }
}
