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
        private float _elapsed, _defaultDestroyTime;
        private bool _defaultRecorded, _hasHitPlayer;
        public float DefaultDestroyTime => _defaultRecorded ? _defaultDestroyTime : destroyTime;
        private void Awake()
        {
            col = GetComponent<Collider2D>();
            _defaultDestroyTime = destroyTime;
            _defaultRecorded = true;
        }
        public void OnSpawnFromPool()
        {
            if (col == null) col = GetComponent<Collider2D>();
            if (_defaultRecorded) destroyTime = _defaultDestroyTime;
            _hasHitPlayer = false;
            _elapsed = 0f;
            if (col != null) col.enabled = true;
        }
        public void OnReturnToPool()
        {
            _elapsed = 0f;
            _hasHitPlayer = false;
            attacker = null;
            if (_defaultRecorded) destroyTime = _defaultDestroyTime;
            if (col != null) col.enabled = false;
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
            if (Isdestroy && _hasHitPlayer) return;
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player == null) return;
            // 先禁碰撞再扣血，防止多碰撞体或弹反切状态同帧重复命中
            if (Isdestroy) { _hasHitPlayer = true; if (col != null) col.enabled = false; }
            player.TakeDamage(damage, attacker);
        }
    }
}
