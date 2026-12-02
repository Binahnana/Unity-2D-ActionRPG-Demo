using UnityEngine;

namespace Demo
{
    public class Box : MonoBehaviour
    {
        public Sprite open;
        public SpriteRenderer SpriteRenderer;
        public GameObject[] items;
        public string missionName = "主线任务二";   // 开箱后要完成的任务名

        public bool Isopen = false;
        public bool PlayerEnter = false;

        private int inside;   

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            inside++;
            PlayerEnter = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            inside--;
            if (inside <= 0) { inside = 0; PlayerEnter = false; }
        }

        private void Update()
        {
            if (PlayerEnter && !Isopen && Input.GetKeyDown(KeyCode.E)) Open();
        }

        public void Open()
        {
            if (Isopen) return;
            Isopen = true;

            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                    if (items[i] != null) Instantiate(items[i], transform.position, Quaternion.identity);
            }

            if (SpriteRenderer != null && open != null) SpriteRenderer.sprite = open;

            CompleteMission();
        }

        // 找到同名任务，标记完成
        private void CompleteMission()
        {
            if (string.IsNullOrEmpty(missionName)) return;

            foreach (MissionStart ms in FindObjectsByType<MissionStart>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (ms.MissionName == missionName) ms.SetFinished(true);
        }
    }
}
