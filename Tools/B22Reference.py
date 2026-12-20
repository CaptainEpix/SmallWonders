"""Verify the pinned owner-supplied research ZIP outside Unity. Run from Git root."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import zipfile

archive = Path(sys.argv[1])
digest = hashlib.sha256(archive.read_bytes()).hexdigest()
if digest != "a73e01b577cd1fbeaaf6fcd69accf15b5341ae34520b8723c51a06f78d01adfe":
    raise ValueError("Expected the reviewed B21 planner reference archive")
print("Archive SHA256", digest, flush=True)
prefix = "SmallWonders_Unity_Handoff/Portable/SocialPlanner/"
nunit, = Path("Library/PackageCache").glob("com.unity.ext.nunit@*/net472/unity-custom/nunit.framework.dll")
with zipfile.ZipFile(archive) as z, tempfile.TemporaryDirectory() as folder:
    if z.testzip():
        raise ValueError("Archive CRC error")
    root = Path(folder)
    for part in ("Lab","Tests","Runtime"):
        (root / part).mkdir()
    def copy(name):
        (root / name).write_bytes(z.read(prefix + name))
    scripts = ["test_policy","test_continuity","generate_policy_parity","generate_continuity_parity"]
    for name in scripts + ["planner","opportunity_policy","continuity_policy","experiment","continuity_experiment"]:
        copy("Lab/" + name + ".js")
    for name in scripts:
        subprocess.run(["node","Lab/" + name + ".js"], cwd=root, check=True, stdout=subprocess.DEVNULL)
    for name in ("EXPERIMENT_RESULTS.json","CONTINUITY_RESULTS.json","policy_parity_vectors.json",
                 "continuity_parity_vectors.json","Tests/ContinuityPolicyParityTests.cs","Tests/OpportunityPolicyParityTests.cs"):
        original = z.read(prefix + name)
        generated = (root / name).read_bytes()
        if generated != original:
            if not name.endswith(".json") or json.loads(original) != json.loads(generated):
                raise ValueError(name)
            print("JSON equivalent", name)
        else:
            print("Byte identical", name)
    for name in ("SocialPlanner","SocialOpportunityPolicy","SocialContinuityPolicy"):
        copy("Runtime/" + name + ".cs")
    copy("Tests/SocialContinuityTests.cs")
    (root / "nunit.framework.dll").write_bytes(nunit.read_bytes())
    (root / "Reference.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType></PropertyGroup>
<ItemGroup><Reference Include="nunit.framework"><HintPath>nunit.framework.dll</HintPath></Reference></ItemGroup>
</Project>""")
    (root / "Program.cs").write_text("""
using System;
using System.Reflection;
using NUnit.Framework;
foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
foreach (var test in type.GetMethods()) {
    if (test.GetCustomAttribute<TestAttribute>() == null) continue;
    test.Invoke(Activator.CreateInstance(type), null);
    Console.WriteLine("PASS " + type.Name + "." + test.Name);
}
""")
    sys.stdout.flush()
    subprocess.run(["dotnet","run","-c","Release"], cwd=root, check=True)
