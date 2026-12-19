import json
from pathlib import Path
from statistics import mean, stdev

root = Path(__file__).resolve().parents[1] / 'Evidence'
data = [json.loads((root / name / 'metrics.json').read_text()) for name in ('B11/After','B2/OriginalTags','B2/Measurements')]
assert all([r['seed'] for r in d['runs']] == list(range(1,21)) and d['cycles']==10 for d in data)


def value(a, key):
    if key == 'companionship':
        return a['meanNeeds'][3]
    if key == 'leisure':
        return 100*a['intentionalLeisure']
    return 100*a['actions'].get(key,0)/a['ticks']


lines = ['# Matched activity and motivation','',
         'Each cell is a percentage of active ticks, except companionship which is mean satisfaction out of 100. Paired change compares B2 with B1.1 in percentage points across 20 seeds. The interval uses the paired standard error and t(19) = 2.093. It is descriptive, with no adjustment for multiple comparisons.','',
         '|Person|Measure|B1.1|B2 original tags|B2|Paired change ± 95% margin|','|---|---|---:|---:|---:|---:|']
chart = []
for i,agent in enumerate(data[0]['aggregate']):
    name=agent['name']
    for key in ('quiet-sit','relax','chat','practice','idle','leisure','companionship'):
        values = [[value(r['agents'][i],key) for r in d['runs']] for d in data]
        diff = [y-x for x,y in zip(values[0],values[2])]
        lines.append(f'|{name}|{key}|'+''.join(f'{mean(v):.2f}|' for v in values)+f'{mean(diff):+.2f} ± {2.093*stdev(diff)/len(diff)**.5:.2f}|')
        if (name,key) in [('Tern','quiet-sit'),('Moss','relax')]:
            chart.append((name + (' · quiet sitting' if key=='quiet-sit' else ' · communal relaxation'),[mean(v) for v in values]))
(root/'B2/comparison.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
html = """<!doctype html><html><meta charset="utf-8"><style>
body{font:14px var(--font-sans);color:var(--foreground);margin:0}
section{margin:12px 0 20px}small{color:var(--muted-foreground)}
div{display:grid;grid-template-columns:105px 1fr 58px;gap:8px;align-items:center;margin:7px 0;font-variant-numeric:tabular-nums}
i{height:11px;display:block;border-radius:2px}span{text-align:right}
</style><body><small>Share of active time · 20 matched seeds × 10 cycles · 0–50% scale</small>"""
for name,values in chart:
    html+=f'<section><b>{name}</b>'
    for label,v,color in zip(('B1.1','B2 original tags','B2'),values,('chart-3','chart-2','chart-1')):
        html+=f'<div>{label}<i style="width:{2*v:.2f}%;background:var(--{color})"></i><span>{v:.2f}%</span></div>'
    html+='</section>'
(root/'B2/activity.html').write_text(html+'</body></html>',encoding='utf8')
