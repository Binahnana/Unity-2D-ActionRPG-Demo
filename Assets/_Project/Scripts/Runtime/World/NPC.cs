using UnityEngine;

namespace Demo
{
    public class NPC : MonoBehaviour
    {
        public GameObject text;
        public GameObject Talk;
        public string missionName = "主线任务一";  

        private bool playerInRange = false;

        void Update()
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E)) TalkToNPC();
        }

        // 按 E：藏提示、开对话面板、从第一句开始、完成任务
        public void TalkToNPC()
        {
            if (text != null) text.SetActive(false);

            if (Talk != null)
            {
                Talk.SetActive(true);
                NPCTalk talk = Talk.GetComponent<NPCTalk>();
                if (talk != null) talk.StartFromFirst();
            }

            CompleteMission();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {

            if (collision.CompareTag("Player"))
            {
                playerInRange = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                playerInRange = false;
                if (text != null) text.SetActive(true);
                if (Talk != null) Talk.SetActive(false);
            }
        }


        private void CompleteMission()
        {
            if (string.IsNullOrEmpty(missionName)) return;

            foreach (MissionStart ms in FindObjectsByType<MissionStart>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (ms.MissionName == missionName) ms.SetFinished(true);
        }
    }
}
