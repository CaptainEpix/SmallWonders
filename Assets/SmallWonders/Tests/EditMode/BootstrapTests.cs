using NUnit.Framework;
using SmallWonders.Core;
using System.IO;
namespace SmallWonders.Tests
{
    public class BootstrapTests
    {
        [Test] public void PcgReferenceVector() { var r=new Pcg32(42,54); foreach(uint n in new uint[]{0xa15c02b7,0x7b47f409,0xba1d3330,0x83d2f293,0xbfa4784b,0xcbed606e}) Assert.AreEqual(n,r.Next()); }
        [Test] public void SmokeReplay() { Assert.AreEqual(Run(),Run()); }
        string Run() { var cat=Catalog.Load(File.ReadAllText("Assets/SmallWonders/Content/Resources/actions.txt")); var c=new ClockContract(); var r=new Pcg32(42,54); for(int i=0;i<1000;i++){ c.Step();r.Next(); } return new BootstrapSnapshot(c,r,cat.SourceHash).Hash; }
        [Test] public void RejectMalformedDefinition() { Assert.Throws<System.FormatException>(()=>Catalog.Load("broken")); }
    }
}
