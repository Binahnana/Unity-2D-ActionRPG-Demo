using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class EnemyAttackbox : MonoBehaviour, IPoolable
    {
        public float destroyTime = 0.5f;
        public float damage = 20f;
        public bool Isdestroy = true;
        public GameObject attacker;
        private Collider2D col;
        private float _elapsed;
        private void Awake() => col = GetComponent<Collider2D>();
        public void OnSpawnFromPool()
        {
            if (col == null) col = GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            _elapsed = 0f;
        }
        public void OnReturnToPool()
        {
            _elapsed = 0f;
            attacker = null;
        }
        private void Update()
        {
            if (!Isdestroy) return;
            _elapsed += Time.deltaTime;
            if (_elapsed >= destroyTime) GameObjectPool.Release(gameObject);
        }
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage(damage, attacker);
        }
    }
}
