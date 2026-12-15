using Demo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    /// <summary>
    /// Boss 专属顶部大血条 UI：监听 Boss 开战/血量变化/击败与玩家死亡事件。
    /// 挂在常驻激活的父节点上，barRoot 为默认隐藏的大血条根节点。
    /// </summary>
    public class UIBossHealthBar : MonoBehaviour
    {
        public GameObject barRoot;
        public TMP_Text bossNameText;
        public Image hpFillImage;       // Image.Filled 绯红主血条，瞬间扣血
        public Image trailFillImage;    // Image.Filled 延迟缓冲黄条，平滑追赶主血条
        public float trailSpeed = 0.45f;

        private float targetFill = 1f;

        private void OnEnable()
        {
            EventCenter.Subscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Subscribe<BossHpChangedEvent>(OnBossHpChanged);
            EventCenter.Subscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);

            if (barRoot != null) barRoot.SetActive(false);
        }

        private void OnDisable()
        {
            EventCenter.Unsubscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Unsubscribe<BossHpChangedEvent>(OnBossHpChanged);
            EventCenter.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);
        }

        private void OnBossBattleStarted(BossBattleStartedEvent evt)
        {
            if (barRoot != null) barRoot.SetActive(true);
            if (bossNameText != null) bossNameText.text = evt.BossName;
            float ratio = evt.MaxHp > 0f ? Mathf.Clamp01(evt.CurrentHp / evt.MaxHp) : 1f;
            targetFill = ratio;
            if (hpFillImage != null) hpFillImage.fillAmount = ratio;
            if (trailFillImage != null) trailFillImage.fillAmount = ratio;
        }

        private void OnBossHpChanged(BossHpChangedEvent evt)
        {
            float ratio = evt.MaxHp > 0f ? Mathf.Clamp01(evt.CurrentHp / evt.MaxHp) : 0f;
            targetFill = ratio;
            if (hpFillImage != null) hpFillImage.fillAmount = ratio;
        }

        private void OnBossDefeated(BossDefeatedEvent evt)
        {
            if (barRoot != null) barRoot.SetActive(false);
        }

        private void OnPlayerDead(PlayerDeadEvent evt)
        {
            if (barRoot != null) barRoot.SetActive(false);
        }

        private void Update()
        {
            if (trailFillImage == null) return;
            float target = hpFillImage != null ? hpFillImage.fillAmount : targetFill;
            trailFillImage.fillAmount = Mathf.MoveTowards(trailFillImage.fillAmount, target, trailSpeed * Time.deltaTime);
        }
    }
}
