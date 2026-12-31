using UnityEngine;

namespace SmallWonders.Presentation
{
    public enum HabitatPose { Standing,Walking,Quiet,Sitting,Sleeping,Observing,Eating,Carrying,Gathering,Constructing,Practicing,Decorating,Chatting,Tending,Inspecting }
    // Shared articulated hierarchy. All pose inputs describe actual core actions/claims.
    public sealed class HumanoidRig
    {
        internal long LastTick=-1;
        internal int LastCell,PreviousCell;
        public readonly Transform Root,Posture,Head,CarryPoint;
        public readonly Transform[] Hands=new Transform[2];
        readonly Transform[] upperArms=new Transform[2],forearms=new Transform[2],thighs=new Transform[2],shins=new Transform[2];
        public HabitatPose Pose { get; private set; }
        public const float StandingHeight=1.08f;
        public HumanoidRig(GeometryFactory g,Transform parent,string name,int style)
        {
            Root=GeometryFactory.Group(name,parent);Posture=GeometryFactory.Group("Articulated posture",Root);
            Color[] shirts={new Color(.73f,.27f,.19f),new Color(.22f,.43f,.48f),new Color(.55f,.62f,.29f),new Color(.77f,.55f,.19f)};
            Color shirt=shirts[style%4],skin=new Color(.81f-.05f*(style%3),.64f-.06f*(style%3),.46f-.05f*(style%3)),trousers=new Color(.22f,.25f,.27f),shoe=new Color(.22f,.14f,.09f);
            g.Box("Shirt",Posture,new Vector3(0,.66f,0),new Vector3(.35f,.31f,.21f),shirt);
            g.Box("Waist",Posture,new Vector3(0,.48f,0),new Vector3(.27f,.14f,.19f),trousers);
            g.Cylinder("Neck",Posture,new Vector3(0,.856f,0),new Vector3(.10f,.07f,.10f),skin);
            Head=GeometryFactory.Group("Head and gaze",Posture,new Vector3(0,.94f,0));
            g.Sphere("Head",Head,Vector3.zero,Vector3.one*.28f,skin);
            Color hair=new Color(.18f+.04f*(style%2),.11f+.04f*(style%2),.07f);
            g.Sphere("Simple hair cap",Head,new Vector3(0,.06f,-.01f),new Vector3(.28f,.16f,.27f),hair);
            for(int i=0;i<2;i++)g.Box("Eye",Head,new Vector3(i==0?-.05f:.05f,.025f,.13f),new Vector3(.025f,.021f,.01f),new Color(.07f,.06f,.05f));
            g.Box("Nose",Head,new Vector3(0,-.01f,.145f),new Vector3(.035f,.035f,.035f),skin);g.Combine(Head);
            for(int i=0;i<2;i++){
                float side=i==0?-1:1;
                upperArms[i]=GeometryFactory.Group("Shoulder",Posture,new Vector3(side*.215f,.77f,0));
                g.Box("Sleeve",upperArms[i],new Vector3(0,-.095f,0),new Vector3(.09f,.19f,.095f),shirt);
                forearms[i]=GeometryFactory.Group("Elbow",upperArms[i],new Vector3(0,-.23f,0));
                g.Cylinder("Forearm",forearms[i],new Vector3(0,-.095f,0),new Vector3(.075f,.19f,.075f),skin);
                Hands[i]=GeometryFactory.Group("Hand attachment",forearms[i],new Vector3(0,-.20f,0));
                g.Sphere("Hand",Hands[i],Vector3.zero,Vector3.one*.095f,skin);
                thighs[i]=GeometryFactory.Group("Hip joint",Posture,new Vector3(side*.085f,.48f,0));
                g.Box("Upper leg",thighs[i],new Vector3(0,-.12f,0),new Vector3(.105f,.24f,.12f),trousers);
                shins[i]=GeometryFactory.Group("Knee",thighs[i],new Vector3(0,-.24f,0));
                g.Box("Lower leg",shins[i],new Vector3(0,-.11f,0),new Vector3(.09f,.22f,.10f),trousers);
                g.Box("Shoe",shins[i],new Vector3(0,-.215f,.035f),new Vector3(.12f,.06f,.19f),shoe);
            }
            CarryPoint=GeometryFactory.Group("Held object attachment",Posture,new Vector3(0,.63f,.35f));
        }
        public void Apply(HabitatPose pose,bool walking,float time,int identity)
        {
            Pose=pose;float phase=time*7+identity*.7f,wave=Mathf.Sin(phase);
            Posture.localPosition=Vector3.zero;Posture.localRotation=Quaternion.identity;Head.localRotation=Quaternion.identity;
            for(int i=0;i<2;i++){thighs[i].localRotation=Quaternion.Euler(walking?wave*(i==0?25:-25):0,0,0);shins[i].localRotation=Quaternion.Euler(walking?Mathf.Max(0,-wave*(i==0?1:-1))*35:0,0,0);}
            Vector3 left=new Vector3(-.22f,.36f,walking?wave*.13f:0),right=new Vector3(.22f,.36f,walking?-wave*.13f:0);
            if(walking)Posture.localPosition=Vector3.up*(.012f*Mathf.Abs(wave));
            switch(pose){
                case HabitatPose.Sleeping:
                    Posture.localPosition=new Vector3(0,.25f,.53f);Posture.localRotation=Quaternion.Euler(-90,0,0);left=new Vector3(-.12f,.7f,.08f);right=new Vector3(.12f,.7f,.08f);break;
                case HabitatPose.Sitting:
                    Posture.localPosition=Vector3.down*.18f;SitLegs();left=new Vector3(-.18f,.48f,.18f);right=new Vector3(.18f,.48f,.18f);Head.localRotation=Quaternion.Euler(0,Mathf.Sin(time*.5f+identity)*12,0);break;
                case HabitatPose.Quiet:
                    Head.localRotation=Quaternion.Euler(6,Mathf.Sin(time*.35f+identity)*15,0);left=new Vector3(-.14f,.48f,.03f);right=new Vector3(.14f,.48f,.03f);break;
                case HabitatPose.Observing:
                    right=new Vector3(.08f,.98f,.15f);Head.localRotation=Quaternion.Euler(-8,Mathf.Sin(time*.6f)*22,0);break;
                case HabitatPose.Eating:
                    right=Vector3.Lerp(new Vector3(.11f,.56f,.27f),new Vector3(.035f,.90f,.17f),(.5f+.5f*Mathf.Sin(time*2.2f)));
                    left=new Vector3(-.12f,.55f,.24f);Head.localRotation=Quaternion.Euler(10,0,0);break;
                case HabitatPose.Carrying:
                    left=new Vector3(-.16f,.64f,.35f);right=new Vector3(.16f,.64f,.35f);Head.localRotation=Quaternion.Euler(12,0,0);break;
                case HabitatPose.Gathering:case HabitatPose.Constructing:case HabitatPose.Decorating:case HabitatPose.Tending:case HabitatPose.Inspecting:
                    Posture.localPosition=Vector3.down*.14f;thighs[0].localRotation=Quaternion.Euler(-38,0,0);shins[0].localRotation=Quaternion.Euler(70,0,0);thighs[1].localRotation=Quaternion.Euler(-15,0,0);shins[1].localRotation=Quaternion.Euler(85,0,0);
                    left=new Vector3(-.14f,.40f,.33f);right=new Vector3(.12f,.39f+.07f*wave,.36f);Head.localRotation=Quaternion.Euler(26,0,0);break;
                case HabitatPose.Practicing:
                    left=new Vector3(-.11f,.56f,.28f+.03f*wave);right=new Vector3(.11f,.56f+.04f*wave,.28f);Head.localRotation=Quaternion.Euler(22,0,0);break;
                case HabitatPose.Chatting:
                    right=new Vector3(.20f,.58f,.14f+.08f*wave);Head.localRotation=Quaternion.Euler(Mathf.Sin(time*2)*5,0,0);break;
            }
            Arm(0,left);Arm(1,right);
        }
        void SitLegs(){for(int i=0;i<2;i++){thighs[i].localRotation=Quaternion.Euler(-80,0,i==0?6:-6);shins[i].localRotation=Quaternion.Euler(80,0,0);}}
        void Arm(int index,Vector3 goal)
        {
            const float upper=.23f,lower=.20f;var start=upperArms[index].localPosition;var direction=goal-start;float distance=Mathf.Clamp(direction.magnitude,.04f,upper+lower-.001f);direction.Normalize();goal=start+direction*distance;
            Vector3 bend=Vector3.ProjectOnPlane(new Vector3(index==0?-1:1,0,-.2f),direction).normalized;
            float along=(upper*upper-lower*lower+distance*distance)/(2*distance),height=Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));var elbow=start+direction*along+bend*height;
            var shoulder=Quaternion.FromToRotation(Vector3.down,elbow-start);upperArms[index].localRotation=shoulder;forearms[index].localRotation=Quaternion.Inverse(shoulder)*Quaternion.FromToRotation(Vector3.down,goal-elbow);
        }
    }
}
