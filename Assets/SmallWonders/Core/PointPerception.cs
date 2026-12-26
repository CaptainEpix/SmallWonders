using System;
using System.Text;

namespace SmallWonders.Core
{
    // SW-C01c: did the intended recipient notice a valid giant point?
    //
    // Perception only. Noticing is not comprehension, agreement, obedience or help: no need, relationship,
    // memory, learning, claim, task, resource or RNG effect exists, and nothing in Simulation reads the outcome.
    // Later C01 stages (interpretation since SW-C01d, willingness since SW-C01e, response since SW-C01f) must read this record, not recompute it.
    //
    // Model (TDD 9.1: "deterministic range + blocker checks suffice"). The gesture is the giant's fingertip held
    // over the referent at the cell Core recorded when it processed the point (GiantPoint.ReferentCell). The
    // recipient notices at the first evaluation where all of these hold, checked in this order:
    //   onstage                       else Away
    //   not asleep (Rest at Perform)  else Asleep      (same sleep rule as Visible)
    //   no active threat or emergency else Absorbed    (Core's own hard-priority state; competing demand)
    //   distance <= 5 cells           else TooFar      (TDD proposed radius for visible acts)
    //   distance <= attention radius  else Occupied    (3 cells while performing an engaging action; TDD
    //                                                   radius for detailed observation, "labor may glance")
    //   clear grid line of sight      else Obstructed  (existing Visible, through Blocked cells)
    // and is Watchful (unoccupied, within 5) or Glanced (occupied, within 3). These radii are the ones
    // ExperienceOutcome already uses for witnesses. Orientation/facing is deferred: Core has no facing state.
    //
    // Timing and lifetime. A valid point opens perception in the tick Core processes it. The check runs once
    // per tick, right after commands are applied and before needs, decisions and movement, so it reads the
    // tick-boundary state. It runs on the processing tick and the following ticks while the giant holds the
    // gesture (PointHoldTicks in total). The first passing check records Noticed; if none passes, the last
    // check records Unnoticed with that check's reason. A decided record never changes again, so checkpoint
    // restore and replay cannot process it twice. Pending records are evaluated in ledger (sequence) order.
    public enum PointPerception { NotApplicable, Pending, Noticed, Unnoticed }
    public enum PerceptionReason
    {
        None,
        Watchful,       // noticed: not engaged in an action, gesture within 5 cells and in view
        Glanced,        // noticed: engaged in an action, gesture within 3 cells and in view
        Away,           // recipient offstage at the check
        Asleep,         // recipient sleeping
        Absorbed,       // active threat or need emergency
        TooFar,         // gesture beyond 5 cells
        Occupied,       // engaged in an action and gesture beyond 3 cells
        Obstructed,     // within range, line of sight blocked
        LedgerOverflow  // still pending when the bounded ledger evicted it; recorded unnoticed
    }
    public sealed partial class Simulation
    {
        public const string PerceptionContract="c01c-perceive-1";
        // Provisional: 2 s at 4 ticks/s. The giant's held gesture, not a response window.
        public const int PointHoldTicks=8,PointNoticeRadius=5,PointGlanceRadius=3;
        public long PointsNoticed,PointsUnnoticed;

        public static bool Noticed(PerceptionReason r)=>r==PerceptionReason.Watchful||r==PerceptionReason.Glanced;
        // Engaged: performing any action other than Idle or Observe (Observe is itself looking around).
        public static bool Engaged(Agent a)=>a.Action!=null&&(a.Action.Stage==Stage.Perform||a.Action.Stage==Stage.Commit)
            &&a.Action.Candidate.Def.Family!="Idle"&&a.Action.Candidate.Def.Family!="Observe";

