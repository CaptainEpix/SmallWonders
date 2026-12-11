using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SmallWonders.Core
{
    public static class Units
    {
        public const int One = 1000, TicksPerSecond = 4, CycleTicks = 5760;
        public static int Clamp(int n, int lo = 0, int hi = 1000) => Math.Max(lo, Math.Min(hi, n));
        // Round nearest, ties away from zero. All scoring uses checked 64-bit products.
        public static int Div(long n, long d) { if (d <= 0) throw new ArgumentOutOfRangeException(nameof(d)); return checked((int)(n < 0 ? -((-n + d / 2) / d) : (n + d / 2) / d)); }
        public static int Mul(int a, int b) => Div(checked((long)a * b), One);
        public static string Hash(string text) { using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").ToLowerInvariant(); }
    }
    // PCG-XSH-RR 64/32 reference initialization (initstate=42, initseq=54 golden vector).
    [Serializable] public sealed class Pcg32
    {
        public ulong State, Increment;
        public Pcg32(ulong seed, ulong stream) { State = 0; Increment = unchecked((stream << 1) | 1); Next(); State = unchecked(State + seed); Next(); }
        public uint Next() { ulong old = State; State = unchecked(old * 6364136223846793005UL + Increment); uint x = (uint)(((old >> 18) ^ old) >> 27); int r = (int)(old >> 59); return (x >> r) | (x << ((-r) & 31)); }
        public int Below(int bound) { if (bound <= 0) throw new ArgumentOutOfRangeException(nameof(bound)); uint b = (uint)bound, threshold = unchecked(0u - b) % b; uint n; do { n = Next(); } while (n < threshold); return (int)(n % b); }
    }
    public enum Need { Nourishment, Rest, Security, Companionship, Purpose, Stimulation }
    public enum Stage { Proposed, Reserved, Navigate, Perform, Commit, Complete, Interrupted, Invalid, Failed }
    public enum Ownership { AtSlot, CarriedByAgent, InstalledInProject, Retired }
    [Serializable] public sealed class Definition
    {
        public string Id, Family, Target, Drive, Value, Preference, Skill;
        public int Ticks, ReliefNeed, Relief, Risk, Benefit, Challenge;
    }
    public sealed class Catalog
    {
        public const string Version = "b0.1";
        public readonly List<Definition> Actions = new List<Definition>();
        public string SourceHash { get; private set; }
        // Deliberately small authored table, not an executable scripting language.
        public static Catalog Load(string text)
        {
            var c = new Catalog(); var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var line in text.Replace("\r", "").Split('\n'))
            {
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
                var p = line.Split('|'); if (p.Length != 13 || !ids.Add(p[0])) throw new FormatException("Invalid/duplicate action: " + line);
                var d = new Definition { Id=p[0], Family=p[1], Target=p[2], Ticks=int.Parse(p[3]), ReliefNeed=int.Parse(p[4]), Relief=int.Parse(p[5]), Drive=p[6], Value=p[7], Preference=p[8], Skill=p[9], Risk=int.Parse(p[10]), Benefit=int.Parse(p[11]), Challenge=int.Parse(p[12]) };
                if (d.Ticks <= 0 || d.ReliefNeed < -1 || d.ReliefNeed > 5 || d.Relief < 0 || d.Relief > 1000 || d.Risk < 0 || d.Risk > 1000 || d.Benefit < 0 || d.Benefit > 1000 || d.Challenge < 0 || d.Challenge > 1000) throw new FormatException("Action range: " + d.Id);
                if (!Known(d.Target,"self","food","bed","refuge","bead","cap","spool","clip","agent","source","shelter","project","exit","cell")) throw new FormatException("Unknown target");
                if (!Known(d.Skill,"none","craft","forage","ingenuity","social","athletics","care")) throw new FormatException("Unknown skill");
                c.Actions.Add(d);
            }
            if(c.Actions.Count == 0) throw new FormatException("Empty catalog"); c.SourceHash=Units.Hash(text.Replace("\r", "")); return c;
        }
        static bool Known(string key, params string[] keys) => Array.IndexOf(keys,key)>=0;
    }
    public sealed class ClockContract
    {
        public long Tick { get; private set; }
        public long LifeMilliseconds, LastAccountedUtcMilliseconds;
        public void Step() { Tick=checked(Tick+1); }
    }
    public sealed class BootstrapSnapshot
    {
        public readonly long Tick;
        public readonly string Hash;
        public BootstrapSnapshot(ClockContract c, Pcg32 rng, string definitions) { Tick=c.Tick; Hash=Units.Hash(Catalog.Version+"|"+definitions+"|"+Tick+"|"+rng.State+"|"+rng.Increment); }
    }
}
