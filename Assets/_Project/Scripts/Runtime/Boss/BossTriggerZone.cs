using UnityEngine;
namespace Demo
{
    // Boss 战斗区域触发器：进入唤醒/退出丢失目标
    public class BossTriggerZone : MonoBehaviour
    {
        public BossController boss;
        private void Awake()
        {
            if (boss == null) boss = GetComponentInParent<BossController>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player") || boss == null) return;
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null && !player.IsDead) boss.OnPlayerEnteredArena(collision.gameObject);
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") && boss != null) boss.OnPlayerExitedArena();
        }
        private void OnTriggerStay2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player") || boss == null || boss.IsDead) return;
            if (boss.PlayerTarget != null && boss.currentState != BossState.Idle) return;
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null && !player.IsDead) boss.OnPlayerEnteredArena(collision.gameObject);
        }
    }
}
