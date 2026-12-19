from pathlib import Path
import json, statistics as st, csv
from collections import Counter

root=Path('Evidence/B21')
read=lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
def get(group,mode):
    rows={}
    for p in (root/group/mode).glob('*.json'):
        for a in read(p):
            rows[a['seed'],a['name']]=a
    assert len(rows)==80
    return rows

names=['Pip','Tern','Moss','Wren']
assert read(root/'repro/metrics.json')['runs']==read(Path('Evidence/B2/Measurements/metrics.json'))['runs']
for mode,path in [('b11','B11/After'),('b2','B2/Measurements')]:
    raw=get('dev',mode)
    for r in read(Path('Evidence')/path/'metrics.json')['runs']:
        assert raw[r['seed'],'Pip']['hash']==r['hash']
def metrics(a):
    out={k:a.get(k,0) for k in 'desire none eligible skipped attempt accepted refused completed received interrupted episodes prolonged relief foodMin restMin criticalFood criticalRest fallback project discoveries skill memories'.split()}
    out.update(mean=a['sum']/576000,low=a['low']/576,below500=a['below500']/576,longestSeconds=a['longest']/4,
        leisure=a['leisure']/576,contacts=a['completed']+a['received'],initPer100=100*a['attempt']/a['decisions'],
        affinitySum=sum(a['affinity']),familiaritySum=sum(a['familiarity']))
    out['acceptPct']=100*out['accepted']/out['attempt'] if out['attempt'] else 0
    out['pending']=out['accepted']-out['completed']-out['interrupted']
    out['meanEpisodeSeconds']=sum(a['spans'])/4/max(1,a['episodes'])
    for f in ['Explore','Experiment','Practice','Chat','Quiet','Relax','Idle','Eat','Rest']:
        out[f]=a['ticks'].get(f,0)/576
        out[f+'Interruptions']=a['cancels'].get(f,0)
        out[f+'MeanSeconds']=a['duration'].get(f,0)/4/max(1,a['ends'].get(f,0)+a['cancels'].get(f,0))
    return out

summary=[]
for group in ['dev','hold','corrected','confirmation']:
    base=get('dev' if group=='corrected' else group,'b2')
    for folder in sorted((root/group).iterdir()):
        data=get(group,folder.name)
        for name in names:
            pairs=[(k[0],metrics(base[k]),metrics(data[k])) for k in sorted(base) if k[1]==name]
            for key in pairs[0][1]:
                values=[b[key] for i,a,b in pairs]
                diff=[b[key]-a[key] for i,a,b in pairs]
                summary.append([group,folder.name,name,key,st.mean(values),st.mean(diff),2.093*st.stdev(diff)/20**.5,
                    min(diff),pairs[diff.index(min(diff))][0],max(diff),pairs[diff.index(max(diff))][0]])
            def total(key):return sum(b[key] for i,a,b in pairs)
            print(group,folder.name,name,*[round(total(k)/20,2) for k in ['mean','low','longestSeconds','prolonged','contacts','Chat','Quiet','Relax','leisure','discoveries']], 'attempt/accept/decline/end/interruption',*[total(k) for k in ['attempt','accepted','refused','completed','interrupted']])
            assert all(b['criticalFood']==b['criticalRest']==b['fallback']==0 and b['project']==1 for i,a,b in pairs)
with (root/'paired.csv').open('w',newline='') as f:
    w=csv.writer(f);w.writerow(['split','policy','person','metric','mean','deltaVsB2','margin95','minDelta','minSeed','maxDelta','maxSeed']);w.writerows(summary)
with (root/'blockers.csv').open('w',newline='') as f:
    w=csv.writer(f);w.writerow(['person','observations','bit','inclusive','alone'])
    for name in names:
        masks=sum((Counter(a['masks']) for (seed,n),a in get('dev','b2').items() if n==name),Counter())
        for i in range(11):
            bit=1<<i
            w.writerow([name,sum(masks.values()),bit,sum(n for k,n in masks.items() if int(k)&bit),masks[str(bit)]])

