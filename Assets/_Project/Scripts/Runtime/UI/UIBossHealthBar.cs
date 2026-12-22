using Demo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public class UIBossHealthBar : MonoBehaviour
    {
        private const float PhasePulseDuration = 0.35f;
        private static readonly Color Phase2FillColor = new Color(0.95f, 0.28f, 0.10f, 1f);
        public GameObject barRoot;
        public TMP_Text bossNameText;
        public Image hpFillImage;
        public Image trailFillImage;
        public float trailSpeed = 0.45f;
        private float targetFill = 1f, _pulseTimer;
        private Color _defaultFillColor = Color.white;
        private Vector3 _baseScale = Vector3.one;
        private bool _initialized, _pulsing;
        private void CacheDefaults()
        {
            if (_initialized) return;
            _initialized = true;
            if (hpFillImage != null) _defaultFillColor = hpFillImage.color;
            if (barRoot != null) _baseScale = barRoot.transform.localScale;
        }
        private void OnEnable()
        {
            CacheDefaults();
            EventCenter.Subscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Subscribe<BossHpChangedEvent>(OnBossHpChanged);
            EventCenter.Subscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventCenter.Subscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);
            if (barRoot != null) barRoot.SetActive(false);
        }
        private void OnDisable()
        {
            EventCenter.Unsubscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Unsubscribe<BossHpChangedEvent>(OnBossHpChanged);
            EventCenter.Unsubscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventCenter.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);
            ResetVisuals();
        }
        private void OnBossBattleStarted(BossBattleStartedEvent evt)
        {
            CacheDefaults();
            ResetVisuals();
            if (barRoot != null) barRoot.SetActive(true);
            if (bossNameText != null) bossNameText.text = evt.BossName;
            targetFill = evt.MaxHp > 0f ? Mathf.Clamp01(evt.CurrentHp / evt.MaxHp) : 1f;
            if (hpFillImage != null) hpFillImage.fillAmount = targetFill;
            if (trailFillImage != null) trailFillImage.fillAmount = targetFill;
        }
        private void OnBossHpChanged(BossHpChangedEvent evt)
        {
            targetFill = evt.MaxHp > 0f ? Mathf.Clamp01(evt.CurrentHp / evt.MaxHp) : 0f;
            if (hpFillImage != null) hpFillImage.fillAmount = targetFill;
        }
        private void OnBossPhaseChanged(BossPhaseChangedEvent evt)
        {
            if (evt.Phase < 2) return;
            if (bossNameText != null && !string.IsNullOrEmpty(evt.PhaseTitle)) bossNameText.text = evt.PhaseTitle;
            if (hpFillImage != null) hpFillImage.color = Phase2FillColor;
            _pulsing = true;
            _pulseTimer = PhasePulseDuration;
        }
        private void OnBossDefeated(BossDefeatedEvent evt) { ResetVisuals(); if (barRoot != null) barRoot.SetActive(false); }
        private void OnPlayerDead(PlayerDeadEvent evt) { ResetVisuals(); if (barRoot != null) barRoot.SetActive(false); }
        private void ResetVisuals()
        {
            _pulsing = false;
            _pulseTimer = 0f;
            if (hpFillImage != null) hpFillImage.color = _defaultFillColor;
            if (barRoot != null) barRoot.transform.localScale = _baseScale;
        }
        private void Update()
        {
            if (_pulsing && barRoot != null)
            {
                _pulseTimer -= Time.deltaTime;
                float t = 1f - Mathf.Clamp01(_pulseTimer / PhasePulseDuration);
                barRoot.transform.localScale = _baseScale * Mathf.Lerp(1.08f, 1f, t);
                if (_pulseTimer <= 0f) { _pulsing = false; barRoot.transform.localScale = _baseScale; }
            }
            if (trailFillImage == null) return;
            float target = hpFillImage != null ? hpFillImage.fillAmount : targetFill;
            trailFillImage.fillAmount = Mathf.MoveTowards(trailFillImage.fillAmount, target, trailSpeed * Time.deltaTime);
        }
    }
}