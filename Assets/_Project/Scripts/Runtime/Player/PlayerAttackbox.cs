using UnityEngine;

namespace Demo
{
    public class PlayerAttackbox : MonoBehaviour
    {
       public float destroyTime = 0.5f;
        // 这里的 damage 只是默认值：玩家出招时会被 player.attackDamage 覆盖（要统一调伤害，去 Player 组件上改）
        public float damage = 30f;
        public bool Isdestroy = true;

        public GameObject attacker;
        public AudioClip hitSound;
        private bool hitSoundPlayed;
        void Start()
        {

            GetComponent<Collider2D>().enabled = true;
            if(Isdestroy)
            {
                Destroy(gameObject, destroyTime);
            }

        }


        void Update()
        {

        }
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("enemy"))
            {
                EnemyController monster = collision.GetComponent<EnemyController>();
                if (monster == null) return;      
                if (!hitSoundPlayed && hitSound != null && SoundManager.instance != null)
                {
                    SoundManager.instance.PlaySFX(hitSound, 1f, 0.93f, 1.08f);
                    hitSoundPlayed = true;
                }
                monster.TakeDamage(damage, attacker);   // 带上凶手：怪会转身并把玩家登记成目标
            }
        }
    }
}
