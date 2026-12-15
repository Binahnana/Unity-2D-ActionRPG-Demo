using UnityEngine;

namespace Demo.Core
{
    public interface IDamageable
    {
        bool IsDead { get; }
        void TakeDamage(float damage, GameObject attacker = null);
    }
}
