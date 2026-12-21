using System;
using System.Collections.Generic;

namespace SmallWonders.Core
{
    // SW-C01a diagnostic projection. READ-ONLY and NON-AUTHORITATIVE.
    //
    // This is NOT a request, signal episode, offer, outcome or assistance credit. Core b2.1 has no
    // authoritative request event (TDD signal episodes are later C01 work). The projection only shows
    // an existing food need together with the referent of the resident's own Core-selected Eat action,
    // from reservation until Core relieves the need at commit (seeking, then eating). It reads Simulation state; it never writes state, emits
    // events, draws RNG or calls mutating helpers, and Simulation never reads it. It is stateless:
    // every call recomputes from current state, so a cue cannot outlive the action or referent that
    // grounds it. Thresholds are existing authored values (the Eat action's maxSatisfaction and Core's
    // existing critical-food emergency); no new tuning numbers.
    public enum FoodReferentKind { Store, Source, Dish }

    public sealed class FoodNeedCue
    {
        public const string Label="DIAGNOSTIC food need · not a request";
        // Fixed by contract. A later C01 request needs a Core signal episode, perception, a response
        // window and an exactly-once outcome; none of those exist for this cue.
        public bool IsRequest=>false;
        public readonly long Tick,Resident,Action,Referent,Since;
        public readonly string ResidentName,ActionId;
        public readonly FoodReferentKind Kind;
        public readonly int Nourishment,Ceiling;
        public readonly bool Critical;
        public readonly Stage Stage;
        internal FoodNeedCue(long tick,Agent a,ActionState x,FoodReferentKind kind)
        {
            Tick=tick;Resident=a.Id;ResidentName=a.Name;Action=x.Id;ActionId=x.Candidate.Def.Id;Referent=x.Candidate.Target;Since=x.Start;
            Kind=kind;Nourishment=a.Needs[0];Ceiling=x.Candidate.Def.MaxSatisfaction;Critical=a.Emergency==0;Stage=x.Stage;
        }
        // Stable identity: one cue per resident action and referent. A new Eat action is a new cue.
        public string Key=>Resident+":"+Action+":"+Referent;
        // Eating is the resident's own autonomous action; Core applies relief only at commit.
        public string Phase=>Stage==Stage.Perform?"eating":"seeking";
        public string ReferentName=>Kind==FoodReferentKind.Store?"food store":Kind==FoodReferentKind.Source?"food source":"cap dish";
        public override string ToString()=>$"{Tick}|{Resident}|{Action}|{ActionId}|{Referent}|{Kind}|{Stage}|{Nourishment}/{Ceiling}|{(Critical?"critical":"ordinary")}|since {Since}";
    }

    public static class FoodNeedProjection
    {
        public const string Version="c01a-diagnostic-1";

        // Residents in ascending authoritative order; at most one cue per resident.
        public static List<FoodNeedCue> Observe(Simulation s)
        {
            var cues=new List<FoodNeedCue>();
            foreach(var a in s.Agents){var cue=For(s,a,out string _);if(cue!=null)cues.Add(cue);}
            return cues;
        }

        public static FoodNeedCue For(Simulation s,Agent a,out string reason)
        {
            reason=null;
            if(a==null){reason="unknown resident";return null;}
            if(a.Offstage){reason="resident offstage";return null;}
            var x=a.Action;
            if(x==null){reason="no current action";return null;}
            var d=x.Candidate.Def;
            if(d.Family!="Eat"||d.ReliefNeed!=0){reason="current action is not Eat";return null;}
            // Commit applies relief and completes in the same tick; terminal stages are stale.
            if(x.Stage!=Stage.Reserved&&x.Stage!=Stage.Navigate&&x.Stage!=Stage.Perform){reason="Eat action ended ("+x.Stage+")";return null;}
            if(a.Needs[0]>d.MaxSatisfaction){reason="no food need";return null;}
            var item=s.Item(x.Candidate.Target);
            if(item==null||item.Ownership==Ownership.Retired){reason="invalid referent";return null;}
            if(item.Version!=x.Candidate.TargetVersion){reason="stale referent version";return null;}
            FoodReferentKind kind;
            if(d.Target=="dish")
            {
                if(item.Id!=s.Construction.Component||s.Construction.Stage!=3||item.Ownership!=Ownership.InstalledInProject){reason="invalid referent";return null;}
                kind=FoodReferentKind.Dish;
            }
            else if(item.Kind=="food"&&item.Ownership==Ownership.AtSlot)kind=FoodReferentKind.Store;
            else if(item.Kind=="source"&&item.Ownership==Ownership.AtSlot)kind=FoodReferentKind.Source;
            else{reason="invalid referent";return null;}
            if((kind==FoodReferentKind.Source?s.Source:s.Store)<=0){reason="referent empty";return null;}
            return new FoodNeedCue(s.Tick,a,x,kind);
        }

        // Ordered digest of cue history, for cross-runtime fixtures. FNV-1a 64 as used by EventDigest.
        public static ulong Digest(ulong hash,FoodNeedCue cue)
        {
            foreach(char ch in cue.ToString()){hash^=ch;hash=unchecked(hash*1099511628211UL);}
            return hash;
        }
        public const ulong DigestSeed=14695981039346656037UL;
    }
}
