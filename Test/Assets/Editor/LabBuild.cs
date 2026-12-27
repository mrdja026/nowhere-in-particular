using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
public static class LabBuild
{
 public static readonly string[] names={"Launcher","Geography","Roads","Dynamics","Streaming","Weather","Cockpit","Lookout","Playground"};
 public static void Prepare()
 {
  PlayerSettings.companyName="NIPLab"; PlayerSettings.productName="NowherePhaseZeroTest";
  PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"org.niplab.phasezero.test");
  PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
  PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;PlayerSettings.runInBackground=true;
  PlayerSettings.enableFrameTimingStats=true;
  var matPath="Assets/Resources/LabLit.mat";
  if(!AssetDatabase.LoadAssetAtPath<Material>(matPath)) AssetDatabase.CreateAsset(new Material(Shader.Find("HDRP/Lit")){enableInstancing=true},matPath);
  var runtime=Type.GetType("Lab, NIP");
  Directory.CreateDirectory("Assets/Scenes");
  var paths=names.Select(n=>"Assets/Scenes/"+n+".unity").ToArray();
  foreach(var path in paths) {
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var go=new GameObject(Path.GetFileNameWithoutExtension(path));
   if(runtime!=null)go.AddComponent(runtime);
   if(!EditorSceneManager.SaveScene(s,path))throw new Exception(path);
  }
  EditorBuildSettings.scenes=paths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
  EditorSceneManager.OpenScene(paths[0]);AssetDatabase.SaveAssets();
 }
 [MenuItem("Phase Zero/Build Test")]
 public static void Build(){if(Type.GetType("Lab, NIP")==null)throw new Exception("Missing runtime");BuildToTest();}
 static void BuildToTest()
 {
  Prepare();
  var path=Path.GetFullPath("../Builds/Test/Nowhere.exe");
  if(File.Exists(path))throw new IOException("Preserve delivered test player. Choose a fresh build destination.");
   Directory.CreateDirectory(Path.GetDirectoryName(path));
  var r=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,path,BuildTarget.StandaloneWindows64,BuildOptions.CompressWithLz4);
  Debug.Log($"TEST BUILD {r.summary.result} errors={r.summary.totalErrors} duration={r.summary.totalTime}");
  if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
 }
}
