"""Audit retained B1.2 results and assemble a reproducible local handoff manifest."""
import hashlib
import json
import shutil
import struct
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / "Evidence/B12"
def read(name):
    return json.loads((evidence / name).read_text(encoding="utf-8-sig"))
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

builds = {}
for name, relative in {"android": "Builds/PicoB12/SmallWonders-B12.apk", "desktop": "Builds/B12-Desktop/SmallWonders.exe"}.items():
    artifact = root / relative
    summary = json.loads(Path(str(artifact)+".build.json").read_text())
    assert summary["result"] == "Succeeded" and summary["errors"] == 0
    provenance = artifact.with_suffix(".provenance.json")
    shutil.copyfile(Path(str(artifact)+".build.json"), evidence / (name+"-final.build.json"))
    shutil.copyfile(provenance, evidence / (name+"-final.provenance.json"))
    builds[name] = {"path": relative, "bytes": artifact.stat().st_size, "sha256": sha(artifact), "build": summary}
assert builds["android"]["sha256"] == (evidence / "installed-apk-sha256.txt").read_text(encoding="utf-8-sig").split()[0]
assert not (root / "Builds/B12-Desktop/SmallWonders_Data/Managed/ByteDance.PICO.SpatialAdapter.Runtime.dll").exists()

tests = {}
for label, filename, count in [("originalEditMode", "editmode-regression.json", 10), ("spatialMapping", "mapping-tests-final.json", 3), ("originalPlayMode", "playmode-regression.json", 1)]:
    result = read(filename)
    assert result["status"] == "completed" and result["summary"]["passed"] == count and result["summary"]["failed"] == 0
    tests[label] = result["summary"]
assert all(r["result"] == "PASS" for r in read("headless-all.json")["results"])

replays = []
for ticks in (1200, 6000):
    proof = read(f"Android-final-observation-b/replay-{ticks}.json")
    assert proof["platform"] == "Android" and proof["il2cpp"] and proof["passed"] and proof["actual"] == proof["expected"]
    replays.append(proof)
live = read("replay-android-live.json")
assert "Replay PASS "+live["ExpectedHash"] in (evidence / "headless-replay-android-live.txt").read_text(encoding="utf-8-sig")
mono = read("Desktop-Mono/seed42-tick512-replay.json")
assert "Replay PASS "+mono["ExpectedHash"] in (evidence / "headless-replay-desktop-mono.txt").read_text(encoding="utf-8-sig")
a, b = (read(f"Android-final-observation-{letter}/runtime.json") for letter in "ab")
assert b["tick"] > a["tick"] and all(r["population"] == 4 and r["fallBacks"] == 0 and r["xrRunning"] and json.loads(r["anchor"])["activitySpeed"] == 1 for r in (a,b))
assert read("preservation-after.json")["passed"]

images = []
for filename, diagnostic in [("settlement-final-default-front.png", "runtime-default-front.json"), ("settlement-final-close-front.png", "runtime-close-front.json"), ("settlement-final-down.png", "runtime-down.json")]:
    path = evidence / filename
    header = path.read_bytes()[:24]
    assert header[:8] == b"\x89PNG\r\n\x1a\n"
    width,height = struct.unpack(">II", header[16:24])
    runtime = read(diagnostic)
    images.append({"path": filename, "width": width, "height": height, "sha256": sha(path), "nearbyRuntimeTick": runtime["tick"], "eyePosition": runtime["eyePosition"], "eyeEuler": runtime["eyeEuler"]})

runtime_sources = {}
for folder in ("Core", "Desktop", "Spatial"):
    for path in (root / "Assets/SmallWonders" / folder).rglob("*"):
        if path.is_file(): runtime_sources[path.relative_to(root).as_posix()] = sha(path)
source_manifest = evidence / "handoff-source-manifest.json"
if source_manifest.exists():
    assert json.loads(source_manifest.read_text(encoding="utf-8-sig")) == runtime_sources, "Adapter/core sources changed after the retained handoff; rerun verification for the new work"
else:
    source_manifest.write_text(json.dumps(runtime_sources, indent=2), encoding="utf-8")
summary = {"milestone": "B1.2", "boundary": "Stop for owner review; B1.1 and B2 deferred", "builds": builds, "unityTests": tests,
           "androidStartupReplays": replays, "headlessAgreementWithAndroidLive": live, "headlessAgreementWithDesktopMono": mono,
           "normalSpeedObservation": {"from": a["tick"], "to": b["tick"], "population": b["population"], "fallbacks": b["fallBacks"], "project": b["project"], "completed": b["completed"]},
           "screenshots": images, "preservationPassed": True, "performanceAdvisory": read("performance-advisory-normalized/session.json")["result"]["status"]}
(evidence / "HANDOFF.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")
print(json.dumps({"milestone": "B1.2", "artifactAudit": "PASS", "unityTestsPassed": 14, "androidSha256": builds["android"]["sha256"], "desktopSha256": builds["desktop"]["sha256"], "liveAndroidReplayTick": live["Ticks"], "preservation": True}))