        // Pure: reads current authority only. Never writes state or draws RNG. Public for the inspector and tests.
        public PerceptionReason Attend(Agent a,int gestureCell,out int distance)
        {
            distance=-1;
            if(a==null||a.Offstage)return PerceptionReason.Away;
            distance=Grid.Distance(a.Cell,gestureCell);
            if(a.Action?.Candidate.Def.Family=="Rest"&&a.Action.Stage==Stage.Perform)return PerceptionReason.Asleep;
            if(ThreatUntil>Tick||a.Emergency>=0)return PerceptionReason.Absorbed;
            if(distance>PointNoticeRadius)return PerceptionReason.TooFar;
            bool engaged=Engaged(a);int radius=engaged?PointGlanceRadius:PointNoticeRadius;
            if(distance>radius)return PerceptionReason.Occupied;
            if(!Visible(a,gestureCell,radius))return PerceptionReason.Obstructed;
            return engaged?PerceptionReason.Glanced:PerceptionReason.Watchful;
        }
        void PerceivePoints()
        {
            foreach(var p in Points)
            {
                if(p.Perception!=PointPerception.Pending)continue;
                var a=Agent(p.Recipient);var reason=Attend(a,p.ReferentCell,out int distance);
                p.PerceptionReason=reason;p.ViewerCell=a==null||a.Offstage?-1:a.Cell;p.ViewerDistance=distance;
                if(Noticed(reason))Resolve(p,PointPerception.Noticed);
                else if(Tick-p.Tick>=PointHoldTicks-1)Resolve(p,PointPerception.Unnoticed);
            }
        }
        void Resolve(GiantPoint p,PointPerception outcome)
        {
            p.Perception=outcome;p.PerceivedTick=Tick;
            if(outcome==PointPerception.Noticed)PointsNoticed++;else PointsUnnoticed++;
            Emit(outcome==PointPerception.Noticed?"PointNoticed":"PointUnnoticed",p.Recipient,p.Referent,p.Sequence,p.PerceptionReason+" d"+p.ViewerDistance);
        }
        // The ledger keeps the last PointLedgerLimit records. A record still pending when it falls out is decided
        // first, so every valid point is counted exactly once.
        void EvictPoint()
        {
            var old=Points[0];
            if(old.Perception==PointPerception.Pending){old.PerceptionReason=PerceptionReason.LedgerOverflow;Resolve(old,PointPerception.Unnoticed);}
            Points.RemoveAt(0);
        }
        // Appended only once a valid point exists, as its own section, so the C01b section is byte-identical.
        void AppendPerception(StringBuilder b)
        {
            if(ValidPointCount==0)return;
            b.Append("|perceive:").Append(PerceptionContract).Append(':').Append(PointsNoticed).Append(':').Append(PointsUnnoticed);
            foreach(var p in Points)if(p.Perception!=PointPerception.NotApplicable)b.Append("|pc:").Append(p.PerceptionText.Replace('|',':'));
        }
        void ValidatePerception()
        {
            long pending=0;
            foreach(var p in Points)
            {
                if(!p.Valid){if(p.Perception!=PointPerception.NotApplicable||p.PerceivedTick!=-1)throw new InvalidOperationException("Perception of an invalid point");continue;}
                if(p.Perception==PointPerception.Pending)
                {
                    pending++;
                    if(p.PerceivedTick!=-1||Tick-p.Tick>=PointHoldTicks-1)throw new InvalidOperationException("Perception overdue at "+Tick);
                }
                else if(p.Perception==PointPerception.Noticed||p.Perception==PointPerception.Unnoticed)
                {
                    if(p.PerceivedTick<p.Tick||p.PerceivedTick>p.Tick+PointHoldTicks-1||p.PerceivedTick>Tick||Noticed(p.PerceptionReason)!=(p.Perception==PointPerception.Noticed))
                        throw new InvalidOperationException("Perception record");
                }
                else throw new InvalidOperationException("Valid point without perception");
            }
            if(PointsNoticed<0||PointsUnnoticed<0||PointsNoticed+PointsUnnoticed+pending!=ValidPointCount)throw new InvalidOperationException("Perception totals");
        }
    }
}
