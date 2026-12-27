using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AtlasBuild {
 public const string Scene="Assets/Scenes/Archipelago.unity";
 [MenuItem("Archipelago/Build isolated test")]
 public static void Build(){
  if(!File.Exists(Scene)){
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var o=new GameObject("Soundings");
   o.AddComponent(Type.GetType("Lab, NIP",true));
   if(!EditorSceneManager.SaveScene(s,Scene))throw new IOException(Scene);
  }
  var product=PlayerSettings.productName;
  var target=UnityEditor.Build.NamedBuildTarget.Standalone;
  string id=PlayerSettings.GetApplicationIdentifier(target);
  try{
   PlayerSettings.productName="NowherePhaseFourOneTest";
   PlayerSettings.SetApplicationIdentifier(target,"org.niplab.phasefourone.test");
   var run=Environment.GetEnvironmentVariable("NIP_BUILD");
   if(string.IsNullOrEmpty(run)||!System.Text.RegularExpressions.Regex.IsMatch(run,@"\A[A-Za-z0-9_-]+\z"))throw new IOException("Use tools/phase41/build.ps1 with fresh name");
   var path=Path.GetFullPath("../Builds/Test/Phase41/"+run+"/Nowhere.exe");
   if(Directory.Exists(Path.GetDirectoryName(path)))throw new IOException("Preserve delivered test player. Choose a fresh build destination.");
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   var r=BuildPipeline.BuildPlayer(new[]{Scene},path,BuildTarget.StandaloneWindows64,BuildOptions.CompressWithLz4);
   Debug.Log($"ATLAS BUILD {r.summary.result} errors={r.summary.totalErrors} duration={r.summary.totalTime}");
   if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Island build failed");
  }finally{
   PlayerSettings.productName=product;
   PlayerSettings.SetApplicationIdentifier(target,id);
   AssetDatabase.SaveAssets();
  }
 }
}
