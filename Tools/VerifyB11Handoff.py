"""Verify retained handoff evidence; this does not regenerate or bless reference hashes."""
import hashlib,json,xml.etree.ElementTree as ET
from pathlib import Path
p=Path(__file__).resolve().parents[1];e=p/'Evidence/B11'
read=lambda path:json.loads(path.read_text(encoding='utf-8-sig'))
checks={}
for mode,count in [('edit',20),('play',1)]:
 root=ET.parse(e/f'Unity-final-{mode}.xml').getroot();checks[f'Unity {mode}']=root.attrib['result']=='Passed' and int(root.attrib['passed'])==count and int(root.attrib['failed'])==0
for client in ['Desktop-Mono-final-a','Android-visible-first']:
 for ticks in [1200,6000]:
  proof=read(e/client/f'replay-{ticks}.json');fixture=read(e/f'Reference/replay-{ticks}.json')
  checks[f'{client} {ticks}']=proof['passed'] and proof['actual']==fixture['ExpectedHash'] and proof['definitions']==fixture['Definitions'] and proof['core']==fixture['CoreVersion']
for folder,expected in [('Android-labels-only',(True,False,False)),('Android-footprint-only',(False,True,False)),('Android-diagnostics-only',(False,False,True)),('Android-final-clean',(False,False,False))]:
 runtime=read(e/folder/'runtime.json');c=json.loads(runtime['anchor']);checks[folder]=tuple(c[k] for k in ('labels','frame','diagnostics'))==expected and c['activitySpeed']==1 and runtime['xrRunning'] and runtime['population']==4 and runtime['fallBacks']==0
for mode in ['Desktop','Android']:
 result=read(e/'Builds'/('SmallWonders.exe.build.json' if mode=='Desktop' else 'SmallWonders-B11.apk.build.json'));checks[mode+' build']=result['result']=='Succeeded' and result['errors']==0
manifest=read(e/'Builds/manifest.json')
for name,artifact in manifest['artifacts'].items():checks[name+' hash']=hashlib.file_digest(Path(artifact['path']).open('rb'),'sha256').hexdigest()==artifact['sha256']
checks['installed APK hash']=manifest['artifacts']['PicoB11']['sha256'] in (e/'installed-apk-sha256.txt').read_text()
video=read(e/'video-capture-result.json');checks['actual video']=video['tool_status']=='SUCCESS' and video['data']['videoFrameCount']>0 and 28.5<=video['data']['actualDurationSec']<=31.5
checks['preservation']=all(read(e/'preservation-after.json')[k] for k in ['allReferenceBuildsUnchanged','allCupTossUnchanged','allHistoricalFilesUnchanged'])
after=read(e/'After/metrics.json');checks['20-seed outcomes']=len(after['runs'])==20 and all(r['fallbacks']==0 and r['project']==3 for r in after['runs']);checks['unmet-purpose quiet']=all(a['quietUnmetPurpose']==0 for a in after['aggregate'])
report={'checks':checks,'passed':all(checks.values()),'note':'Independent replay execution is retained in CLI result files; this script validates the retained proofs and artifacts without updating expected values.'}
(e/'handoff-checks.json').write_text(json.dumps(report,indent=2));print(json.dumps(report,indent=2));assert report['passed']
