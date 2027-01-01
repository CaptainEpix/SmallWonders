using UnityEngine;
using static UnityEngine.Mathf;

namespace SmallWonders.Presentation
{
    // V04 vocabulary. What a face is able to show. Nothing here is an emotional state of the simulation.
    public enum Expression { Relaxed, Attentive, Interested, Pleased, Uncertain, Concerned, Displeased, Tired, Asleep }

    // One resident's visible manner at one moment. Facial channels are 0..1 (signed for brows and ears);
    // body channels are degrees or 0..1 arm weights. Presentation values, never stored in a checkpoint.
    public enum Channel
    {
        BrowLeft, BrowRight, BrowInner, BrowKnit, // raise(+)/lower(-), concern, frown
        Wide, Droop, Squint,                      // upper lid lift, upper lid closure, lower lid
        Smile, Frown,
        EarLeft, EarRight,                        // perked(+), lowered(-)
        Pitch, Yaw, Roll,                         // head gesture, on top of gaze. + is down / to their right / tilt
        Lean, Turn,                               // upper chest
        Shrug, Palm, Sweep, SweepAcross, Talk,    // arms. Ignored while the hands are occupied
        Open, Round, Spread                       // speech only. No expression writes these
    }

    public static class Expressions
    {
        public const int Channels=(int)Channel.Spread+1;
        static float[] Make(params (Channel channel,float value)[] set)
        {
            var pose=new float[Channels];
            foreach(var (channel,value) in set) pose[(int)channel]=value;
            return pose;
        }
        static readonly float[][] table={
            Make(),
            Make((Channel.BrowLeft,.24f),(Channel.BrowRight,.24f),(Channel.Wide,.22f),(Channel.EarLeft,.38f),(Channel.EarRight,.38f),(Channel.Pitch,-2)),
            Make((Channel.BrowLeft,.72f),(Channel.BrowRight,.72f),(Channel.Wide,.55f),(Channel.Smile,.22f),(Channel.EarLeft,.95f),(Channel.EarRight,.95f),(Channel.Roll,4),(Channel.Lean,4)),
            Make((Channel.BrowLeft,.22f),(Channel.BrowRight,.22f),(Channel.Smile,.95f),(Channel.Squint,.55f),(Channel.Droop,.10f),(Channel.EarLeft,.5f),(Channel.EarRight,.5f),(Channel.Pitch,-3)),
            Make((Channel.BrowLeft,.85f),(Channel.BrowRight,-.45f),(Channel.BrowInner,.32f),(Channel.Frown,.24f),(Channel.EarLeft,.65f),(Channel.EarRight,-.35f),(Channel.Roll,10)),
            Make((Channel.BrowLeft,.12f),(Channel.BrowRight,.12f),(Channel.BrowInner,.95f),(Channel.Wide,.22f),(Channel.Frown,.55f),(Channel.EarLeft,-.62f),(Channel.EarRight,-.62f),(Channel.Pitch,4)),
            Make((Channel.BrowLeft,-.85f),(Channel.BrowRight,-.85f),(Channel.BrowKnit,.95f),(Channel.Droop,.27f),(Channel.Squint,.30f),(Channel.Frown,.62f),(Channel.EarLeft,-.72f),(Channel.EarRight,-.72f)),
            Make((Channel.BrowInner,.20f),(Channel.BrowLeft,-.20f),(Channel.BrowRight,-.20f),(Channel.Droop,.56f),(Channel.Squint,.10f),(Channel.Frown,.30f),(Channel.EarLeft,-.68f),(Channel.EarRight,-.68f),(Channel.Pitch,8),(Channel.Lean,6)),
            Make((Channel.Droop,1),(Channel.EarLeft,-.30f),(Channel.EarRight,-.30f)),
        };
        public static float Of(Expression e,Channel c)=>table[(int)e][(int)c];
        public static void Add(float[] pose,Expression e,float amount)
        {
            var row=table[(int)e];
            for(int i=0;i<Channels;i++) pose[i]+=row[i]*amount;
        }
        // Combined moods can add up. Keep the sum inside what the geometry was checked for.
        public static void Limit(float[] pose)
        {
            for(int i=0;i<Channels;i++)
            {
                var c=(Channel)i;
                float top=c<=Channel.EarRight || c>=Channel.Shrug ? 1 : c==Channel.Pitch||c==Channel.Yaw?22:16;
                bool signed=c==Channel.BrowLeft||c==Channel.BrowRight||c==Channel.EarLeft||c==Channel.EarRight||
                    c>=Channel.Pitch&&c<=Channel.Turn||c==Channel.SweepAcross;
                pose[i]=Clamp(pose[i],signed?-top:0,top);
            }
        }
    }

    // Small stable differences in how a resident carries themself. Established traits set the range where they
    // mean something (playful: how much shows, sociable: how long they hold a look). The rest comes from the roster
    // ID, like V02 appearance. No saved trait and no draw from the simulation.
    public struct Manner
    {
        public long Id;
        public float Amplitude, Regard, Dwell, Blink, HeadShare, Tempo, RestSmile, RestBrow, EarBias;

        public static Manner For(long id,int[] traits=null)
        {
            float S(uint k)=>Appearance.Sample(id,64+k);
            float playful=traits==null?.5f:traits[3]*.001f, sociable=traits==null?.5f:traits[1]*.001f;
            return new Manner {
                Id=id, Amplitude=Lerp(.84f,1.14f,playful)*Lerp(.96f,1.04f,S(0)), Regard=Lerp(.72f,1.28f,sociable),
                Dwell=Lerp(.86f,1.18f,S(1)), Blink=Lerp(.80f,1.25f,S(2)), HeadShare=Lerp(.58f,.80f,S(3)),
                Tempo=Lerp(.90f,1.10f,S(4)), RestSmile=Lerp(-.05f,.20f,S(5)), RestBrow=Lerp(-.10f,.12f,S(6)), EarBias=Lerp(-.14f,.14f,S(7))
            };
        }

        // Stateless choice for the n-th beat. Same resident, same tick, same answer after a pause, reset or restore.
        public static float Choice(long id,long beat,uint channel)=>Appearance.Sample(unchecked((id<<32)|(uint)beat),channel);

        // Uneven beats: boundaries sit up to 30% of a period either side of a regular grid.
        public static long Beat(double time,float period,long id,uint channel,out float within)
        {
            double Edge(long k)=>(k+.6*(Choice(id,k,channel)-.5f))*period;
            long n=(long)System.Math.Floor(time/period);
            if(time<Edge(n)) n--;
            else if(time>=Edge(n+1)) n++;
            double from=Edge(n);
            within=(float)((time-from)/(Edge(n+1)-from));
            return n;
        }
    }
}
