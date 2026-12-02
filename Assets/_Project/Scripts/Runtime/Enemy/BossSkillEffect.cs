using UnityEngine;

namespace Demo
{
    // Boss 技能的特效：由 Boss.SpawnSkillEffect 生成在玩家位置。
    // 先播 warnTime 秒的"预警"（碰撞体不启用），给玩家跑出范围的机会，然后才结算伤害。
    public class BossSkillEffect : MonoBehaviour
    {
        [Tooltip("技能伤害，由 Boss.skillDamage 在生成时写入")]
        public float damage = 35f;
        [Tooltip("释放这个技能的 Boss，由 Boss 在生成时写入，玩家格挡反击要找到它")]
        public GameObject attacker;
        [Tooltip("紫环出现时的预警与落击音效，0.5 秒处与 warnTime 对齐")]
        public AudioClip skillSound;
        [Tooltip("预警时间：特效出现到真正判定之间给玩家的躲避窗口")]
        public float warnTime = 0.5f;
        [Tooltip("特效存在时间，Effect clip 是 2.0s")]
        public float lifeTime = 2f;

        private Collider2D col;
        private bool hitOnce;

        void Start()
        {
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(skillSound);
            col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;          // 出生不判定，等预警结束
            if (warnTime > 0f) Invoke(nameof(Activate), warnTime);
            else Activate();
            Destroy(gameObject, lifeTime);
        }

        void Activate()
        {
            if (col != null) col.enabled = true;           // 玩家还在这个范围内才会触发 OnTriggerEnter2D
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (hitOnce) return;
            if (!other.CompareTag("Player")) return;
            var p = other.GetComponent<PlayerController>();
            if (p == null) return;
            hitOnce = true;
            p.TakeDamage(damage, attacker);   // 带上凶手：玩家格挡时知道该反击谁
            if (col != null) col.enabled = false;          // 一次技能只炸一下
        }
    }
}
