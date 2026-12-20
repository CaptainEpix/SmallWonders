"""Run from repository root. Pass a fresh output folder and --run to reproduce."""
import csv, json, os, statistics as st, subprocess, sys
from pathlib import Path

root = Path(sys.argv[1])
trials = [(31001, ['b2','OpenIdle']), (1, ['b2','OpenIdle','Pause']), (42001, ['b2','OpenIdle','Pause'])]
if '--run' in sys.argv:
    root.mkdir(parents=True, exist_ok=False)
    os.environ['SMALL_WONDERS_EVIDENCE'] = str(root.resolve())
    def run(*args):
        subprocess.run(['dotnet','run','--project','Headless','-c','Release','--',*args], check=True)
    for ticks in (1200,6000):
        run('replay',f'Evidence/B21/replay-{ticks}.json')
    for platform in ('Desktop','Android'):
        run('replay',f'Evidence/B21/{platform}/live-replay.json')
    for test in ('all','b11','b2','b21','bench'):
        run(test)
    for start, policies in trials:
        run('b22',str(start),*policies)

for ticks in (1200,6000):
    fixture=json.loads(Path(f'Evidence/B21/replay-{ticks}.json').read_text(encoding='utf-8-sig'))
    for platform in ('Desktop','Android'):
        report=json.loads(Path(f'Evidence/B21/{platform}/replay-{ticks}.json').read_text(encoding='utf-8-sig'))
        assert report['passed'] and report['actual']==fixture['ExpectedHash']
        assert report['il2cpp']==(platform=='Android')

def save(name, rows):
    with (root/name).open('w', newline='') as f:
        w=csv.DictWriter(f, fieldnames=rows[0],lineterminator='\n')
        w.writeheader()
        w.writerows(rows)

def metrics(r):
    s=r['social']
    assert r['attempt']==len(s['events']) and s['offers']==r['accepted']+r['refused']
    assert s['inRelief']+s['outRelief']==r['relief'] and s['peak']<=32
    m={k:r[k] for k in 'attempt refused accepted completed interrupted received relief criticalFood criticalRest foodMin restMin fallback project discoveries skill prolonged'.split()}
    m.update({k:s[k] for k in 'windows eligible positive expected offers receivedOffers declinedIncoming outRelief inRelief idleSamples idleWindows unreachable afterSame afterOther peak'.split()})
    m.update(mean=r['sum']/576000, low=r['low']/576, below50=r['below500']/576,
             longest=r['longest']/4, leisure=r['leisure']/576, contacts=r['completed']+r['received'],
             affinity=sum(r['affinity']),familiarity=sum(r['familiarity']),invalid=r['attempt']-s['offers'],
             repeat=0,repeatNo=0,shortRetry=0,shortNo=0,unresolved=0)
    for family in ('Quiet','Relax','Observe','Play','Explore','Practice','Idle','Chat'):
        m[family]=r['ticks'].get(family,0)/576
    last={}
    for e in s['events']:
        gap=''
        prev=last.get(e['to'])
        if prev:
            gap=(e['tick']-prev['tick'])/4
            if prev['result']=='no':
                assert gap>=60
                m['repeat']+=1
                m['repeatNo']+=e['result']=='no'
                if gap<=240:
                    m['shortRetry']+=1
                    m['shortNo']+=e['result']=='no'
        events.append(dict(policy=p,seed=i,actor=r['name'],**e,gapSeconds=gap,prior=prev['result'] if prev else ''))
        last[e['to']]=e
        m['unresolved']+=e['result']=='yes' and e['end']=='none'
    return m

events, paired, raw = [], [], []
for start,policies in trials:
    data={}
    for p in policies:
        for i in range(start,start+20):
            rows=json.loads((root/p/f'{i}.json').read_text())
            if start!=42001 and p!='Pause':
                folder='confirmation' if start==31001 else ('dev' if p=='b2' else 'corrected')
                past=json.loads(Path(f'Evidence/B21/{folder}/{p}/{i}.json').read_text())
                assert len(rows)==len(past) and all(all(r[k]==v for k,v in old.items()) for r,old in zip(rows,past)),(p,i)
            for r in rows:
                m=metrics(r)
                data[p,i,r['name']]=m
                raw.append(dict(policy=p,seed=i,actor=r['name'],**m))
            data[p,i,'All']={k:sum(data[p,i,r['name']][k] for r in rows) for k in m}
    for a,b in zip(policies,policies[1:]):
        for name in [r['name'] for r in rows]+['All']:
            for k in m:
                x,y=([data[q,i,name][k] for i in range(start,start+20)] for q in (a,b))
                d=[v-u for u,v in zip(x,y)]
                avg=st.mean(d)
                err=2.093*st.stdev(d)/20**.5
                paired.append(dict(start=start,base=a,trial=b,actor=name,metric=k,
                    before=st.mean(x),after=st.mean(y),delta=avg,lo=avg-err,hi=avg+err,
                    minimum=min(d),minSeed=start+d.index(min(d)),maximum=max(d),maxSeed=start+d.index(max(d))))
save('pairs.csv',paired)
save('residents.csv',raw)
save('offers.csv',events)
print('80 archived runs equal, including hashes. All resident and event checks passed.')
