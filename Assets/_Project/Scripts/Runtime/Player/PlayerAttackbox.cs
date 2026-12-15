using System.Collections.Generic;
using Demo.Core;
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

        // 同一次挥刀的判定盒对同一个目标只结算一次伤害
        private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

        void Start()
        {

            GetComponent<Collider2D>().enabled = true;
            if(Isdestroy)
            {
                Destroy(gameObject, destroyTime);
            }

        }


        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("enemy")) return;

            IDamageable target = collision.GetComponent<IDamageable>();
            if (target == null || target.IsDead) return;
            if (!hitTargets.Add(target)) return;

            if (!hitSoundPlayed && hitSound != null && SoundManager.instance != null)
            {
                SoundManager.instance.PlaySFX(hitSound, 1f, 0.93f, 1.08f);
                hitSoundPlayed = true;
            }
            target.TakeDamage(damage, attacker);   // 带上凶手：敌人会转身并把玩家登记成目标
        }
    }
}
