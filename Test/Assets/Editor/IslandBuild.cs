using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class IslandBuild {
 public const string Scene="Assets/Scenes/ForestIsland.unity";
 [MenuItem("Forest/Build isolated test")]
 public static void Build(){
  if(!File.Exists(Scene)){
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var o=new GameObject("Silver Inlet");
   o.AddComponent(Type.GetType("Lab, NIP",true));
   if(!EditorSceneManager.SaveScene(s,Scene))throw new IOException(Scene);
  }
  var product=PlayerSettings.productName;
  var target=UnityEditor.Build.NamedBuildTarget.Standalone;
  string id=PlayerSettings.GetApplicationIdentifier(target);
  try{
   PlayerSettings.productName="NowherePhaseOneTest";
   PlayerSettings.SetApplicationIdentifier(target,"org.niplab.phaseone.test");
   var path=Path.GetFullPath("../Builds/Test/Phase1/Nowhere.exe");
   if(File.Exists(path))throw new IOException("Preserve delivered test player. Choose a fresh build destination.");
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   var r=BuildPipeline.BuildPlayer(new[]{Scene},path,BuildTarget.StandaloneWindows64,BuildOptions.CompressWithLz4);
   Debug.Log($"ISLAND BUILD {r.summary.result} errors={r.summary.totalErrors} duration={r.summary.totalTime}");
   if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Island build failed");
  }finally{
   PlayerSettings.productName=product;
   PlayerSettings.SetApplicationIdentifier(target,id);
   AssetDatabase.SaveAssets();
  }
 }
}
