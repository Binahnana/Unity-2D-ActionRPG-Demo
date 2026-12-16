using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class EnemyDrop : MonoBehaviour, IPoolable
    {
        public Rigidbody2D rb;
        public Vector2 force = new Vector2(0, 100);

        private bool _spawnedFromPool;

        void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
        }

        public void OnSpawnFromPool()
        {
            _spawnedFromPool = true;
            ApplyPopForce();
        }

        public void OnReturnToPool()
        {
            _spawnedFromPool = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }

        void Start()
        {
            if (!_spawnedFromPool) ApplyPopForce();
        }

        void ApplyPopForce()
        {
            if (rb == null) return;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            Vector2 pop = new Vector2(Random.Range(-100f, 100f), force.y);
            rb.AddForce(pop);
        }
    }
}
