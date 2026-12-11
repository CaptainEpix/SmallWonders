"""Render the recorded CSV measurements as a self-contained, offline HTML chart.
No third-party packages; does not run or change the simulation.
"""
import csv, json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
rows = list(csv.DictReader((root / "Evidence/cycles.csv").open()))
for row in rows:
    for key in row:
        if key != "agent":
            row[key] = int(row[key])
assert len(rows) == 20 * 10 * 4
page = r'''<!doctype html><meta charset="utf-8"><title>Small Wonders B1 measured soak</title>
<style>body{background:#102226;color:#e7eee8;font:16px system-ui;margin:36px auto;max-width:1100px}h1{color:#b6e09a}select{font:inherit;padding:8px}svg{background:#182c30;border-radius:12px;width:100%;margin:18px 0}text{fill:#d5e4dd;font:14px system-ui}.axis{stroke:#738c85}p{line-height:1.5}a{color:#b6e09a}</style>
<h1>Small Wonders · B1 soak measurements</h1><p>20 seeds × 10 activity cycles × four inhabitants. Each activity cycle is 24 minutes; this is not a biological day. Charts use actual samples from <a href="cycles.csv">cycles.csv</a>, without smoothing. Select a seed or view means. Hover points for exact values.</p>
<label>Scenario <select id="seed"><option value="0">Mean across 20 seeds</option></select></label>
<h2>Renewable food ledger</h2><p>Cumulative production and consumption, with current communal stock. Four inhabitants' demand remains below renewable supply. This plot is diagnostic, not a player objective.</p><svg id="food" viewBox="0 0 1050 350"></svg>
<h2>Time spent idle / considering</h2><p>Cumulative fraction of activity ticks by profile. This includes waiting for the next decision. Idle remains visibly present; subjective appeal and readability require owner review.</p><svg id="idle" viewBox="0 0 1050 350"></svg>
<p id="summary"></p><script>
const rows=DATA;
const select=document.getElementById('seed');for(let i=1;i<=20;i++)select.add(new Option('Seed '+i,i));
const ns='http://www.w3.org/2000/svg';
function element(svg,tag,attrs,text){const e=document.createElementNS(ns,tag);for(const [k,v] of Object.entries(attrs))e.setAttribute(k,v);if(text!==undefined)e.textContent=text;svg.append(e);return e;}
function chart(id,series,ymax,suffix){const s=document.getElementById(id);s.replaceChildren();const x=c=>70+(c-1)*100,y=v=>285-v/ymax*230;
for(let i=0;i<=5;i++){let v=ymax*i/5;element(s,'line',{x1:70,y1:y(v),x2:970,y2:y(v),stroke:'#36504d'});element(s,'text',{x:58,y:y(v)+5,'text-anchor':'end'},v.toFixed(suffix==='%'?0:0)+suffix);}
for(let c=1;c<=10;c++)element(s,'text',{x:x(c),y:310,'text-anchor':'middle'},c);element(s,'text',{x:520,y:338,'text-anchor':'middle'},'Activity cycle');
series.forEach((line,i)=>{element(s,'text',{x:70+i*220,y:28,style:'fill:'+line.color},line.name);element(s,'polyline',{points:line.values.map((v,j)=>x(j+1)+','+y(v)).join(' '),fill:'none',stroke:line.color,'stroke-width':3});line.values.forEach((v,j)=>{const point=element(s,'circle',{cx:x(j+1),cy:y(v),r:5,fill:line.color});element(point,'title',{},line.name+' · cycle '+(j+1)+': '+v.toFixed(3)+suffix);});});}
function render(){const seed=Number(select.value),data=rows.filter(r=>!seed||r.seed===seed);function mean(c,name,key){const d=data.filter(r=>r.cycle===c&&r.agent===name);return d.reduce((s,r)=>s+r[key],0)/d.length;}
const values=key=>Array.from({length:10},(_,j)=>mean(j+1,'Pip',key));chart('food',[{name:'Produced servings',color:'#b6e09a',values:values('foodProduced')},{name:'Consumed servings',color:'#e7ac72',values:values('foodConsumed')},{name:'Stock servings',color:'#81c7da',values:values('foodStock')}],80,'');
const colors=['#e7ac72','#b6e09a','#81c7da','#c1a4dc'];chart('idle',['Pip','Tern','Moss','Wren'].map((name,i)=>({name,color:colors[i],values:Array.from({length:10},(_,j)=>mean(j+1,name,'idleTicks')/((j+1)*5760)*100)})),60,'%');document.getElementById('summary').textContent=data.length+' actual agent-cycle samples shown. Food figures represent one shared ledger per world, not four separate supplies.';}
select.onchange=render;render();</script>'''
(root / "Evidence/soak-charts.html").write_text(page.replace("DATA", json.dumps(rows)), encoding="utf-8")
print("Wrote Evidence/soak-charts.html from", len(rows), "measured samples")
