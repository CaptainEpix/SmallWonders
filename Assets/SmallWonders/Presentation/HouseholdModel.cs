using UnityEngine;

namespace SmallWonders.Presentation
{
    // One view for each authoritative item; decoration changes that view, never inventory.
    public sealed class HouseholdModel
    {
        public readonly Transform Root;
        public Transform Blanket,Decorated,Plain;
        public GameObject[] Servings;
        static readonly Color Paper=new Color(.69f,.52f,.33f),Edge=new Color(.38f,.24f,.12f),Cream=new Color(.88f,.83f,.66f),Metal=new Color(.42f,.48f,.49f),Thread=new Color(.72f,.36f,.22f);
        public HouseholdModel(GeometryFactory g,Transform parent,string kind,string name)
        {
            Root=GeometryFactory.Group(name,parent);var rigid=GeometryFactory.Group("Rigid household parts",Root);
            switch(kind){
                case "bed":case "matchbox":
                    g.Box("Printed matchbox sleeve",rigid,new Vector3(0,.09f,0),new Vector3(.78f,.18f,1.30f),Paper);
                    g.Box("Drawer edge",rigid,new Vector3(0,.13f,.05f),new Vector3(.70f,.12f,1.25f),Edge);
                    g.Box("Folded cotton mattress",rigid,new Vector3(0,.19f,0),new Vector3(.65f,.09f,1.14f),Cream);
                    g.Box("Pillow",rigid,new Vector3(0,.27f,-.43f),new Vector3(.53f,.13f,.28f),Cream);
                    Blanket=g.Box("Used blanket",Root,new Vector3(0,.255f,.15f),new Vector3(.65f,.055f,.70f),new Color(.39f,.50f,.40f)).transform;break;
                case "food":
                    g.Box("Cardboard pantry tray",rigid,new Vector3(0,.055f,0),new Vector3(.88f,.11f,.66f),Paper);
                    for(int s=-1;s<=1;s+=2)g.Box("Tray rim",rigid,new Vector3(s*.44f,.13f,0),new Vector3(.05f,.15f,.7f),Edge);
                    Servings=new GameObject[8];for(int i=0;i<8;i++)Servings[i]=g.Sphere("Stored serving proxy",Root,new Vector3((i%4-1.5f)*.18f,.19f,(i/4-.5f)*.24f),Vector3.one*.16f,new Color(.65f,.22f,.14f));break;
                case "source":
                    g.Box("Foraging patch",rigid,new Vector3(0,.025f,0),new Vector3(.95f,.05f,.8f),new Color(.37f,.39f,.22f));
                    Servings=new GameObject[8];for(int i=0;i<8;i++)Servings[i]=g.Sphere("Available forage proxy",Root,new Vector3((i%4-1.5f)*.21f,.10f,(i/4-.5f)*.34f),new Vector3(.17f,.15f,.17f),new Color(.71f,.29f,.16f));break;
                case "shelter":case "refuge":
                    float width=kind=="shelter"?1.20f:.78f;
                    g.Box("Cardboard back",rigid,new Vector3(0,.47f,-.43f),new Vector3(width,.94f,.055f),Paper);
                    for(int s=-1;s<=1;s+=2){g.Box("Cardboard side",rigid,new Vector3(s*width*.5f,.37f,0),new Vector3(.055f,.74f,.88f),Paper);var roof=g.Box("Folded roof",rigid,new Vector3(s*width*.24f,.91f,0),new Vector3(width*.57f,.055f,1.0f),Paper);roof.transform.localRotation=Quaternion.Euler(0,0,s*-24);}
                    g.Box("Entry threshold",rigid,new Vector3(0,.025f,0),new Vector3(width,.05f,.88f),Cream);break;
                case "spool":case "stool":
                    g.Cylinder("Thread core",rigid,new Vector3(0,.16f,0),new Vector3(.35f,.28f,.35f),kind=="spool"?Thread:Paper);
                    for(int i=0;i<2;i++)g.Cylinder("Wooden spool flange",rigid,new Vector3(0,.025f+i*.27f,0),new Vector3(.55f,.05f,.55f),Cream);
                    for(int i=0;i<5;i++)g.Ring("Thread winding",rigid,new Vector3(0,.08f+i*.04f,0),new Vector3(.39f,.07f,.39f),Thread);break;
                case "workbench":
                    g.Box("Scavenged cardboard work mat",rigid,new Vector3(0,.045f,0),new Vector3(.85f,.09f,.70f),Paper);
                    for(int i=0;i<3;i++)g.Cylinder("Bundled practice thread",rigid,new Vector3((i-1)*.16f,.14f,0),new Vector3(.10f,.13f,.32f),Thread);
                    g.Box("Wooden work edge",rigid,new Vector3(0,.10f,-.28f),new Vector3(.80f,.08f,.06f),Cream);break;
                case "cap":
                    g.Cylinder("Bottle-cap dish base",rigid,new Vector3(0,.035f,0),new Vector3(.68f,.07f,.68f),Metal);
                    g.Ring("Crimped cap rim",rigid,new Vector3(0,.09f,0),new Vector3(.72f,.50f,.72f),Metal);
                    for(int i=0;i<16;i++){float a=i*Mathf.PI/8;g.Box("Crimp",rigid,new Vector3(Mathf.Cos(a)*.32f,.08f,Mathf.Sin(a)*.32f),new Vector3(.045f,.12f,.045f),Metal);}break;
                case "clip":
                    g.Wire("Bent paperclip",rigid,new[]{new Vector3(-.16f,.035f,.20f),new Vector3(-.16f,.035f,-.21f),new Vector3(.16f,.035f,-.21f),new Vector3(.16f,.035f,.25f),new Vector3(-.06f,.035f,.25f),new Vector3(-.06f,.035f,-.11f),new Vector3(.06f,.035f,-.11f),new Vector3(.06f,.035f,.14f)},.023f,Metal);break;
                case "card":
                    Plain=g.Box("Unfolded salvaged card",Root,new Vector3(0,.025f,0),new Vector3(.73f,.05f,.58f),Cream).transform;
                    Decorated=GeometryFactory.Group("Same card folded into decoration",Root);
                    for(int i=0;i<4;i++){var panel=g.Box("Accordion fold",Decorated,new Vector3((i-1.5f)*.14f,.16f,0),new Vector3(.21f,.32f,.025f),Cream);panel.transform.localRotation=Quaternion.Euler(0,(i%2==0?1:-1)*48,0);}g.Combine(Decorated);break;
                case "bead":g.Ring("Hollow glass bead",rigid,new Vector3(0,.12f,0),Vector3.one*.48f,new Color(.24f,.55f,.62f));break;
                case "exit":
                    // A small loose thread marks the existing expedition boundary, not a portal.
                    g.Wire("Exploration trail thread",rigid,new[]{new Vector3(-.3f,.015f,0),new Vector3(0,.018f,.16f),new Vector3(.3f,.015f,.08f)},.012f,Thread);break;
                default:g.Box(kind,rigid,new Vector3(0,.1f,0),new Vector3(.4f,.2f,.4f),Paper);break;
            }
            g.Combine(rigid);
        }
        public void Update(int quantity,int decoration,bool untidy=false)
        {
            if(Servings!=null)for(int i=0;i<Servings.Length;i++)Servings[i].SetActive(i<Mathf.Min(quantity,Servings.Length));
            if(Decorated){Decorated.gameObject.SetActive(decoration>0);Plain.gameObject.SetActive(decoration==0);}
            if(Blanket){Blanket.localRotation=Quaternion.Euler(0,untidy?14:0,untidy?5:0);Blanket.localPosition=new Vector3(untidy?.055f:0,.255f,untidy?.28f:.15f);}
        }
    }
}
