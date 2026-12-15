import hashlib,json
from pathlib import Path
p=Path(__file__).resolve().parents[1]
sha=lambda f:hashlib.file_digest(f.open('rb'),'sha256').hexdigest()
baseline=json.loads((p/'Evidence/B11/reference-artifacts-before.json').read_text())
results={name:sha(p/name)==expected for name,expected in baseline['artifacts'].items()}
cup=json.loads((p/'Evidence/B12/preservation-before.json').read_text())['cupToss']
cup_results={f'{group}/{name}':sha(p.parent/'CupToss'/group/name)==expected for group,files in cup.items() for name,expected in files.items()}
frozen=json.loads((p/'Historical/B12/SOURCE.json').read_text())
historical={name:sha(p/'Historical/B12'/name)==expected for name,expected in frozen['files'].items()}
report={'acceptedRevision':baseline['acceptedRevision'],'referenceBuildFiles':len(results),'cupTossFiles':len(cup_results),'historicalFiles':len(historical),'allReferenceBuildsUnchanged':all(results.values()),'allCupTossUnchanged':all(cup_results.values()),'allHistoricalFilesUnchanged':all(historical.values()),'differences':[k for data in (results,cup_results,historical) for k,v in data.items() if not v]}
(p/'Evidence/B11/preservation-after.json').write_text(json.dumps(report,indent=2))
print(json.dumps(report));assert not report['differences']
