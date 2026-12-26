using System;
using System.Collections.Generic;
using System.Text;

namespace SmallWonders.Core
{
    // SW-C01b: the giant points at an existing habitat object for an intended resident.
    // The command records what the player did and whether it referred to live, current IDs. It does not
    // model whether the resident saw, understood, agreed with or acted on it: no perception, signal episode,
    // response, relationship, need, learning or resource effect exists yet. Later C01 work reads this ledger.
    public enum PointOutcome
    {
        Valid,              // recipient and referent were live and current when processed
        UnknownRecipient,   // no resident with that ID
        RecipientOffstage,  // resident exists but is away on an expedition
        UnknownReferent,    // no habitat object with that ID
        ReferentUnavailable,// object removed from the habitat (Retired)
        StaleReferent,      // object changed after the player saw it (version mismatch)
        Duplicate           // same recipient and referent already pointed validly in this tick
    }
    [Serializable] public sealed class GiantPoint
    {
        // Sequence is the command's monotonic ID; Tick is its stamp, which is also the processing tick.
        public long Sequence,Tick,Recipient,Referent; public int SeenVersion,RecipientCell=-1,ReferentCell=-1;
        public PointOutcome Outcome;
        // SW-C01c resident perception of this point (PointPerception.cs). Set at processing and resolved at most
        // once. Kept out of ToString so the C01b record format and ledger digest are unchanged.
        public PointPerception Perception;
        public PerceptionReason PerceptionReason;
        public long PerceivedTick=-1;           // tick the perception outcome was decided; -1 while pending or n/a
        public int ViewerCell=-1,ViewerDistance=-1; // recipient cell and grid distance to the gesture at that tick
        // SW-C01d: what the recipient takes the gesture to mean (PointInterpretation.cs). Set once, in the tick it is
        // noticed; null for every other record. Also kept out of ToString and PerceptionText.
        public PointInterpretation Interpretation;
        // SW-C01e: the recipient's private disposition toward what they took it to suggest (PointWillingness.cs). Set once, in
        // the tick it is interpreted; null for every other record. Also kept out of ToString and PerceptionText.
        public PointWillingness Willingness;
        // SW-C01f: what they let the giant see in return, if anything (PointResponse.cs). Set once, in the tick it is weighed. Null
        // means nobody evaluated it; a deliberate silence is a record. Also kept out of ToString and PerceptionText.
        public PointResponse Response;
        public bool Valid=>Outcome==PointOutcome.Valid;
        public override string ToString()=>$"{Sequence}|{Tick}|{Recipient}|{Referent}|v{SeenVersion}|{Outcome}|{RecipientCell}|{ReferentCell}";
        public string PerceptionText=>$"{Sequence}|{Perception}|{PerceptionReason}|{PerceivedTick}|{ViewerCell}|{ViewerDistance}";
    }
    public sealed partial class Simulation
    {
        public const string PointContract="c01b-point-1";
        public const int PointLedgerLimit=64;
        // Authoritative ledger of processed player points, oldest first, bounded; totals are not bounded.
        public readonly List<GiantPoint> Points=new List<GiantPoint>();
        public long PointCount,ValidPointCount;
        public static bool IsPlayerCommand(LabCommandKind kind)=>kind==LabCommandKind.Point;
        public GiantPoint LastPoint=>Points.Count==0?null:Points[Points.Count-1];

        // Pure validation against current authority at the processing tick. Never draws RNG, never touches
        // residents, objects, claims, needs, relationships or knowledge.
        public PointOutcome ClassifyPoint(LabCommand c,out int recipientCell,out int referentCell)
        {
            recipientCell=-1;referentCell=-1;
            var a=Agent(c.Target);if(a==null)return PointOutcome.UnknownRecipient;
            if(a.Offstage)return PointOutcome.RecipientOffstage;recipientCell=a.Cell;
            var o=Item(c.Referent);if(o==null)return PointOutcome.UnknownReferent;
            if(o.Ownership==Ownership.Retired)return PointOutcome.ReferentUnavailable;
            referentCell=o.Ownership==Ownership.CarriedByAgent?(Agent(o.Owner)?.Cell??o.Cell):o.Cell;
            if(c.ReferentVersion!=o.Version)return PointOutcome.StaleReferent;
            for(int i=Points.Count-1;i>=0&&Points[i].Tick==Tick;i--)
                if(Points[i].Valid&&Points[i].Recipient==c.Target&&Points[i].Referent==c.Referent)return PointOutcome.Duplicate;
            return PointOutcome.Valid;
        }
        void ProcessPoint(LabCommand c)
        {
            var outcome=ClassifyPoint(c,out int recipientCell,out int referentCell);
            var p=new GiantPoint{Sequence=c.Sequence,Tick=Tick,Recipient=c.Target,Referent=c.Referent,SeenVersion=c.ReferentVersion,RecipientCell=recipientCell,ReferentCell=referentCell,Outcome=outcome};
            // Only a valid point is a gesture a resident could notice. Invalid and Duplicate records never enter perception.
            p.Perception=p.Valid?PointPerception.Pending:PointPerception.NotApplicable;
            Points.Add(p);if(Points.Count>PointLedgerLimit)EvictPoint();
            PointCount++;if(p.Valid)ValidPointCount++;
            Emit(p.Valid?"GiantPoint":"GiantPointInvalid",0,c.Referent,c.Sequence,"for "+c.Target+" at "+c.Referent+" v"+c.ReferentVersion+" "+outcome);
        }
        // Appended only once a player has pointed, so no-player canonical state and every existing golden
        // hash are unchanged.
        void AppendPoints(StringBuilder b)
        {
            if(PointCount==0)return;
            b.Append("|points:").Append(PointContract).Append(':').Append(PointCount).Append(':').Append(ValidPointCount);
            foreach(var p in Points)b.Append("|pt:").Append(p.Sequence).Append(':').Append(p.Tick).Append(':').Append(p.Recipient).Append(':').Append(p.Referent).Append(':').Append(p.SeenVersion).Append(':').Append(p.Outcome).Append(':').Append(p.RecipientCell).Append(':').Append(p.ReferentCell);
        }
        void ValidatePoints()
        {
            if(Points.Count>PointLedgerLimit||ValidPointCount>PointCount||Points.Count>PointCount)throw new InvalidOperationException("Point ledger");
            for(int i=1;i<Points.Count;i++)if(Points[i].Sequence<=Points[i-1].Sequence||Points[i].Tick<Points[i-1].Tick)throw new InvalidOperationException("Point ledger order");
            ValidatePerception();ValidateInterpretation();ValidateWillingness();ValidateResponse();
        }
    }
}
