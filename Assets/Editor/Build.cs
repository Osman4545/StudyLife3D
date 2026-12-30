using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Build {
    [MenuItem("Study Life/APK Oluştur")]
    public static void Apk() {
        System.IO.Directory.CreateDirectory("Assets/Resources");
        if (!Resources.Load<Material>("Base")) AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/Base.mat");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        PlayerSettings.productName = "STUDY LIFE 3D";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.studylife.balatcik");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)28;
        var result = BuildPipeline.BuildPlayer(new[] { "Assets/Main.unity" }, "StudyLife3D.apk", BuildTarget.Android, BuildOptions.None);
        if (result.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("APK derlenemedi");
    }
}
