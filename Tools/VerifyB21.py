"""Verify the pinned local baseline and independently produced B2.1 player results."""
from pathlib import Path
import hashlib
import json
import sys
import xml.etree.ElementTree as ET

e=Path('Evidence/B21')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
if '--baseline' in sys.argv:
    files=read(e/'baseline.json')
    for record in files:
        p=Path(record['Path'])
        if p.name=='Checkpoint.cs':p=e/'B2-Checkpoint.cs.txt'
        assert sha(p)==record['Hash'].lower(),record['Path']
    print('B2 files unchanged',len(files))
else:
    for n in [1200,6000]:
        name=f'replay-{n}.json'
        fixture=read(e/name)
        assert fixture==read(Path('Assets/SmallWonders/Content/Resources/B21')/name)
        assert fixture['ExpectedHash'] in (e/'replay-log.txt').read_text()
        for folder in ['Desktop','Android']:
            r=read(e/folder/name)
            assert r['passed'] and r['ticks']==n and r['il2cpp']==(folder=='Android')
            assert r['core']==fixture['CoreVersion'] and r['definitions']==fixture['Definitions']
            assert r['actual']==r['expected']==fixture['ExpectedHash']
        print(n,fixture['ExpectedHash'])
    for folder in ['Desktop','Android']:
        report=read(next((e/folder).glob('*.build.json')))
        assert report['result']=='Succeeded' and report['errors']==0
        artifact=Path(report['path'])
        print(folder,artifact.stat().st_size,sha(artifact))
    assert read(e/'Android/runtime.json')['xrRunning']
    assert all(t['result']=='PASS' for t in read(e/'headless-all.json')['results'])
    assert all(t['seconds']<60 and max(t['episodes'])<=32 for t in read(e/'performance.json')['results'])
    for mode in ['EditMode','PlayMode']:
        result=ET.parse(e/(mode+'.xml')).getroot()
        assert result.get('result')=='Passed' and int(result.get('passed'))>0
    print('B2.1 retained proofs verified')
