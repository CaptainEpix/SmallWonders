"""Copy the installed official runner, normalizing only its template's CRLF.

The shipped parser expects LF in its Markdown code fence. Installed tooling stays
untouched; copied script bytes must match the installed originals.
"""
import hashlib
import json
import shutil
from pathlib import Path

root = Path(__file__).resolve().parents[1]
source = Path.home() / ".codex/plugins/cache/pico-xr/pico-general-agentic-tools/1.0.0/skills/pico-app-performance-check"
destination = root / "Evidence/Raw/B12-performance-runner"
for part in ("scripts", "assets"):
    shutil.copytree(source / part, destination / part, dirs_exist_ok=True)
template = destination / "assets/performance-summary-template.md"
template.write_bytes(template.read_bytes().replace(b"\r\n", b"\n"))
hashes = {}
for original in (source / "scripts").rglob("*"):
    if original.is_file():
        copied = destination / original.relative_to(source)
        assert original.read_bytes() == copied.read_bytes(), "Runner source must remain unchanged"
        hashes[original.relative_to(source).as_posix()] = hashlib.sha256(original.read_bytes()).hexdigest()
(root / "Evidence/B12/performance-runner-provenance.json").write_text(json.dumps({
    "source": str(source), "copy": str(destination), "scriptHashes": hashes,
    "onlyChange": "Normalize CRLF to LF in assets/performance-summary-template.md"
}, indent=2), encoding="utf-8")
print(destination / "scripts/performance-check.mjs")
