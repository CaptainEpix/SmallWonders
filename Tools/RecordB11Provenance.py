"""Archive final build metadata and hashes without editing the accepted references."""
import hashlib,json,shutil,zipfile
from pathlib import Path
p=Path(__file__).resolve().parents[1];out=p/'Evidence/B11/Builds';out.mkdir(exist_ok=True)
sha=lambda f:hashlib.file_digest(f.open('rb'),'sha256').hexdigest()
artifacts={}
for folder,binary,provenance in [('B11-Desktop','SmallWonders.exe','SmallWonders.provenance.json'),('PicoB11','SmallWonders-B11.apk','SmallWonders-B11.provenance.json')]:
 f=p/'Builds'/folder/binary;artifacts[folder]={'path':str(f),'bytes':f.stat().st_size,'sha256':sha(f)}
 for name in [binary+'.build.json',provenance]:shutil.copyfile(f.parent/name,out/name)
files=sorted(f for f in (p/'Assets/SmallWonders').rglob('*') if f.is_file())+[p/'Packages/manifest.json',p/'Packages/packages-lock.json',p/'ProjectSettings/ProjectSettings.asset',p/'ProjectSettings/ProjectVersion.txt']
sources={f.relative_to(p).as_posix():sha(f) for f in files}
desktopFiles={f.relative_to(p/'Builds/B11-Desktop').as_posix():sha(f) for f in (p/'Builds/B11-Desktop').rglob('*') if f.is_file() and not f.name.startswith('.unity-pipeline') and f.suffix not in ('.json','.log')}
with zipfile.ZipFile(p/'Builds/PicoB11/SmallWonders-B11.apk') as archive:
 libs=[{'path':x.filename,'uncompressedBytes':x.file_size,'crc32':f'{x.CRC:08x}'} for x in archive.infolist() if x.filename.startswith('lib/') and x.filename.endswith('libil2cpp.so')]
assert any(x['path']=='lib/arm64-v8a/libil2cpp.so' for x in libs)
report={'core':'b11.0','definitions':'e5b17b6d9eeb41ea8beea7f5755f96c4b01083cb0dfb40a71c0e223cd6c2a05a','editor':'6000.6.12f1','androidPackage':'com.spaceprogram.smallwonders.b11','version':'0.2.0','versionCode':110,'artifacts':artifacts,'desktopFiles':desktopFiles,'androidIl2cppLibraries':libs,'sources':sources}
(out/'manifest.json').write_text(json.dumps(report,indent=2));print(json.dumps(artifacts,indent=2))
