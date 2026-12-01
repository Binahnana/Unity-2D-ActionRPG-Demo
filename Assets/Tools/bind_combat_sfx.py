from pathlib import Path
from collections import Counter
import re
import shutil
import uuid

ROOT = Path(__file__).resolve().parents[1]
AUDIO = ROOT / "Sounds" / "Combat"
BACKUP = AUDIO / ".qa" / "binding-backup"
BACKUP.mkdir(parents=True, exist_ok=True)

NAMES = [
    "Boss_Attack_Scythe",
    "Boss_Skill_Cast",
    "Boss_Skill_PortalStrike",
    "Player_Jump",
    "Player_Dash",
    "Monster1_Goblin_Attack",
    "Monster2_Mushroom_Attack",
    "Monster3_Skeleton_Attack",
    "Monster4_FlyingEye_Attack",
]
GUIDS = {name: uuid.uuid5(uuid.NAMESPACE_URL, f"demo/combat-sfx/{name}").hex for name in NAMES}

META_TEMPLATE = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 48000
    compressionFormat: 0
    quality: 1
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"""

for name, guid in GUIDS.items():
    assert (AUDIO / f"{name}.wav").is_file(), f"Missing {name}.wav"
    meta = AUDIO / f"{name}.wav.meta"
    if not meta.exists():
        meta.write_text(META_TEMPLATE.format(guid=guid), encoding="utf-8", newline="\n")
    else:
        actual = re.search(r"^guid: ([0-9a-f]{32})$", meta.read_text(encoding="utf-8"), re.M).group(1)
        GUIDS[name] = actual


def ref(name):
    return f"{{fileID: 8300000, guid: {GUIDS[name]}, type: 3}}"


def bind_components(path, bindings, expected):
    text = path.read_text(encoding="utf-8")
    counts = Counter()
    pattern = re.compile(r"^--- !u!114 &[^\n]+\nMonoBehaviour:\n.*?(?=^--- !u!|\Z)", re.M | re.S)

    def replace(match):
        block = match.group(0)
        for script_guid, fields in bindings.items():
            script_marker = f"m_Script: {{fileID: 11500000, guid: {script_guid}, type: 3}}"
            if script_marker not in block:
                continue
            counts[script_guid] += 1
            for field, audio_name in fields.items():
                line = f"  {field}: {ref(audio_name)}"
                existing = re.search(rf"^  {field}:.*$", block, re.M)
                if existing:
                    block = block[:existing.start()] + line + block[existing.end():]
                else:
                    anchor = re.search(r"^  m_EditorClassIdentifier:.*$", block, re.M)
                    assert anchor, f"No serialization anchor in {path}"
                    block = block[:anchor.end()] + "\n" + line + block[anchor.end():]
            break
        return block

    updated = pattern.sub(replace, text)
    actual = {guid: counts[guid] for guid in bindings}
    assert actual == expected, f"{path.name}: expected {expected}, got {actual}"
    if updated != text:
        backup = BACKUP / path.name
        if not backup.exists():
            shutil.copy2(path, backup)
        path.write_text(updated, encoding="utf-8", newline="\n")
    print(f"{path.relative_to(ROOT)}: {sum(actual.values())} component(s) bound")


SCRIPT_GUIDS = {
    "player": "b2b359457b3e683439db23a0042e4204",
    "monster1": "d9c5e8098b2da2447981ad2b02466ecc",
    "monster2": "c4893b225b3d23341a2a50a43b39d5c0",
    "monster3": "9a93b94708740b24b9e57f6bdd0769dd",
    "monster4": "87fd489851a7bc24d82156684f49b40b",
    "boss": "966b8d3313accfc45ba8919ee1ff2cb7",
    "effect": "086623cecb08f584c9bd38571d15bcfd",
}

player_fields = {"jumpSound": "Player_Jump", "dashSound": "Player_Dash"}
scene_bindings = {
    SCRIPT_GUIDS["player"]: player_fields,
    SCRIPT_GUIDS["monster1"]: {"attackSound": "Monster1_Goblin_Attack"},
    SCRIPT_GUIDS["monster2"]: {"attackSound": "Monster2_Mushroom_Attack"},
    SCRIPT_GUIDS["monster3"]: {"attackSound": "Monster3_Skeleton_Attack"},
    SCRIPT_GUIDS["monster4"]: {"attackSound": "Monster4_FlyingEye_Attack"},
    SCRIPT_GUIDS["boss"]: {
        "attackSound": "Boss_Attack_Scythe",
        "skillCastSound": "Boss_Skill_Cast",
    },
}
scene_expected = {
    SCRIPT_GUIDS["player"]: 1,
    SCRIPT_GUIDS["monster1"]: 3,
    SCRIPT_GUIDS["monster2"]: 3,
    SCRIPT_GUIDS["monster3"]: 5,
    SCRIPT_GUIDS["monster4"]: 2,
    SCRIPT_GUIDS["boss"]: 1,
}

bind_components(ROOT / "Scenes" / "SampleScene.unity", scene_bindings, scene_expected)
bind_components(
    ROOT / "prefab" / "Player.prefab",
    {SCRIPT_GUIDS["player"]: player_fields},
    {SCRIPT_GUIDS["player"]: 1},
)
bind_components(
    ROOT / "prefab" / "Bosseffect.prefab",
    {SCRIPT_GUIDS["effect"]: {"skillSound": "Boss_Skill_PortalStrike"}},
    {SCRIPT_GUIDS["effect"]: 1},
)
print("Audio GUIDs:")
for name in NAMES:
    print(f"  {name}: {GUIDS[name]}")
