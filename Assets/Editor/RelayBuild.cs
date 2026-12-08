using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
public static class RelayBuild {
    [MenuItem("Night Relay/Build Android APK")]
    public static void Android(){
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        Directory.CreateDirectory("Assets/Resources"); AssetDatabase.Refresh();
        if(!AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Surface.mat")) AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/Surface.mat");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene,"Assets/RelayBoot.unity");
        PlayerSettings.companyName="Night Relay Studio";PlayerSettings.productName="Night Relay";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"studio.nightrelay.station");
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel23;
        EditorUserBuildSettings.buildAppBundle=false;
        Directory.CreateDirectory("build/Android");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/RelayBoot.unity"},locationPathName="build/Android/NightRelay.apk",target=BuildTarget.Android,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("APK build failed: "+report.summary.result);
    }
}
