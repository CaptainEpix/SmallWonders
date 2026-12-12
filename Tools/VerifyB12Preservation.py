"""Compare the accepted source/reference snapshot with the current workspace."""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / "Evidence/B12"
before = json.loads((evidence / "preservation-before.json").read_text(encoding="utf-8-sig"))

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def files(base):
    return {p.relative_to(base).as_posix(): digest(p)
            for p in sorted(base.rglob("*")) if p.is_file()}

after = {"core": files(root / "Assets/SmallWonders/Core"),
         "desktop": files(root / "Assets/SmallWonders/Desktop"),
         "desktopScene": digest(root / "Assets/SmallWonders/Scenes/Laboratory.unity"),
         "cupToss": {part: files(root.parent / "CupToss" / part)
                     for part in ("Assets", "ProjectSettings", "Packages")}}
checks = {name: before[name] == after[name] for name in after}
report = {"acceptedCommit": before["acceptedCommit"], "unchanged": checks,
          "passed": all(checks.values()), "current": after}
(evidence / "preservation-after.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps({"unchanged": checks, "passed": report["passed"]}))
raise SystemExit(0 if report["passed"] else 1)
