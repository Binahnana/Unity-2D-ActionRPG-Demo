using UnityEngine;
using Demo.Core;
namespace Demo
{
    public class NPC : MonoBehaviour
    {
        public GameObject text;
        public GameObject Talk;
        public string missionName = "主线任务一";
        private bool playerInRange;
        private NPCTalk npcTalk;
        private void OnEnable()
        {
            if (Talk != null && npcTalk == null) npcTalk = Talk.GetComponent<NPCTalk>();
            if (npcTalk != null) npcTalk.OnTalkFinished += HandleTalkFinished;
        }
        private void OnDisable()
        {
            if (npcTalk != null) npcTalk.OnTalkFinished -= HandleTalkFinished;
        }
        private void HandleTalkFinished()
        {
            if (playerInRange && text != null) text.SetActive(true);
        }
        private void Update()
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E)) TalkToNPC();
        }
        // 按 E：藏提示、开对话面板并从第一句开始、完成任务
        public void TalkToNPC()
        {
            if (text != null) text.SetActive(false);
            if (Talk != null)
            {
                Talk.SetActive(true);
                if (npcTalk == null) npcTalk = Talk.GetComponent<NPCTalk>();
                if (npcTalk != null) npcTalk.StartFromFirst();
            }
            CompleteMission();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player")) playerInRange = true;
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            playerInRange = false;
            if (text != null) text.SetActive(true);
            if (Talk != null) Talk.SetActive(false);
        }
        private void CompleteMission()
        {
            if (!string.IsNullOrEmpty(missionName)) EventCenter.Publish(new MissionCompletedEvent(missionName));
        }
    }
}
