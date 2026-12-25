using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureGame()
    {
        if(FindObjectOfType<GameBootstrap>()!=null) return;
        new GameObject("HamzaKiLife Runtime").AddComponent<GameBootstrap>();
    }

    void Start()
    {
        if(GameObject.Find("World Grass")==null) WorldBuilder.BuildWorld();
        SetupPlayer();
        var systems=new GameObject("Game Systems");
        systems.AddComponent<MissionManager>();
        systems.AddComponent<SchoolLifeManager>();
        var travel=systems.AddComponent<TravelManager>();
        travel.player=GameObject.FindWithTag("Player").transform;
        systems.AddComponent<MobileHUD>();
        SetupLighting();
    }

    void SetupPlayer()
    {
        var p=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name="Hamza - Main Character";
        p.tag="Player";
        p.transform.position=new Vector3(0,1,0);
        p.transform.localScale=new Vector3(0.85f,1.05f,0.85f);
        p.GetComponent<Renderer>().material=new Material(Shader.Find("Standard"));
        p.GetComponent<Renderer>().material.color=new Color(0.83f,0.86f,0.9f);
        var cc=p.AddComponent<CharacterController>();
        cc.height=2.1f; cc.radius=0.42f; cc.center=new Vector3(0,1.05f,0);
        p.AddComponent<PlayerController>();

        var camObj=new GameObject("Main Camera");
        camObj.tag="MainCamera";
        var cam=camObj.AddComponent<Camera>();
        cam.fieldOfView=65;
        camObj.AddComponent<AudioListener>();
        var follow=camObj.AddComponent<FollowCamera>();
        follow.target=p.transform;
    }

    void SetupLighting()
    {
        var lightObj=new GameObject("Sun");
        var light=lightObj.AddComponent<Light>();
        light.type=LightType.Directional; light.intensity=1.15f;
        lightObj.transform.rotation=Quaternion.Euler(50,-30,0);
        RenderSettings.ambientLight=new Color(0.65f,0.67f,0.72f);
        RenderSettings.fog=true;
        RenderSettings.fogColor=new Color(0.65f,0.78f,0.9f);
        RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=0.002f;
    }
}
