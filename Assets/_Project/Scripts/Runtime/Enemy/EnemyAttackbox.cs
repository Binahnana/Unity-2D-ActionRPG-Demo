using UnityEngine;

namespace Demo
{
    public class EnemyAttackbox : MonoBehaviour
    {
        public float destroyTime = 0.5f;
        public float damage = 20f;
        public bool Isdestroy = true;
        public GameObject attacker;                 // 生成这个盒子的怪，格挡反击要找到它




        void Start()
        {

            GetComponent<Collider2D>().enabled = true;
            if (Isdestroy)
            {
                Destroy(gameObject, destroyTime);
            }   
        }


        void Update()
        {

        }
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerController player = collision.GetComponent<PlayerController>();
                player.TakeDamage(damage, attacker);   // 带上凶手：玩家格挡时知道该反击谁
            }
        }
    }
}
