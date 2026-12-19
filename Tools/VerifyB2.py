"""Check accepted artifacts and B2 proofs without regenerating any expectations."""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
e = root / "Evidence/B2"
old = root / "Evidence/B11"


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def verify_files(folder, files):
    differences = [name for name, h in files.items() if digest(folder / name) != h]
    assert not differences, differences
    return len(files)


manifest = read(old / "Builds/manifest.json")
report = dict(
    referenceBuildFiles=verify_files(root, read(old / "reference-artifacts-before.json")["artifacts"]),
    historicalFiles=verify_files(root / "Historical/B12", read(root / "Historical/B12/SOURCE.json")["files"]),
    b11DesktopFiles=verify_files(root / "Builds/B11-Desktop", manifest["desktopFiles"]),
    b11Apk=verify_files(root, {v["path"]: v["sha256"] for v in manifest["artifacts"].values() if v["path"].endswith(".apk")}),
)
print(report)
(e / "preservation.json").write_text(json.dumps(report, indent=2))
for ticks in (1200, 6000):
    name = f"replay-{ticks}.json"
    fixture = read(e / name)
    assert fixture == read(root / "Assets/SmallWonders/Content/Resources/B2" / name)
    for platform in ("Desktop", "Android"):
        proof = read(e / platform / name)
        assert proof["passed"] and proof["il2cpp"] == (platform == "Android")
        assert proof["ticks"] == ticks and proof["actual"] == proof["expected"] == fixture["ExpectedHash"]
        assert proof["definitions"] == fixture["Definitions"] and proof["core"] == fixture["CoreVersion"]
for mode, name in (("Desktop","SmallWonders.exe"), ("Android","SmallWonders-B2.apk")):
    build = read(e / mode / (name + ".build.json"))
    assert build["result"] == "Succeeded" and build["errors"] == 0 and build["core"] == "b2.0"
    print(name, digest(Path(build["path"])))
runtime = read(e / "Android/runtime.json")
assert runtime["xrRunning"] and runtime["population"] == 4 and runtime["fallBacks"] == 0
assert not any(json.loads(runtime["anchor"])[key] for key in ("frame", "labels", "diagnostics"))
assert all(test["result"] == "PASS" for test in read(e / "headless-all.json")["results"])
assert len(read(e / "Measurements/metrics.json")["runs"]) == 20
for item in read(e / "Desktop/assemblies.json"):
    assert digest(Path(item["Path"])) == item["Hash"].lower()
for platform in ("Desktop", "Android"):
    assert read(e / platform / "live-replay.json")["ExpectedHash"] in (e / "replay-checks.txt").read_text()
assert (e / "pico-clean.mp4").stat().st_size > 0 and (e / "pico-detail.mp4").stat().st_size > 0
assert int(read(e / "video.json")["streams"][0]["nb_frames"]) > 0
print("B2 retained proofs passed")
