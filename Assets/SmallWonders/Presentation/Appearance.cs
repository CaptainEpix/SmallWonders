using UnityEngine;
using static UnityEngine.Mathf;

namespace SmallWonders.Presentation
{
    // V02 is a projection of the immutable roster ID. No saved biology or stateful draws.
    public struct Appearance
    {
        public float height, build, nose, flat, chin, cheek, ear, eye, skin, hair, iris, freckle;
        public float frame;
        public int style, shirt, trousers, cloth;

        // Channels are permanent. Adding a swatch or drawing the same resident twice cannot shift them.
        internal static float Sample(long id, uint channel)
        {
            unchecked
            {
                uint x=(uint)id*0x9e3779b9u ^ (uint)((ulong)id>>32)*0x27d4eb2du ^ (channel+1)*0x85ebca6bu;
                x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;
                return ((x^(x>>16))>>8)/16777216f;
            }
        }

        public static Appearance For(long id)
        {
            float S(uint k)=>Sample(id,k);
            return new Appearance {
                height=Lerp(.91f,1.09f,S(5)), build=Lerp(-.68f,.68f,S(1)),
                nose=Lerp(.45f,1,S(2)), flat=Lerp(.5f,1,S(3)), chin=Lerp(.4f,1,S(4)),
                cheek=Lerp(-.8f,.8f,S(0)), ear=Lerp(.8f,1.22f,S(6)), eye=Lerp(.88f,1.12f,S(7)),
                skin=S(11), hair=S(15), iris=S(10), freckle=S(8), frame=2*S(12)-1,
                style=(int)(3*S(17)), shirt=(int)(2*S(13)), trousers=(int)(2*S(14)), cloth=(int)(5*S(16))
            };
        }

        // Inspector fixture only. CE reference parental weighting and triangular variation.
        public static Appearance FamilySample(Appearance a, Appearance b, long key)
        {
            uint k=32;
            float Mix(float x,float y,float lo=0,float hi=1)
            {
                float t=.28f+.44f*Sample(key,k++);
                float delta=(Sample(key,k++)+Sample(key,k++)-1)*.09f*(hi-lo);
                return Clamp(Lerp(x,y,t)+delta,lo,hi);
            }
            var g=For(key);
            g.height=Mix(a.height,b.height,.85f,1.15f); g.build=Mix(a.build,b.build,-.8f,.8f);
            g.nose=Mix(a.nose,b.nose,.45f,1); g.flat=Mix(a.flat,b.flat,.5f,1); g.chin=Mix(a.chin,b.chin,.4f,1);
            g.cheek=Mix(a.cheek,b.cheek,-.8f,.8f); g.ear=Mix(a.ear,b.ear,.8f,1.22f); g.eye=Mix(a.eye,b.eye,.88f,1.12f);
            g.skin=Mix(a.skin,b.skin); g.hair=Mix(a.hair,b.hair); g.iris=Mix(a.iris,b.iris); g.freckle=Mix(a.freckle,b.freckle);
            return g;
        }

        static float Ease(float t)=>SmoothStep(0,1,t);
        public Vector3 Scale(float day)
        {
            float h=day<14 ? Lerp(.57f,.81f,Ease((day-7)/7)) : day<21 ? Lerp(.81f,1,Ease((day-14)/7)) : Lerp(1,.945f,Ease((day-42)/38));
            float b=day<14 ? Lerp(1.07f,1.015f,Ease((day-7)/7)) : day<21 ? Lerp(1.015f,1,Ease((day-14)/7)) : Lerp(1,.94f,Ease((day-42)/38));
            return new Vector3((1+build*.19f)*b,1,(1+build*.23f)*b)*(h*height*HumanoidRig.StandingHeight);
        }

        // +Z faces forward. Apply fields in source bind coordinates before reflection.
        internal Vector3 Fit(Vector3 p,float day)
        {
            float x=p.x,y=p.y,z=p.z,ax=Abs(x);
            if(y<.43f && day>=21) return p;
            if(y<.73f)
            {
                float shoulder=Ease((y-.49f)/.15f)*Ease((.73f-y)/.044f)*(1-Ease((ax-.10f)/.1f));
                p.x*=1+frame*.16f*shoulder;
                p.z*=1+frame*.07f*shoulder;
            }
            if(y>.70f)
            {
                float ears=Ease((ax-.10f)/.07f)*Ease((y-.73f)/.06f)*Ease((.93f-y)/.05f);
                float cheeks=Exp(-Pow((y-.798f)/.045f,2)-Pow((ax-.069f)/.048f,2))*Ease((z-.015f)/.055f);
                float aperture=Exp(-Pow((ax-.048f)/.037f,4)-Pow((y-.832f)/.033f,4))*Ease((z-.045f)/.035f);
                p.x+=Sign(x)*(Max(0,ax-.10f)*(ear-1)*ears+(ax-.048f)*(eye-1)*aperture)
                    +x*(cheek*.18f-Clamp01((day-21)/59)*.05f)*cheeks;
                p.y+=(y-.832f)*(eye-1)*aperture;
                p.z+=.006f*cheek*cheeks;
                float jaw=Exp(-Pow((y-.763f)/.032f,2))*Ease((z-.01f)/.045f);
                float brow=Exp(-Pow((y-.86f)/.018f,2)-Pow((ax-.045f)/.045f,2))*Ease((z-.04f)/.035f);
                p.x*=1+.16f*frame*jaw;
                p.z+=.003f*frame*jaw+(.004f+.003f*frame)*brow;
            }
            if(day>=21) return p;
            float youth=1-Ease(day/21), head=day<14 ? Lerp(.48f,.18f,Ease((day-7)/7)) : .18f*(1-Ease((day-14)/7));
            float face=(1-Ease((ax-.095f)/.05f))*Ease((z-.025f)/.04f);
            float lower=Exp(-Pow((y-.782f)/.05f,2))*face*youth;
            float torso=Ease((y-.43f)/.055f)*Ease((.68f-y)/.08f)*(1-Ease((ax-.075f)/.06f))*(1-Ease((Abs(z)-.09f)/.055f))*youth;
            p.x*=(1+.18f*lower)*(1+.22f*torso);
            p.z=(p.z+.005f*lower)*(1+.25f*torso);
            p.y+=.01f*youth*face*Exp(-Pow((y-.754f)/.037f,2))*Ease((y-.70f)/.038f);
            float q=.5f*head*Ease((y-.70f)/.065f);
            return new Vector3(p.x*(1+q),(p.y+(p.y-.70f)*q)/(1+.15f*head),p.z*(1+q));
        }
    }
}
