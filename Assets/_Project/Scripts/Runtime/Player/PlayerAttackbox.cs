using System.Collections.Generic;
using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class PlayerAttackbox : MonoBehaviour, IPoolable
    {
        public float destroyTime = 0.5f;
        public float damage = 30f;
        public bool Isdestroy = true;
        public GameObject attacker;
        public AudioClip hitSound;
        private bool hitSoundPlayed;
        private Collider2D col;
        private float _elalsed;
        private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();
        private void Awake() => col = GetComponent<Collider2D>();
        private void Update()
        {
            if (!Isdestroy) return;
            _elalsed += Time.deltaTime;
            if (_elalsed >= destroyTime) GameObjectPool.Release(gameObject);
        }
        public void OnSpawnFromPool()
        {
            if (col == null) col = GetComponent<Collider2D>();
            if (col == null) return;
            col.enabled = true; _elalsed = 0f; hitSoundPlayed = false; hitTargets.Clear();
        }
        public void OnReturnToPool() { _elalsed = 0f; hitSoundPlayed = false; hitTargets.Clear(); attacker = null; }
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("enemy")) return;
            IDamageable target = collision.GetComponent<IDamageable>();
            if (target == null || target.IsDead || !hitTargets.Add(target)) return;
            if (!hitSoundPlayed && hitSound != null && SoundManager.instance != null) { SoundManager.instance.PlaySFX(hitSound, 1f, 0.93f, 1.08f); hitSoundPlayed = true; }
            target.TakeDamage(damage, attacker);
        }
    }
}
