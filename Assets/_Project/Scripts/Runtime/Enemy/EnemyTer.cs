using UnityEngine;

namespace Demo
{
    public class EnemyTer : MonoBehaviour
    {
        public EnemyController monster1;
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                // 玩家已死就不要再生成仇恨：尸体还躺在检测盒里时，怪物一转身盒子就会和尸体反复进出，
                // AI 在 Pursuit↔Move 之间来回抖，看起来像对着尸体发疯
                var p = collision.GetComponent<PlayerController>();
                if (p != null && p.IsDead) return;

                monster1.findplayer(collision.gameObject);
            }

        }
        public void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
               monster1.playerout();
            }
        }
    }
}
