using System;
using Demo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    [Serializable]
    public class AbilitySlotView
    {
        public CombatAbilityType abilityType;
        public RectTransform root;
        public Image frameImage;
        public Image cooldownMask;
        public TMP_Text timerText;
        public Color accentColor = Color.white;
    }
    // 技能冷却与连段提示 HUD：事件驱动 + 预分配数组实现 Update 零 GC
    public class UICombatCooldownHUD : MonoBehaviour
    {
        private const float PulseDuration = 0.22f;
        private const float ComboHoldDuration = 0.35f;
        private static readonly Color HeavyComboColor = new Color(1f, 0.80f, 0.30f, 1f);
        private static readonly Color LightComboColor = new Color(0.95f, 0.96f, 0.98f, 1f);
        private static readonly Color AirComboColor = new Color(0.45f, 0.86f, 1f, 1f);
        public AbilitySlotView[] slots;
        public CanvasGroup comboBannerGroup;
        public TMP_Text comboBannerText;
        private float[] _durations, _remaining, _pulseTimers;
        private bool[] _activeCooldown, _pulsing;
        private Vector3[] _baseScales;
        private Color[] _baseFrameColors;
        private float _comboFadeDelay, _comboAlpha;
        private bool _comboFadingOut;
        private void Awake() => EnsureRuntimeArrays();
        private void EnsureRuntimeArrays()
        {
            int count = slots != null ? slots.Length : 0;
            if (_durations != null && _durations.Length == count) return;
            _durations = new float[count];
            _remaining = new float[count];
            _pulseTimers = new float[count];
            _activeCooldown = new bool[count];
            _pulsing = new bool[count];
            _baseScales = new Vector3[count];
            _baseFrameColors = new Color[count];
            for (int i = 0; i < count; i++)
            {
                AbilitySlotView s = slots[i];
                _baseScales[i] = s != null && s.root != null ? s.root.localScale : Vector3.one;
                _baseFrameColors[i] = s != null && s.frameImage != null ? s.frameImage.color : Color.white;
            }
        }
        private void OnEnable()
        {
            EnsureRuntimeArrays();
            ClearAllVisuals();
            EventCenter.Subscribe<AbilityCooldownEvent>(OnAbilityCooldown);
            EventCenter.Subscribe<ComboStateChangedEvent>(OnComboStateChanged);
            EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);
        }
        private void OnDisable()
        {
            EventCenter.Unsubscribe<AbilityCooldownEvent>(OnAbilityCooldown);
            EventCenter.Unsubscribe<ComboStateChangedEvent>(OnComboStateChanged);
            EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);
        }
        private void OnAbilityCooldown(AbilityCooldownEvent evt)
        {
            if (slots == null) return;
            EnsureRuntimeArrays();
            for (int i = 0; i < slots.Length; i++)
            {
                AbilitySlotView s = slots[i];
                if (s == null || s.abilityType != evt.Ability) continue;
                if (evt.Duration <= 0f || evt.Remaining <= 0f) { ResetSlot(i); continue; }
                _durations[i] = evt.Duration;
                _remaining[i] = evt.Remaining;
                _activeCooldown[i] = true;
                _pulsing[i] = false;
                if (s.root != null) s.root.localScale = _baseScales[i];
                if (s.frameImage != null) s.frameImage.color = _baseFrameColors[i] * new Color(0.62f, 0.62f, 0.62f, 1f);
                if (s.cooldownMask != null)
                {
                    s.cooldownMask.gameObject.SetActive(true);
                    s.cooldownMask.fillAmount = Mathf.Clamp01(evt.Remaining / evt.Duration);
                }
                if (s.timerText != null)
                {
                    s.timerText.gameObject.SetActive(true);
                    s.timerText.SetText("{0:0.0}", evt.Remaining);
                }
            }
        }
        private void OnComboStateChanged(ComboStateChangedEvent evt)
        {
            if (comboBannerGroup == null || comboBannerText == null) return;
            if (!evt.IsAirAttack && evt.ComboStep <= 0)
            {
                if (_comboAlpha > 0f) { _comboFadeDelay = ComboHoldDuration; _comboFadingOut = true; }
                return;
            }
            _comboFadingOut = false;
            _comboFadeDelay = 0f;
            _comboAlpha = 1f;
            comboBannerGroup.alpha = 1f;
            if (evt.IsAirAttack)
            {
                comboBannerText.SetText(evt.IsHeavy ? "重空斩" : "空斩");
                comboBannerText.color = evt.IsHeavy ? HeavyComboColor : AirComboColor;
            }
            else if (evt.IsHeavy || evt.ComboStep >= 3)
            {
                comboBannerText.SetText("重斩 · 破");
                comboBannerText.color = HeavyComboColor;
            }
            else if (evt.ComboStep == 2)
            {
                comboBannerText.SetText("连斩 II");
                comboBannerText.color = LightComboColor;
            }
            else
            {
                comboBannerText.SetText("轻斩 I");
                comboBannerText.color = LightComboColor;
            }
        }
        private void OnPlayerDead(PlayerDeadEvent evt) => ClearAllVisuals();
        private void Update()
        {
            float dt = Time.deltaTime;
            if (slots != null)
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    AbilitySlotView s = slots[i];
                    if (s == null) continue;
                    if (_activeCooldown[i])
                    {
                        _remaining[i] -= dt;
                        if (_remaining[i] <= 0f)
                        {
                            _activeCooldown[i] = false;
                            _remaining[i] = 0f;
                            if (s.cooldownMask != null) { s.cooldownMask.fillAmount = 0f; s.cooldownMask.gameObject.SetActive(false); }
                            if (s.timerText != null) s.timerText.gameObject.SetActive(false);
                            _pulsing[i] = true;
                            _pulseTimers[i] = PulseDuration;
                        }
                        else
                        {
                            if (s.cooldownMask != null) s.cooldownMask.fillAmount = Mathf.Clamp01(_remaining[i] / _durations[i]);
                            if (s.timerText != null) s.timerText.SetText("{0:0.0}", _remaining[i]);
                        }
                    }
                    if (_pulsing[i])
                    {
                        _pulseTimers[i] -= dt;
                        float t = 1f - Mathf.Clamp01(_pulseTimers[i] / PulseDuration);
                        if (s.root != null) s.root.localScale = _baseScales[i] * Mathf.Lerp(1.15f, 1f, t);
                        if (s.frameImage != null) s.frameImage.color = Color.Lerp(s.accentColor, _baseFrameColors[i], t);
                        if (_pulseTimers[i] <= 0f)
                        {
                            _pulsing[i] = false;
                            if (s.root != null) s.root.localScale = _baseScales[i];
                            if (s.frameImage != null) s.frameImage.color = _baseFrameColors[i];
                        }
                    }
                }
            }
            if (comboBannerGroup != null && _comboFadingOut)
            {
                if (_comboFadeDelay > 0f) _comboFadeDelay -= dt;
                else
                {
                    _comboAlpha = Mathf.MoveTowards(_comboAlpha, 0f, dt * 4f);
                    comboBannerGroup.alpha = _comboAlpha;
                    if (_comboAlpha <= 0.001f) { comboBannerGroup.alpha = 0f; _comboFadingOut = false; }
                }
            }
        }
        private void ResetSlot(int i)
        {
            AbilitySlotView s = slots[i];
            _activeCooldown[i] = false;
            _pulsing[i] = false;
            _remaining[i] = 0f;
            _durations[i] = 0f;
            if (s == null) return;
            if (s.cooldownMask != null) { s.cooldownMask.fillAmount = 0f; s.cooldownMask.gameObject.SetActive(false); }
            if (s.timerText != null) s.timerText.gameObject.SetActive(false);
            if (s.root != null) s.root.localScale = _baseScales[i];
            if (s.frameImage != null) s.frameImage.color = _baseFrameColors[i];
        }
        private void ClearAllVisuals()
        {
            if (slots != null)
                for (int i = 0; i < slots.Length; i++) ResetSlot(i);
            _comboFadingOut = false;
            _comboFadeDelay = 0f;
            _comboAlpha = 0f;
            if (comboBannerGroup != null) comboBannerGroup.alpha = 0f;
        }
    }
}