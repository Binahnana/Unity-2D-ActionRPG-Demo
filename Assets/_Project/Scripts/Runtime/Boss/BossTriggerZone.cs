using UnityEngine;

namespace Demo
{
    /// <summary>
    /// Boss 战斗区域触发器：玩家进入且未死亡时唤醒 Boss，离开时通知 Boss 丢失目标。
    /// </summary>
    public class BossTriggerZone : MonoBehaviour
    {
        public BossController boss;

        void Awake()
        {
            // 兜底：Inspector 漏拖引用时，自动从父级查找 BossController
            if (boss == null) boss = GetComponentInParent<BossController>();
        }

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

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            if (boss == null || boss.IsDead) return;

            // 兜底：玩家已在区域内，但 Boss 未锁定目标或仍处于 Idle 时，补触发一次进入逻辑
            // （处理玩家在区域内复活 / 开局即在范围内 / 切换状态边缘等情况）
            if (boss.PlayerTarget == null || boss.currentState == BossState.Idle)
            {
                var player = collision.GetComponent<PlayerController>();
                if (player == null || player.IsDead) return;
                boss.OnPlayerEnteredArena(collision.gameObject);
            }
        }
    }
}
