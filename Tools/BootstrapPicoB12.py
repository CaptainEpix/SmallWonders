"""Bounded first PICO bootstrap. Run with Small Wonders CLOSED, from this workspace.
Reuses the verified sibling CupToss package repair without changing that reference.
The embedded vendor directory is local/generated; provenance hashes are retained.
"""
import hashlib, json, os, shutil
from pathlib import Path

root = Path(__file__).resolve().parents[1]
reference = root.parent / "CupToss"
evidence = root / "Evidence/B12"
evidence.mkdir(parents=True, exist_ok=True)

def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            h.update(block)
    return h.hexdigest()

def files(base):
    return {str(p.relative_to(base)).replace("\\", "/"): digest(p)
            for p in sorted(base.rglob("*")) if p.is_file()}

baseline = evidence / "preservation-before.json"
if not baseline.exists():
    result = {"acceptedCommit": "9370c83", "core": files(root / "Assets/SmallWonders/Core"),
              "desktop": files(root / "Assets/SmallWonders/Desktop"),
              "desktopScene": digest(root / "Assets/SmallWonders/Scenes/Laboratory.unity"),
              "cupToss": {part: files(reference / part) for part in ("Assets", "ProjectSettings", "Packages")}}
    baseline.write_text(json.dumps(result, indent=2), encoding="utf-8")

src = reference / "Packages/com.bytedance.pico.spatialadapter"
dst = root / "Packages/com.bytedance.pico.spatialadapter"
assert json.loads((src / "package.json").read_text())["version"] == "6.3.0"
assert (src / "UNITY-6.6-COMPATIBILITY.md").is_file()
source_hashes = files(src)
if dst.exists():
    if files(dst) != source_hashes:
        raise SystemExit("Existing embedded package differs; refusing to overwrite it")
else:
    shutil.copytree(src, dst)
assert files(dst) == source_hashes
(evidence / "spatialadapter-vendor-provenance.json").write_text(json.dumps({
    "upstreamCommit": "a4010e79840d27b66e1dc564784217f7a1ea6654", "version": "6.3.0",
    "source": str(src), "compatibilityRepair": "UNITY-6.6-COMPATIBILITY.md", "files": source_hashes}, indent=2), encoding="utf-8")

manifest = root / "Packages/manifest.json"
data = json.loads(manifest.read_text(encoding="utf-8-sig"))
pins = {
    "com.bytedance.pico.xr": "https://github.com/Pico-Developer/PICO-Unity-SDK.git?path=/XR#a4010e79840d27b66e1dc564784217f7a1ea6654",
    "com.bytedance.pico.spatialadapter": "https://github.com/Pico-Developer/PICO-Unity-SDK.git?path=/SpatialAdapter#a4010e79840d27b66e1dc564784217f7a1ea6654",
    "com.bytedance.pico.mcp-extensions": "https://github.com/Pico-Developer/Unity-MCP-Extensions.git#7c473b1f66052d17d3c0aaf11553de6189e953dd",
    "com.plattar.unitygltf": "https://github.com/Pico-Developer/gltf-exporter.git?path=package/com.plattar.unitygltf#513adabe051d098b5d25b99e840fe9684e135e5e",
    "com.unity.ai.assistant": "2.21.0-pre.2",
    "com.unity.xr.management": "4.6.1",
    "com.unity.xr.interaction.toolkit": "3.6.1",
    "com.unity.xr.hands": "1.7.3",
}
for key, value in pins.items():
    if key in data["dependencies"] and data["dependencies"][key] != value:
        raise SystemExit("Unexpected existing dependency; refusing to replace: " + key)
data["dependencies"].update(pins)
stage = manifest.with_suffix(".b12.tmp")
stage.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
json.loads(stage.read_text())
os.replace(stage, manifest)
assert all(json.loads(manifest.read_text())["dependencies"][k] == v for k, v in pins.items())
print("B1.2 bootstrap: immutable SDK pins merged; verified repaired SpatialAdapter copied; no Core/Desktop/CupToss changes")
