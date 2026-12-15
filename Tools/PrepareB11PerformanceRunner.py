"""Copy the official runner unchanged; normalize only its CRLF Markdown template."""
import hashlib,json,shutil
from pathlib import Path
p=Path(__file__).resolve().parents[1]
source=Path.home()/'.codex/plugins/cache/pico-xr/pico-general-agentic-tools/1.0.0/skills/pico-app-performance-check'
destination=p/'Evidence/Raw/B11-performance-runner'
for part in ('scripts','assets'):shutil.copytree(source/part,destination/part,dirs_exist_ok=True)
template=destination/'assets/performance-summary-template.md';template.write_bytes(template.read_bytes().replace(b'\r\n',b'\n'))
hashes={}
for original in (source/'scripts').rglob('*'):
 if original.is_file():
  copied=destination/original.relative_to(source);assert original.read_bytes()==copied.read_bytes();hashes[original.relative_to(source).as_posix()]=hashlib.sha256(original.read_bytes()).hexdigest()
(p/'Evidence/B11/performance-runner-provenance.json').write_text(json.dumps({'source':str(source),'copy':str(destination),'scriptHashes':hashes,'onlyChange':'Normalize CRLF to LF in assets/performance-summary-template.md'},indent=2))
print(destination/'scripts/performance-check.mjs')
