using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class EnemyDrop : MonoBehaviour, IPoolable
    {
        public Rigidbody2D rb;
        public Vector2 force = new Vector2(0, 100);
        private bool _spawnedFromPool;
        private bool _pickedUp;
        private void Awake() { if (rb == null) rb = GetComponent<Rigidbody2D>(); }
        public void OnSpawnFromPool() { _spawnedFromPool = true; _pickedUp = false; ApplyPopForce(); }
        public bool TryClaimPickup() { if (_pickedUp) return false; _pickedUp = true; return true; }
        public void OnReturnToPool()
        {
            _spawnedFromPool = false;
            _pickedUp = true;
            if (rb != null) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        }
        private void Start() { if (!_spawnedFromPool) ApplyPopForce(); }
        private void ApplyPopForce()
        {
            if (rb == null) return;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.AddForce(new Vector2(Random.Range(-100f, 100f), force.y));
        }
    }
}
