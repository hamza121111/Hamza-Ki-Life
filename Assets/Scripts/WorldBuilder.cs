using UnityEngine;

public class WorldBuilder : MonoBehaviour
{
    static Material M(Color c) { var m = new Material(Shader.Find("Standard")); m.color=c; return m; }
    static GameObject C(string n, Vector3 p, Vector3 s, Color c)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=n; g.transform.position=p; g.transform.localScale=s;
        g.GetComponent<Renderer>().material=M(c); return g;
    }
    static void Sphere(string n, Vector3 p, Vector3 s, Color c)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name=n; g.transform.position=p; g.transform.localScale=s; g.GetComponent<Renderer>().material=M(c);
    }
    static readonly Color white=new Color(.91f,.92f,.88f), blue=new Color(.13f,.34f,.48f), glass=new Color(.13f,.48f,.62f);
    public static void BuildWorld()
    {
        C("World Grass",new Vector3(0,-.3f,0),new Vector3(190,.5f,190),new Color(.30f,.48f,.24f));
        C("Main Road",new Vector3(0,.01f,0),new Vector3(8,.08f,190),new Color(.19f,.19f,.19f));
        BuildSchool(new Vector3(0,0,25));
        BuildVillage(new Vector3(-52,0,-10));
        BuildCollege(new Vector3(55,0,18));
        BuildUniversity(new Vector3(0,0,-62));
        CreateTrees();
        Sign("CHAK NO. 118/7-DR — VILLAGE LIFE",new Vector3(-52,3,-2));
        Sign("DAR-E-ARQAM SCHOOL — CHICHAWATNI",new Vector3(0,3,10));
        Sign("SUPERIOR COLLEGE — MIAN CHANNU",new Vector3(55,3,7));
        Sign("UNIVERSITY OF KAMALIA",new Vector3(0,3,-75));
    }

    static void BuildSchool(Vector3 c)
    {
        // Layout follows the user's reference photo: long low left wing, taller right block,
        // central entrance/courtyard, white walls, blue vertical accents, lawn and hedges.
        C("School Front Lawn",c+new Vector3(0,-.02f,-8),new Vector3(64,.12f,45),new Color(.22f,.48f,.20f));
        // Left academic wing
        C("Dar-e-Arqam Left Wing",c+new Vector3(-22,3.1f,22),new Vector3(27,6.2f,12),white);
        C("Left Wing Blue Roof Band",c+new Vector3(-22,6.05f,15.85f),new Vector3(27,.35f,.35f),blue);
        // Central lower connecting block and arched-entry impression
        C("Central Connecting Block",c+new Vector3(-1,3.4f,23),new Vector3(17,6.8f,13),white);
        C("Central Blue Facade",c+new Vector3(-1,3.4f,16.35f),new Vector3(17,6.8f,.25f),blue);
        C("Central Entrance Canopy",c+new Vector3(-1,5.4f,15.7f),new Vector3(8,.45f,1.2f),white);
        C("Main Entrance Door",c+new Vector3(-1,1.5f,16.15f),new Vector3(3.2f,3f,.2f),new Color(.18f,.22f,.24f));
        // Taller right-hand main block
        C("Dar-e-Arqam Main Right Block",c+new Vector3(24,5.2f,23),new Vector3(25,10.4f,13),white);
        C("Right Block Blue Front Band",c+new Vector3(24,5.2f,16.25f),new Vector3(25,10.4f,.28f),blue);
        C("Right Block Roof Parapet",c+new Vector3(24,10.55f,23),new Vector3(25,.55f,13),white);
        // Vertical blue pilasters and windows on the right facade
        for(int i=0;i<6;i++)
        {
            float x=12+i*4.7f;
            C("Blue Vertical Facade Strip",c+new Vector3(x,5.2f,16.05f),new Vector3(.42f,10f,.22f),blue);
            for(int floor=0;floor<2;floor++)
                C("Blue Tinted Window",c+new Vector3(x+1.8f,3.1f+floor*4.1f,16.0f),new Vector3(2.25f,2.1f,.16f),glass);
        }
        // Repeated windows on left and center
        for(int i=0;i<5;i++)
        {
            float x=-32+i*5.1f;
            C("Left Wing Window",c+new Vector3(x,3.5f,15.78f),new Vector3(2.0f,2.3f,.16f),glass);
        }
        for(int i=0;i<3;i++)
            C("Central Window",c+new Vector3(-6+i*5,4.1f,16.1f),new Vector3(2.0f,2.0f,.16f),glass);
        // Walkway, garden borders and trimmed hedges
        C("School Front Walkway",c+new Vector3(0,.08f,7),new Vector3(8,.14f,13),new Color(.68f,.66f,.57f));
        C("Front Hedge",c+new Vector3(0,.55f,-1),new Vector3(59,1.1f,1.1f),new Color(.13f,.30f,.12f));
        C("Left Hedge",c+new Vector3(-31,.55f,10),new Vector3(1.1f,1.1f,24),new Color(.13f,.30f,.12f));
        C("Right Hedge",c+new Vector3(31,.55f,10),new Vector3(1.1f,1.1f,24),new Color(.13f,.30f,.12f));
        // Three simple classrooms placed in the learning yard.
        BuildClassroom(new Vector3(-16,0,4), "Classroom 1 - English");
        BuildClassroom(new Vector3(5,0,4), "Classroom 2 - Mathematics");
        BuildClassroom(new Vector3(26,0,4), "Classroom 3 - Science");
        // Central palm and landscaped round trees
        Palm(c+new Vector3(0,0,-12));
        for(int i=0;i<9;i++) Tree(c+new Vector3(-30+i*7.5f,0,2+(i%2)*3));
        for(int i=0;i<4;i++) Tree(c+new Vector3(-27+i*18,0,30));
        Sign("DAR-E-ARQAM SCHOOLS",c+new Vector3(24,10.9f,15.7f));
    }

    static void BuildClassroom(Vector3 c, string title)
    {
        Color wall = new Color(.88f,.89f,.84f);
        C(title+" Floor", c+new Vector3(0,.12f,0), new Vector3(17,.24f,13), new Color(.58f,.55f,.46f));
        C(title+" Back Wall", c+new Vector3(0,2.1f,6.2f), new Vector3(17,4.2f,.35f), wall);
        C(title+" Left Wall", c+new Vector3(-8.3f,2.1f,0), new Vector3(.35f,4.2f,12.5f), wall);
        C(title+" Right Wall", c+new Vector3(8.3f,2.1f,0), new Vector3(.35f,4.2f,12.5f), wall);
        C(title+" Roof", c+new Vector3(0,4.25f,0), new Vector3(17.4f,.3f,13), white);
        C(title+" Blackboard", c+new Vector3(0,2.45f,5.95f), new Vector3(6.5f,1.7f,.12f), new Color(.06f,.15f,.13f));
        C(title+" Teacher Desk", c+new Vector3(0,.75f,4.1f), new Vector3(3.1f,.25f,1.1f), new Color(.38f,.22f,.12f));
        for(int row=0; row<3; row++)
        for(int col=0; col<4; col++)
        {
            float x=-5.4f+col*3.6f, z=1.9f-row*2.5f;
            C(title+" Student Desk", c+new Vector3(x,.85f,z), new Vector3(1.65f,.22f,1.0f), new Color(.48f,.30f,.17f));
            C(title+" Desk Legs", c+new Vector3(x,.45f,z), new Vector3(1.35f,.7f,.12f), new Color(.25f,.22f,.18f));
        }
        Sign(title,c+new Vector3(0,4.9f,-6.7f));
    }

    static void BuildVillage(Vector3 c)
    {
        Color mud=new Color(.72f,.62f,.46f);
        for(int i=0;i<8;i++){float x=(i%4)*9-14,z=(i/4)*12;
            C("Village House",c+new Vector3(x,1.8f,z),new Vector3(7,3.6f,7),mud);
            C("Village Roof",c+new Vector3(x,3.9f,z),new Vector3(7.5f,.35f,7.5f),new Color(.42f,.25f,.16f));
            C("House Door",c+new Vector3(x,1.1f,z-3.55f),new Vector3(1.3f,2.2f,.12f),new Color(.25f,.14f,.08f));}
        C("Village Fields",c+new Vector3(0,-.02f,25),new Vector3(58,.1f,30),new Color(.30f,.55f,.22f));
    }
    static void BuildCollege(Vector3 c)
    {
        C("Superior College Building",c+new Vector3(0,4,15),new Vector3(35,8,12),new Color(.84f,.78f,.65f));
        C("College Front Accent",c+new Vector3(0,4,8.8f),new Vector3(35,8,.3f),new Color(.42f,.27f,.18f));
        for(int i=-4;i<=4;i++) C("College Window",c+new Vector3(i*3.5f,4.5f,8.6f),new Vector3(1.5f,2,.12f),glass);
        C("College Lawn",c+new Vector3(0,0,0),new Vector3(48,.12f,24),new Color(.25f,.48f,.24f));
    }
    static void BuildUniversity(Vector3 c)
    {
        C("University Main Block",c+new Vector3(0,5,12),new Vector3(40,10,12),new Color(.86f,.86f,.79f));
        C("University Front Accent",c+new Vector3(0,5,5.8f),new Vector3(40,10,.3f),blue);
        for(int i=-5;i<=5;i++) C("University Window",c+new Vector3(i*3.4f,5.2f,5.55f),new Vector3(1.5f,2.5f,.12f),glass);
        C("University Lawn",c+new Vector3(0,0,0),new Vector3(55,.12f,28),new Color(.25f,.48f,.24f));
    }
    static void Tree(Vector3 p)
    {
        var t=GameObject.CreatePrimitive(PrimitiveType.Cylinder);t.name="Tree Trunk";t.transform.position=p+Vector3.up*1.2f;t.transform.localScale=new Vector3(.35f,1.2f,.35f);t.GetComponent<Renderer>().material=M(new Color(.32f,.18f,.08f));
        Sphere("Trimmed Tree Crown",p+Vector3.up*3.1f,new Vector3(2.4f,2.4f,2.4f),new Color(.12f,.38f,.16f));
    }
    static void Palm(Vector3 p)
    {
        var t=GameObject.CreatePrimitive(PrimitiveType.Cylinder);t.name="Central Palm Trunk";t.transform.position=p+Vector3.up*2.4f;t.transform.localScale=new Vector3(.35f,2.4f,.35f);t.GetComponent<Renderer>().material=M(new Color(.42f,.29f,.16f));
        for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var leaf=GameObject.CreatePrimitive(PrimitiveType.Capsule);leaf.name="Palm Frond";leaf.transform.position=p+new Vector3(Mathf.Cos(a)*1.6f,5,Mathf.Sin(a)*1.6f);leaf.transform.localScale=new Vector3(.18f,1.9f,.45f);leaf.transform.rotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg,55);leaf.GetComponent<Renderer>().material=M(new Color(.16f,.38f,.12f));}
    }
    static void CreateTrees(){for(int i=0;i<18;i++){Tree(new Vector3(-65+i*7,0,48));Tree(new Vector3(-65+i*7,0,-48));}}
    static void Sign(string text,Vector3 p)
    {
        var go=new GameObject("Location Sign - "+text);go.transform.position=p;
        var canvas=go.AddComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.transform.localScale=Vector3.one*.012f;
        var r=canvas.GetComponent<RectTransform>();r.sizeDelta=new Vector2(900,100);
        var t=new GameObject("Label").AddComponent<UnityEngine.UI.Text>();t.transform.SetParent(canvas.transform,false);t.rectTransform.sizeDelta=r.sizeDelta;
        t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.text=text;t.fontSize=40;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;
    }
}
