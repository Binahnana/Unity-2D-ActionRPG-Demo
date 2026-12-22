using Demo.Core;
using UnityEngine;
namespace Demo
{
    // Boss 技能特效：先预警 warnTime 秒（碰撞体关闭），再开启伤害判定
    public class BossSkillEffect : MonoBehaviour, IPoolable
    {
        public float damage = 35f;
        public GameObject attacker;
        public AudioClip skillSound;
        public float warnTime = 0.5f, lifeTime = 2f;
        private Collider2D col;
        private Animator anim;
        private bool hitOnce, _activated;
        private float _elapsed;
        private void Awake() { col = GetComponent<Collider2D>(); anim = GetComponentInChildren<Animator>(); }
        public void OnSpawnFromPool()
        {
            hitOnce = _activated = false;
            _elapsed = 0f;
            if (col != null) col.enabled = false;
            if (anim != null) anim.Play(0, -1, 0f);
            if (SoundManager.instance != null && skillSound != null) SoundManager.instance.PlaySFX(skillSound);
            if (warnTime <= 0f) Activate();
        }
        public void OnReturnToPool()
        {
            _elapsed = 0f;
            _activated = hitOnce = false;
            attacker = null;
            if (col != null) col.enabled = false;
        }
        private void Update()
        {
            _elapsed += Time.deltaTime;
            if (!_activated && _elapsed >= warnTime) Activate();
            if (_elapsed >= lifeTime) GameObjectPool.Release(gameObject);
        }
        private void Activate() { _activated = true; if (col != null) col.enabled = true; }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hitOnce || !other.CompareTag("Player")) return;
            PlayerController p = other.GetComponent<PlayerController>();
            if (p == null) return;
            hitOnce = true;
            p.TakeDamage(damage, attacker);
            if (col != null) col.enabled = false;
        }
    }
}
