"""Scope the copied Android SDK scene validator to its Android target.

Run after the first-time vendor bootstrap. Never writes the sibling Cup Toss.
The preview DLL's Windows importer flag is handled by DesktopPluginPolicy.cs.
"""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
relative = Path("Scripts/Editor/SceneValidator.cs")
source = root.parent / "CupToss/Packages/com.bytedance.pico.spatialadapter" / relative
target = root / "Packages/com.bytedance.pico.spatialadapter" / relative
original = source.read_text(encoding="utf-8-sig")
needle = "public void OnProcessScene(Scene scene, BuildReport report)\n        {"
assert original.count(needle) == 1, "Unexpected pinned vendor validator"
repaired = original.replace(needle, needle + "\n            // Small Wonders B1.2: this PICO validator does not apply to desktop scenes.\n            if (UnityEditor.EditorUserBuildSettings.activeBuildTarget != UnityEditor.BuildTarget.Android) return;")
current = target.read_text(encoding="utf-8-sig")
if current not in (original, repaired):
    raise SystemExit("Unrecognized existing validator repair; refusing replacement")
if current != repaired:
    target.write_text(repaired, encoding="utf-8")
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
dll = Path("Scripts/Standalone/ByteDance.PICO.SpatialAdapter.Runtime.dll")
report = {"repair": "Android-only scene validation; exclude Editor-dependent preview DLL from Win64 using project importer policy",
          "source": str(source), "target": str(target), "referenceValidatorSha256": sha(source),
          "repairedValidatorSha256": sha(target),
          "previewDllUnchanged": sha(root.parent / "CupToss/Packages/com.bytedance.pico.spatialadapter" / dll) == sha(root / "Packages/com.bytedance.pico.spatialadapter" / dll)}
(root / "Evidence/B12/desktop-compatibility.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps(report))
