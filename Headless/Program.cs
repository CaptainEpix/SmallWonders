using System;
using System.IO;
using SmallWonders.Core;
class Program
{
    static int Main(string[] args)
    {
        try {
            var r=new Pcg32(42,54); foreach(uint n in new uint[]{0xa15c02b7,0x7b47f409,0xba1d3330,0x83d2f293,0xbfa4784b,0xcbed606e}) if(n!=r.Next()) throw new Exception("PCG vector");
            var cat=Catalog.Load(File.ReadAllText("Assets/SmallWonders/Content/Resources/actions.txt"));
            string first=Run(cat), second=Run(cat); if(first!=second) throw new Exception("Replay mismatch");
            Console.WriteLine("B0 PASS: PCG published vector, validated definitions, 1000 fixed ticks replay. hash="+first+" config="+cat.SourceHash); return 0;
        } catch(Exception e) { Console.Error.WriteLine(e);return 1; }
    }
    static string Run(Catalog cat) { var c=new ClockContract(); var r=new Pcg32(42,54); for(int i=0;i<1000;i++){c.Step();r.Next();} return new BootstrapSnapshot(c,r,cat.SourceHash).Hash; }
}
