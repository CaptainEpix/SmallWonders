"""Preserve the accepted behavioral source/replays and reference artifact hashes."""
import hashlib
import json
import subprocess
from pathlib import Path

root = Path(__file__).resolve().parents[1]
revision = "bcc48b5"
frozen = root / "Historical/B12"
evidence = root / "Evidence/B11"
evidence.mkdir(parents=True, exist_ok=True)
names = subprocess.check_output(["git", "ls-tree", "-r", "--name-only", revision], cwd=root, text=True).splitlines()
selected = [n for n in names if n.startswith(("Assets/SmallWonders/Core/", "Assets/SmallWonders/Validation/", "Headless/")) or n == "Assets/SmallWonders/Content/Resources/actions.txt" or (n.startswith("Evidence/") and "replay" in n.lower() and n.endswith(".json"))]
hashes = {}
for name in selected:
    content = subprocess.check_output(["git", "show", revision+":"+name], cwd=root)
    target = frozen / name
    target.parent.mkdir(parents=True, exist_ok=True)
    if target.exists() and target.read_bytes() != content:
        raise SystemExit("Frozen reference differs: "+name)
    target.write_bytes(content)
    hashes[name] = hashlib.sha256(content).hexdigest()
(frozen / "SOURCE.json").write_text(json.dumps({"acceptedRevision": revision, "core": "b1.1", "definitions": "b5cac89138e0c9db386d9aff816cb5370f1a821a249d93386d9ced30f950dbaa", "files": hashes}, indent=2))
manifest = evidence / "reference-artifacts-before.json"
if not manifest.exists():
    artifacts = {}
    for relative in ("Builds/Desktop", "Builds/B12-Desktop", "Builds/PicoB12"):
        for path in sorted((root / relative).rglob("*")):
            if path.is_file(): artifacts[path.relative_to(root).as_posix()] = hashlib.file_digest(path.open("rb"), "sha256").hexdigest()
    manifest.write_text(json.dumps({"acceptedRevision": revision, "artifacts": artifacts}, indent=2))
print("Frozen", len(hashes), "accepted source/fixture files; reference build hashes retained")
