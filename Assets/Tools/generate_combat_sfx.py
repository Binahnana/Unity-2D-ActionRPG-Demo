from pathlib import Path
import json
import wave

import numpy as np
from scipy import signal

SR = 48000
ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Sounds" / "Combat"
OUT.mkdir(parents=True, exist_ok=True)


def timeline(duration):
    return np.arange(int(round(duration * SR)), dtype=np.float64) / SR


def mono(duration):
    return np.zeros(int(round(duration * SR)), dtype=np.float64)


def mix(duration):
    return np.zeros((int(round(duration * SR),), 2), dtype=np.float64)


def fade(x, attack=0.005, release=0.025):
    y = np.array(x, dtype=np.float64, copy=True)
    n = len(y)
    a = min(int(attack * SR), n // 2)
    r = min(int(release * SR), n // 2)
    if a:
        y[:a] *= np.linspace(0.0, 1.0, a)[:, None] if y.ndim == 2 else np.linspace(0.0, 1.0, a)
    if r:
        y[-r:] *= np.linspace(1.0, 0.0, r)[:, None] if y.ndim == 2 else np.linspace(1.0, 0.0, r)
    return y


def filt(x, low=None, high=None, order=4):
    if low and high:
        sos = signal.butter(order, [low, high], btype="bandpass", fs=SR, output="sos")
    elif low:
        sos = signal.butter(order, low, btype="highpass", fs=SR, output="sos")
    elif high:
        # Open the low-pass filters moderately: clearer cloth, bone and steel without restoring the harsh edge.
        high = min(high * 1.45, SR * 0.45)
        sos = signal.butter(order, high, btype="lowpass", fs=SR, output="sos")
    else:
        return x
    return signal.sosfilt(sos, x, axis=0)


def sweep(duration, f0, f1, curve=1.0, harmonics=1, rough=0.0, seed=0):
    t = timeline(duration)
    u = t / max(duration, 1e-6)
    freq = f0 + (f1 - f0) * np.power(u, curve)
    if rough:
        rng = np.random.default_rng(seed)
        drift = filt(rng.normal(0, 1, len(t)), high=45)
        freq *= 1.0 + rough * drift / (np.std(drift) + 1e-9)
    phase = 2 * np.pi * np.cumsum(freq) / SR
    y = np.zeros_like(t)
    for h in range(1, harmonics + 1):
        y += np.sin(h * phase) / (h ** 1.25)
    return y


def tone(duration, freq, decay=8.0):
    t = timeline(duration)
    return np.sin(2 * np.pi * freq * t) * np.exp(-decay * t)


def noise(duration, rng, low=None, high=None):
    return filt(rng.normal(0.0, 1.0, int(round(duration * SR))), low, high)


def pan(x, position=0.0):
    position = float(np.clip(position, -1.0, 1.0))
    angle = (position + 1.0) * np.pi / 4.0
    return np.column_stack((x * np.cos(angle), x * np.sin(angle)))


def add(dst, src, start=0.0, gain=1.0, position=0.0):
    if src.ndim == 1:
        src = pan(src, position)
    i = int(round(start * SR))
    if i >= len(dst) or i + len(src) <= 0:
        return
    s0 = max(0, -i)
    d0 = max(0, i)
    count = min(len(src) - s0, len(dst) - d0)
    if count > 0:
        dst[d0:d0 + count] += gain * src[s0:s0 + count]


def whoosh(duration, rng, peak_at=0.72, bright=1.0):
    t = timeline(duration)
    u = t / duration
    low = noise(duration, rng, 120, 1800)
    high = noise(duration, rng, 1000, min(12000, 7000 * bright))
    spectral = np.clip((u - 0.15) * 1.25, 0, 1)
    body = low * (1 - 0.55 * spectral) + high * (0.25 + 0.75 * spectral)
    envelope = np.exp(-0.5 * ((u - peak_at) / 0.24) ** 2)
    envelope *= np.sin(np.pi * np.clip(u, 0, 1)) ** 0.35
    return fade(body * envelope, 0.008, 0.035)


def impact(duration, rng, base=62.0, metallic=0.0, wet=0.0):
    t = timeline(duration)
    sub = sweep(duration, base * 1.8, base * 0.72, curve=0.55) * np.exp(-7.5 * t)
    thud = noise(duration, rng, 35, 650) * np.exp(-18 * t)
    crack = noise(duration, rng, 900, 9000) * np.exp(-32 * t)
    y = 0.95 * sub + 0.65 * thud + 0.24 * crack
    if metallic:
        for f, g, d in [(530, 0.35, 10), (913, 0.24, 13), (1477, 0.15, 18), (2333, 0.10, 24)]:
            y += metallic * g * tone(duration, f, d)
    if wet:
        squelch = noise(duration, rng, 90, 1700)
        squelch *= np.exp(-11 * t) * (0.65 + 0.35 * np.sin(2 * np.pi * 37 * t))
        y += wet * squelch
    return fade(y, 0.001, 0.04)


def space(x, amount=0.16, dark=False):
    y = np.array(x, copy=True)
    taps = [(0.043, 0.42), (0.071, 0.29), (0.117, 0.20), (0.181, 0.13)]
    for delay, gain in taps:
        d = int(delay * SR)
        if d < len(x):
            tail = x[:-d, ::-1] * (gain * amount)
            if dark:
                tail = filt(tail, high=4200)
            y[d:] += tail
    return y


def master(x, peak_db=-1.5):
    x = filt(x, low=24)
    x -= np.mean(x, axis=0)
    # Gentle saturation glues the synthetic layers without flattening the transient.
    x = np.tanh(x * 1.12) / np.tanh(1.12)
    peak = float(np.max(np.abs(x))) + 1e-12
    x *= (10 ** (peak_db / 20)) / peak
    x = fade(x, 0.003, 0.035)
    return x


def save(name, x):
    x = master(x)
    # Boss layers are dense; leave headroom so the whole fight does not feel constantly loud.
    if name.startswith("Boss_"):
        x *= 0.5  # -6.02 dB
    if name in {"Monster2_Mushroom_Attack", "Monster4_FlyingEye_Attack"}:
        x[:int(round(0.70 * SR))] = 0.0  # Remove filter residue as well: the wind-up is digitally silent.
    pcm = np.round(np.clip(x, -1, 1) * 32767).astype("<i2")
    path = OUT / f"{name}.wav"
    with wave.open(str(path), "wb") as wav:
        wav.setnchannels(2)
        wav.setsampwidth(2)
        wav.setframerate(SR)
        wav.writeframes(pcm.tobytes())
    return {
        "file": path.name,
        "duration": round(len(x) / SR, 3),
        "peak_dbfs": round(20 * np.log10(np.max(np.abs(x)) + 1e-12), 2),
        "rms_dbfs": round(20 * np.log10(np.sqrt(np.mean(x * x)) + 1e-12), 2),
    }


def boss_attack():
    rng = np.random.default_rng(3101)
    x = mix(1.25)
    # Deathly growl and a real, lowered blade. Rock/metal peaks converge at 0.50 s.
    add(x, low_growl(0.49, rng, base=44, seed=311), 0.015, 0.64)
    breath = noise(0.43, rng, 40, 1450)
    breath *= np.sin(np.pi * timeline(0.43) / 0.43) ** 1.25
    add(x, breath, 0.02, 0.32, -0.16)
    add(x, filt(whoosh(0.34, rng, peak_at=0.82, bright=0.90), high=6100), 0.19, 0.70, 0.14)
    scythe = project_audio("Attack Sound/AWP_Miss_Katana_01.wav", duration=0.28, semitones=-7, lowpass=7900)
    add(x, scythe, 0.447, 0.85, 0.18)
    metal = project_audio(
        "Audios/Character/Surfaces/Impacts/Impact/Impact_METAL_4.wav",
        duration=0.40, semitones=-5, lowpass=6800,
    )
    add(x, metal, 0.463, 0.68, -0.10)
    rock = project_audio(
        "Audios/Character/Surfaces/Impacts/Impact/Impact_ROCK_4.wav",
        duration=0.55, semitones=-5, lowpass=5200,
    )
    add(x, rock, 0.487, 0.78)
    weight = sweep(0.56, 82, 38, curve=0.65, harmonics=2) * np.exp(-8 * timeline(0.56))
    add(x, weight, 0.50, 0.24)
    return space(x, 0.14)


def boss_cast():
    rng = np.random.default_rng(3202)
    x = mix(1.125)
    # A lowered human exertion becomes a guttural incantation, backed by metal and air.
    chant = project_audio(
        "Audios/Character/MaleEfforts/Man_HeavyEffort_Loop_1.wav",
        start=6.15, duration=0.35, semitones=-6, lowpass=2700,
    )
    add(x, chant, 0.065, 0.48, -0.08)
    add(x, low_growl(0.61, rng, base=42, seed=321), 0.0, 0.52)
    scrape = project_audio(
        "Audios/Character/Surfaces/Scrapes/Scrape_METAL_4.wav",
        start=0.05, duration=0.42, semitones=-4, lowpass=5600,
    )
    add(x, scrape, 0.055, 0.32, 0.18)
    t = timeline(0.60)
    u = t / 0.60
    charge = noise(0.60, rng, 80, 5700) * (0.03 + u ** 1.8)
    charge *= 0.72 + 0.28 * np.sin(2 * np.pi * 9 * t) ** 2
    add(x, charge, 0.0, 0.38)
    shimmer = noise(0.58, rng, 1700, 8800) * (0.02 + 0.22 * np.linspace(0.0, 1.0, int(round(0.58 * SR))) ** 2)
    add(x, shimmer, 0.02, 0.22, -0.20)
    release_metal = project_audio(
        "Audios/Character/Surfaces/Impacts/Impact/Impact_METAL_4.wav",
        duration=0.42, semitones=-6, lowpass=7600,
    )
    add(x, release_metal, 0.563, 0.55, 0.12)
    release_air = noise(0.48, rng, 90, 7400) * np.exp(-8 * timeline(0.48))
    add(x, release_air, 0.60, 0.65)
    release_low = sweep(0.45, 94, 42, curve=0.7, harmonics=2) * np.exp(-9 * timeline(0.45))
    add(x, release_low, 0.60, 0.20)
    return space(x, 0.23)


def boss_portal_strike():
    rng = np.random.default_rng(3303)
    x = mix(2.0)
    # Portal opening and warning are noise-led. The 0.50 s strike uses real heavy impacts.
    opening = project_audio(
        "Audios/Character/Surfaces/Scrapes/Scrape_METAL_4.wav",
        start=1.20, duration=0.28, semitones=-5, lowpass=6900,
    )
    add(x, opening, 0.015, 0.36, -0.15)
    add(x, low_growl(0.50, rng, base=40, seed=331), 0.0, 0.38)
    t = timeline(0.50)
    u = t / 0.50
    portal = noise(0.50, rng, 55, 5900) * (0.03 + u ** 1.65)
    portal *= 0.70 + 0.30 * np.sin(2 * np.pi * 10 * t) ** 2
    add(x, portal, 0.0, 0.46, 0.12)
    shimmer = noise(0.50, rng, 1600, 9100) * (0.02 + 0.20 * u ** 2)
    add(x, shimmer, 0.0, 0.20, -0.22)
    add(x, filt(whoosh(0.27, rng, peak_at=0.84, bright=0.95), high=6700), 0.255, 0.72)
    metal = project_audio(
        "Audios/Character/Surfaces/Impacts/Impact/Impact_METAL_4.wav",
        duration=0.50, semitones=-6, lowpass=7900,
    )
    add(x, metal, 0.463, 0.70, 0.12)
    rock = project_audio(
        "Audios/Character/Surfaces/Impacts/Impact/Impact_ROCK_4.wav",
        duration=0.64, semitones=-7, lowpass=6100,
    )
    add(x, rock, 0.486, 1.00, -0.08)
    eruption = noise(1.15, rng, 40, 7200) * np.exp(-4.8 * timeline(1.15))
    add(x, eruption, 0.50, 0.66)
    weight = sweep(1.05, 76, 31, curve=0.62, harmonics=2) * np.exp(-5.5 * timeline(1.05))
    add(x, weight, 0.50, 0.34)
    add(x, low_growl(0.69, rng, base=38, seed=332), 0.51, 0.34)
    for i, when in enumerate([0.57, 0.69, 0.86]):
        debris = noise(0.12, rng, 300, 5100) * np.exp(-24 * timeline(0.12))
        add(x, debris, when, 0.22 / (1 + i * 0.35), (-1) ** i * 0.35)
    return space(x, 0.31)


def project_audio(relative_path, start=0.0, duration=None, semitones=0.0, lowpass=None):
    """Load a project-owned foley/voice asset as mono, cropped and pitch-shifted."""
    from math import gcd
    from scipy.io import wavfile

    rate, data = wavfile.read(ROOT / relative_path)
    if np.issubdtype(data.dtype, np.integer):
        info = np.iinfo(data.dtype)
        data = data.astype(np.float64) / max(abs(info.min), info.max)
    else:
        data = data.astype(np.float64)
    if data.ndim == 2:
        data = np.mean(data, axis=1)
    if rate != SR:
        divisor = gcd(rate, SR)
        data = signal.resample_poly(data, SR // divisor, rate // divisor)
    i = int(round(start * SR))
    j = int(round((start + duration) * SR)) if duration else len(data)
    data = data[max(0, i):min(len(data), j)]
    if semitones:
        data = signal.resample(data, max(1, int(len(data) * 2 ** (-semitones / 12))))
    if lowpass:
        data = filt(data, high=lowpass)
    peak = np.max(np.abs(data)) + 1e-9
    data = 0.85 * data / peak
    return fade(data, 0.008, 0.035)


def low_growl(duration, rng, base=58.0, seed=0):
    """Noise-dominant throat rumble with no melodic contour or bright formants."""
    t = timeline(duration)
    u = t / duration
    breath = noise(duration, rng, 32, 820)
    throat = sweep(duration, base, base * 0.90, harmonics=6, rough=0.18, seed=seed)
    throat = filt(throat, high=520)
    envelope = np.sin(np.pi * u) ** 0.85
    envelope *= 0.72 + 0.28 * np.sin(2 * np.pi * 17 * t) ** 2
    return fade((0.82 * breath + 0.24 * throat) * envelope, 0.025, 0.06)


def player_jump():
    rng = np.random.default_rng(2404)
    x = mix(0.32)
    # Soft, dark swish. The high-frequency edge and tonal components are removed.
    air = filt(whoosh(0.28, rng, peak_at=0.34, bright=0.65), high=3400)
    add(x, air, 0.0, 0.88, 0.08)
    cloth = noise(0.20, rng, 160, 3100)
    cloth *= np.exp(-14 * timeline(0.20)) * (1.0 - np.exp(-60 * timeline(0.20)))
    add(x, cloth, 0.0, 0.36, -0.12)
    body = noise(0.23, rng, 70, 1350) * np.sin(np.pi * timeline(0.23) / 0.23) ** 1.2
    add(x, body, 0.01, 0.20)
    return filt(x, high=3800)


def player_dash():
    rng = np.random.default_rng(2505)
    x = mix(0.36)
    # Broader than jump but still dark: no whistle, tonal core, impact, or bright edge.
    air = filt(whoosh(0.32, rng, peak_at=0.25, bright=0.80), high=4000)
    add(x, air, 0.0, 1.00, -0.16)
    air2 = filt(whoosh(0.27, rng, peak_at=0.22, bright=0.65), high=3500)
    add(x, air2, 0.025, 0.42, 0.24)
    cloth = noise(0.21, rng, 170, 3400)
    cloth *= np.exp(-15 * timeline(0.21)) * (1.0 - np.exp(-65 * timeline(0.21)))
    add(x, cloth, 0.0, 0.34, -0.10)
    body = noise(0.25, rng, 60, 1450) * np.sin(np.pi * timeline(0.25) / 0.25) ** 1.1
    add(x, body, 0.0, 0.24, 0.10)
    return filt(x, high=4400)


def goblin_attack():
    rng = np.random.default_rng(2606)
    x = mix(1.00)
    # Two shortened, lowered male exhales make a furtive nasal snicker rather than a shout.
    snicker1 = project_audio(
        "Audios/Character/MaleEfforts/Man_FrustratedExhale_4.wav",
        start=0.68, duration=0.20, semitones=-4, lowpass=1850,
    )
    snicker2 = project_audio(
        "Audios/Character/MaleEfforts/Man_FrustratedExhale_5.wav",
        start=0.66, duration=0.18, semitones=-5, lowpass=1700,
    )
    add(x, snicker1, 0.035, 0.52, -0.12)
    add(x, snicker2, 0.285, 0.44, 0.08)
    add(x, low_growl(0.50, rng, base=67, seed=261), 0.055, 0.40)
    add(x, filt(whoosh(0.29, rng, peak_at=0.84, bright=0.72), high=4300), 0.415, 0.70, 0.15)
    blade = project_audio("Attack Sound/AWP_Miss_Katana_01.wav", duration=0.19, semitones=-3, lowpass=5900)
    add(x, blade, 0.615, 0.55, 0.20)
    return filt(x, high=6200)


def mushroom_attack():
    rng = np.random.default_rng(2707)
    x = mix(1.00)
    # No wind-up audio: absolute silence until the 0.70 s hit frame.
    wet_fall = project_audio(
        "Audios/Character/Surfaces/Impacts/Fall/Fall_Blood_2.wav",
        duration=0.30, semitones=-2, lowpass=3100,
    )
    add(x, wet_fall, 0.70, 0.78)
    burst = noise(0.24, rng, 55, 1450) * np.exp(-12 * timeline(0.24))
    add(x, burst, 0.70, 0.46)
    add(x, low_growl(0.23, rng, base=48, seed=271), 0.70, 0.20)
    spores = noise(0.24, rng, 550, 3200) * np.exp(-11 * timeline(0.24))
    add(x, spores, 0.715, 0.16, 0.18)
    return filt(x, high=3400)


def skeleton_attack():
    rng = np.random.default_rng(2808)
    x = mix(1.04)
    add(x, low_growl(0.51, rng, base=54, seed=281), 0.06, 0.42)
    # Real bone foley: three uneven clashes during the wind-up, then a heavier strike rattle.
    bone_paths = [
        "Audios/Character/Surfaces/Steps/Bones/Step_Bones_Run_Left_1.wav",
        "Audios/Character/Surfaces/Steps/Bones/Step_Bones_Run_Right_2.wav",
        "Audios/Character/Surfaces/Steps/Bones/Step_Bones_Trot_Left_3.wav",
    ]
    for i, (when, path) in enumerate(zip([0.055, 0.235, 0.415], bone_paths)):
        bones = project_audio(path, duration=0.24, semitones=-2 - i, lowpass=5800)
        add(x, bones, when, 0.38 + i * 0.04, (-1) ** i * 0.20)
    add(x, filt(whoosh(0.30, rng, peak_at=0.83, bright=0.82), high=5400), 0.405, 0.62, -0.10)
    sword = project_audio("Attack Sound/AWP_Miss_Katana_01.wav", duration=0.24, semitones=-2, lowpass=7600)
    add(x, sword, 0.575, 0.95, 0.16)
    strike_bones = project_audio(
        "Audios/Character/Surfaces/Impacts/Fall/Fall_Bones_1.wav",
        duration=0.40, semitones=-3, lowpass=5700,
    )
    add(x, strike_bones, 0.66, 0.70, -0.10)
    return filt(space(x, 0.06), high=7800)


def flying_eye_attack():
    rng = np.random.default_rng(2909)
    x = mix(1.00)
    # No wing flaps, growl, or dive noise before the 0.70 s attack frame.
    wing_strike = noise(0.20, rng, 45, 1950) * np.exp(-15 * timeline(0.20))
    add(x, wing_strike, 0.70, 0.68, 0.16)
    add(x, low_growl(0.22, rng, base=52, seed=291), 0.70, 0.22)
    follow_flap = noise(0.14, rng, 45, 1750)
    follow_flap *= np.sin(np.pi * timeline(0.14) / 0.14) ** 1.2
    add(x, follow_flap, 0.80, 0.24, -0.18)
    return filt(x, high=3500)


def main():
    generators = [
        ("Boss_Attack_Scythe", boss_attack, "Boss 普攻；AttackEnter 播放，0.50 秒命中"),
        ("Boss_Skill_Cast", boss_cast, "Boss 技能起手；SkillEnter 播放，0.60 秒法术成形"),
        ("Boss_Skill_PortalStrike", boss_portal_strike, "Boss 紫环特效；生成时播放，0.50 秒预警后落击"),
        ("Player_Jump", player_jump, "玩家跳跃；JumpEnter 播放"),
        ("Player_Dash", player_dash, "玩家冲刺；DashEnter 播放，主体贴合 0.20 秒冲刺"),
        ("Monster1_Goblin_Attack", goblin_attack, "怪物 1 哥布林；AttackEnter 播放，0.70 秒命中"),
        ("Monster2_Mushroom_Attack", mushroom_attack, "怪物 2 蘑菇；AttackEnter 播放，0.70 秒命中"),
        ("Monster3_Skeleton_Attack", skeleton_attack, "怪物 3 骷髅；AttackEnter 播放，0.70 秒命中"),
        ("Monster4_FlyingEye_Attack", flying_eye_attack, "怪物 4 飞眼；AttackEnter 播放，0.70 秒命中"),
    ]
    manifest = []
    for name, generator, usage in generators:
        info = save(name, generator())
        info["usage"] = usage
        manifest.append(info)
        print(f"{info['file']:<36} {info['duration']:>5.3f}s  peak {info['peak_dbfs']:>6.2f} dBFS  RMS {info['rms_dbfs']:>6.2f} dBFS")
    (OUT / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")


if __name__ == "__main__":
    main()
