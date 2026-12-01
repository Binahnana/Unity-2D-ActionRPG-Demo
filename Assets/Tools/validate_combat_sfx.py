from pathlib import Path
import json
import wave

import numpy as np
import matplotlib.pyplot as plt
from scipy.io import wavfile

ROOT = Path(__file__).resolve().parents[1]
AUDIO = ROOT / "Sounds" / "Combat"
QA = AUDIO / ".qa"
QA.mkdir(parents=True, exist_ok=True)

events = {
    "Boss_Attack_Scythe": [0.50],
    "Boss_Skill_Cast": [0.60],
    "Boss_Skill_PortalStrike": [0.50],
    "Player_Jump": [0.00],
    "Player_Dash": [0.00],
    "Monster1_Goblin_Attack": [0.70],
    "Monster2_Mushroom_Attack": [0.70],
    "Monster3_Skeleton_Attack": [0.70],
    "Monster4_FlyingEye_Attack": [0.70],
}

files = sorted(AUDIO.glob("*.wav"))
assert len(files) == 9, f"Expected 9 WAV files, found {len(files)}"
report = []
fig, axes = plt.subplots(len(files), 1, figsize=(14, 15), constrained_layout=True)

for path, ax in zip(files, axes):
    with wave.open(str(path), "rb") as wav:
        assert wav.getnchannels() == 2, f"{path.name}: not stereo"
        assert wav.getsampwidth() == 2, f"{path.name}: not 16-bit"
        assert wav.getframerate() == 48000, f"{path.name}: not 48 kHz"
    sr, pcm = wavfile.read(path)
    x = pcm.astype(np.float64) / 32768.0
    duration = len(x) / sr
    peak = float(np.max(np.abs(x)))
    rms = float(np.sqrt(np.mean(x * x)))
    dc = float(np.max(np.abs(np.mean(x, axis=0))))
    assert np.isfinite(x).all(), f"{path.name}: non-finite samples"
    assert 0.2 < peak < 0.95, f"{path.name}: unexpected peak {peak}"
    assert rms > 0.02, f"{path.name}: nearly silent"
    assert dc < 0.002, f"{path.name}: DC offset {dc}"
    assert not np.any(np.abs(pcm.astype(np.int32)) >= 32767), f"{path.name}: clipped samples"

    # Draw a 1 ms peak envelope so transients remain readable at overview scale.
    block = max(1, int(sr * 0.001))
    trimmed = x[: len(x) // block * block]
    envelope = np.max(np.abs(trimmed).reshape(-1, block, 2), axis=(1, 2))
    times = np.arange(len(envelope)) * block / sr
    ax.fill_between(times, -envelope, envelope, color="#6654c7", alpha=0.85)
    for event in events[path.stem]:
        ax.axvline(event, color="#e2a846", linestyle="--", linewidth=1.2)
    ax.set_xlim(0, duration)
    ax.set_ylim(-1, 1)
    ax.set_yticks([])
    ax.set_title(f"{path.stem}  |  {duration:.3f} s  |  peak {20*np.log10(peak):.1f} dBFS", loc="left", fontsize=10)
    ax.grid(axis="x", alpha=0.16)
    report.append({"file": path.name, "duration": duration, "peak": peak, "rms": rms, "dc": dc, "bytes": path.stat().st_size})

axes[-1].set_xlabel("Seconds — dashed lines mark animation hit/release timing")
fig.suptitle("Combat SFX waveform and timing QA", fontsize=16)
preview = QA / "waveforms.png"
fig.savefig(preview, dpi=130)
plt.close(fig)
(QA / "validation.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(f"PASS: {len(report)} files; stereo PCM16, 48 kHz; no clipping, DC, silence, or NaN samples.")
print(f"Waveform preview: {preview}")
print(f"Total WAV size: {sum(item['bytes'] for item in report) / 1024 / 1024:.2f} MiB")
