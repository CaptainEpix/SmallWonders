using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using SmallWonders.Core;
using SmallWonders.Validation;

// Analysis only. Same sampling frame as C01f. No commands and hence no repetition history.
static class CommunicationSurvey
{
    sealed class Sample
    {
        public ulong[] Seeds;
        public int Moments,Gestures,Noticed,Suggestions;
        public SortedDictionary<string,int[]> Outcomes=new(StringComparer.Ordinal);
        public SortedDictionary<string,int> Reasons=new(StringComparer.Ordinal),Changes=new(StringComparer.Ordinal),
            SilentContext=new(StringComparer.Ordinal),Sensitivity=new(StringComparer.Ordinal);
        public SortedDictionary<string,string> Examples=new(StringComparer.Ordinal);

        public void Count(string key,params PointWillingness[] models)
        {
            if(!Outcomes.TryGetValue(key,out var row))Outcomes[key]=row=new int[12];
            for(int i=0;i<models.Length;i++)
            {
                int j=models[i].Disposition switch{
                    Disposition.Inclined=>0,Disposition.Undecided=>1,Disposition.Disinclined=>2,
                    _=>throw new InvalidOperationException("not a suggestion")};
                row[i*3+j]++;
            }
        }
    }

    static void Add(SortedDictionary<string,int> counts,string key)=>counts[key]=counts.GetValueOrDefault(key)+1;

    static Sample Run(Catalog catalog,params ulong[] seeds)
    {
        var sample=new Sample{Seeds=seeds};
        foreach(var seed in seeds)
        {
            var s=new Simulation(catalog,seed);
            while(s.Tick<Units.CycleTicks)
            {
                s.Step(20);sample.Moments++;
                foreach(var o in s.Items.Where(x=>x.Ownership!=Ownership.Retired))
                foreach(var a in s.Agents)
                {
                    sample.Gestures++;
                    if(a.Offstage||!Simulation.Noticed(s.Attend(a,o.Cell,out _)))continue;
                    sample.Noticed++;
                    var reading=s.Interpret(a,o.Cell);
                    var w=s.Weigh(a,reading);
                    var d06=C01fAcceptance.AsC01f(w);
                    var before=s.Respond(a,reading,d06,o.Cell);
                    var now=s.Respond(a,reading,w,o.Cell);
                    Add(sample.Reasons,$"{a.Name} D06 {before.Reason}");
                    Add(sample.Reasons,$"{a.Name} D07 {now.Reason}");
                    if(!before.Communicated)
                        Add(sample.SilentContext,$"{a.Name} {before.Reason} {before.HoldReason} {d06.Basis} {d06.Disposition} {w.Plan}");
                    if(before.Intent!=now.Intent)Add(sample.Changes,$"{a.Name} {before.Intent} -> {now.Intent}");
                    // Isolate the response gate only. Neither motives, interpretation nor the next step see the intervention.
                    int trait=a.Traits[1];
                    try
                    {
                        a.Traits[1]=(before.Sociable>Simulation.TemperamentMidpoint?500:501)-a.Life.Offset[1];
                        var flip=s.Respond(a,reading,d06,o.Cell);
                        if(before.Communicated!=flip.Communicated)
                            Add(sample.Sensitivity,a.Name+(flip.Communicated?" would signal":" would fall silent"));
                    }
                    finally{a.Traits[1]=trait;}
                    if(!w.Applicable)continue;
                    sample.Suggestions++;
                    var d05=C01eAcceptance.AsC01e(w);
                    var free=new PointWillingness{Basis=w.Basis,Supporting=w.Supporting,Opposing=w.Opposing,
                        Competing=w.Competing&~Motive.OtherIntention,NeedServed=w.NeedServed,
                        NeedServedValue=w.NeedServedValue,Hold=w.Hold};
                    Simulation.Settle(free);
                    foreach(var key in new[]{"all","seed "+seed,"resident "+a.Name,"activity "+w.Activity,
                        "hold "+w.Hold,"plan "+w.Plan,"follow "+w.Intention+" "+w.Plan})
                        sample.Count(key,d05,d06,w,free);
                    if(d06.Grounds!=w.Grounds)
                    {
                        string change=$"{d06.Grounds} -> {w.Grounds}";
                        Add(sample.Changes,change);
                        sample.Examples.TryAdd(a.Name+" "+change,$"seed {seed} tick {s.Tick} {w.Activity} plan {w.Intention} object {o.Id} use {w.Use} {before.Intent} -> {now.Intent}");
                    }
                }
            }
        }
        foreach(var row in sample.Outcomes.Values)
            for(int i=3;i<12;i+=3)if(row[i]+row[i+1]+row[i+2]!=row[0]+row[1]+row[2])throw new Exception("unmatched models");
        return sample;
    }

    public static void Write(Catalog catalog,string folder)
    {
        var matched=Run(catalog,42,7);
        var additional=Run(catalog,1,2,3,4,5,6,8,9);
        var row=matched.Outcomes["all"];
        if(matched.Noticed!=14050||matched.Suggestions!=2762||!row.Take(6).SequenceEqual(new[]{111,1667,984,382,1651,729})
            ||!row.Skip(9).SequenceEqual(new[]{1481,1085,196}))throw new Exception("matched baseline changed");
        File.WriteAllText(Path.Combine(folder,"survey.json"),JsonSerializer.Serialize(new{
            method="C01f frame, every 20 ticks through one cycle. Rows are four triples of inclined, undecided, disinclined in order D05, D06, D07, no plans. Reasons and sensitivity cover all noticed. SilentContext and sociability threshold flip use D06.",
            matched,additional},new JsonSerializerOptions{IncludeFields=true,WriteIndented=true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping}));
        Console.WriteLine("matched "+string.Join(",",row)+" additional "+string.Join(",",additional.Outcomes["all"]));
    }
}
