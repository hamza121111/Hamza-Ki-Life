#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
using System.IO;

public static class HamzaBuild
{
    [MenuItem("Hamza Ki Life/Create Main Scene")]
    public static void CreateMainScene()
    {
        if(!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Runtime Bootstrap").AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
        AssetDatabase.Refresh();
        Debug.Log("Hamza Ki Life main scene created.");
    }

    public static void BuildAndroid()
    {
        CreateMainScene();
        if(!Directory.Exists("Builds/Android")) Directory.CreateDirectory("Builds/Android");
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android);
        PlayerSettings.companyName="Hamza";
        PlayerSettings.productName="Hamza Ki Life";
        PlayerSettings.applicationIdentifier="com.hamzaki.life";
        PlayerSettings.defaultOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        string[] scenes={"Assets/Scenes/Main.unity"};
        BuildPlayerOptions options=new BuildPlayerOptions {
            scenes=scenes,
            locationPathName="Builds/Android/HamzaKiLife.apk",
            target=BuildTarget.Android,
            options=BuildOptions.None
        };
        BuildReport report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result!=BuildResult.Succeeded)
            throw new System.Exception("Android build failed: "+report.summary.result);
        Debug.Log("APK created: Builds/Android/HamzaKiLife.apk");
    }
}
#endif
