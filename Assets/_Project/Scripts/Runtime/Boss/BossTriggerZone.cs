using UnityEngine;

namespace Demo
{
    /// <summary>
    /// Boss 战斗区域触发器：玩家进入且未死亡时唤醒 Boss，离开时通知 Boss 丢失目标。
    /// </summary>
    public class BossTriggerZone : MonoBehaviour
    {
        public BossController boss;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            var player = collision.GetComponent<PlayerController>();
            if (player == null || player.IsDead) return;
            if (boss == null) return;
            boss.OnPlayerEnteredArena(collision.gameObject);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            if (boss == null) return;
            boss.OnPlayerExitedArena();
        }
    }
}
