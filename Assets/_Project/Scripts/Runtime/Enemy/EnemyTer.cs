using UnityEngine;
namespace Demo
{
    public class EnemyTer : MonoBehaviour
    {
        public EnemyController monster1;
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            PlayerController p = collision.GetComponent<PlayerController>();
            if (p != null && p.IsDead) return; // 尸体反复进出会引发追击/巡逻抖动
            monster1.findplayer(collision.gameObject);
        }
        public void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player")) monster1.playerout();
        }
    }
}
