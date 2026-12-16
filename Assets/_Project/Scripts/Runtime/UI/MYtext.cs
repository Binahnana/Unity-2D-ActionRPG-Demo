using Demo.Core;
using UnityEngine;

namespace Demo
{
    public class MYtext : MonoBehaviour, IPoolable
    {
        public float lifeTime = 0.6f;

        private Animator anim;
        private float _elapsed;

        void Awake()
        {
            anim = GetComponent<Animator>();
        }

        public void OnSpawnFromPool()
        {
            _elapsed = 0f;
            if (anim != null) anim.Play(0, -1, 0f);
        }

        public void OnReturnToPool()
        {
            _elapsed = 0f;
        }

        void Update()
        {
            _elapsed += Time.deltaTime;
            if (_elapsed >= lifeTime) GameObjectPool.Release(gameObject);
        }
    }
}
