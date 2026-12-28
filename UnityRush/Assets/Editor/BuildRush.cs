using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class BuildRush {
 [MenuItem("Coast Rush/Build Android APK")]
 public static void Build(){
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
  EditorSceneManager.SaveScene(scene,"Assets/Rush.unity");
  PlayerSettings.productName="Coast Rush";
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"games.coastrush.unity");
  PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{Resources.Load<Texture2D>("logo")});
  PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
  EditorUserBuildSettings.buildAppBundle=false;
  BuildPipeline.BuildPlayer(new[]{"Assets/Rush.unity"},"CoastRushUnity.apk",BuildTarget.Android,BuildOptions.None);
 }
}
