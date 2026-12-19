"""Attach the same counters to a disposable copy of the B1.1 reference."""
from pathlib import Path
import subprocess
import shutil

p=Path("Logs/B21Reference")
p.mkdir(exist_ok=True)
for f in Path("Evidence/B11/After/CoreSource").glob("*.cs"):
    shutil.copy(f,p/f.name)
file=p/"Simulation.cs"
s=file.read_text().replace("sealed class Simulation","sealed partial class Simulation")
s=s.replace("if(selected!=null)TryBegin","AuditDecision(a,selected,emergency);if(selected!=null)TryBegin")
s=s.replace("long id=NextId++;foreach(long resource","AuditStart(a,c);long id=NextId++;foreach(long resource")
s=s.replace("if(d.ReliefNeed>=0)a.Needs","AuditEnd(a,x,true);if(d.ReliefNeed>=0)a.Needs")
s=s.replace("x.Stage=Stage.Interrupted","AuditEnd(a,x,false);x.Stage=Stage.Interrupted")
file.write_text(s)
s=Path("Headless/Social.cs").read_text().replace("partial void","void")
s=s.replace("!Visible(a,b.Cell,5)","false").replace("b.Life.Bonds[a.Id].Affinity< -500","false")
s=s.replace("policy==\"tags\"","true")
s=s[:s.index("{Experiment=policy")]+s[s.index(";\n                    s.rows"):]
s=s[:s.index("r.discoveries=")]+s[s.index("                    }\n                    string dir="):]
(p/"Social.cs").write_text(s)
(p/"Program.cs").write_text('using SmallWonders.Core; Simulation.Study(null,new[]{"social","1","b11"});')
(p/"Study.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>')
subprocess.run(["dotnet","run","--project",str(p),"-c","Release"],check=True)
