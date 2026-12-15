using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CricketAutoSetup {
 static string[] names={"Cricket_Outfield","Cricket_Pitch","Cricket_Boundary_Rope","Cricket_Stadium_Section","Cricket_Stump","Cricket_Bail","Cricket_Bat","Cricket_Ball_Red","Cricket_Ball_White","Cricket_Ball_Pink"};
 static GameObject Find(string n) {
 var paths=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/") && string.Equals(Path.GetFileName(p),n+".glb",StringComparison.OrdinalIgnoreCase)).ToArray();
 if(paths.Length!=1) throw new Exception("Expected exactly one GLB for "+n+"; found "+paths.Length);
 var obj=AssetDatabase.LoadAssetAtPath<GameObject>(paths[0]); if(!obj) throw new Exception("GLB not imported as GameObject: "+paths[0]+". Install glTFast and reimport."); return obj;
 }
 static GameObject Model(string n, Transform parent, Vector3 pos, float yaw=0, int levels=1) {
 var root=new GameObject(n); root.transform.SetParent(parent,false); root.transform.localPosition=pos; root.transform.localRotation=Quaternion.Euler(0,yaw,0);
 var lods=new LOD[levels];
 for(int i=0;i<levels;i++) { var asset=Find(n+(i==0?"":"_LOD"+i)); var child=(GameObject)PrefabUtility.InstantiatePrefab(asset,root.transform); var rs=child.GetComponentsInChildren<Renderer>(true); if(rs.Length==0) throw new Exception("No renderers: "+n); float threshold = n=="Cricket_Stadium_Section" ? (i==0?.25f:i==1?.08f:.01f) : (i==0?(levels==1?.01f:.55f):i==1?(levels==2?.01f:.16f):.01f); lods[i]=new LOD(threshold,rs); }
 if(levels>1){var g=root.AddComponent<LODGroup>();g.SetLODs(lods);g.RecalculateBounds();} return root;
 }
 static void Box(GameObject o,Vector3 center,Vector3 size){var c=o.AddComponent<BoxCollider>();c.center=center;c.size=size;}
 [MenuItem("Tools/Cricket 3D/Build Prototype")]
 public static void Build(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 try { foreach(var n in names)Find(n); foreach(var n in new[]{"Cricket_Stadium_Section","Cricket_Bat","Cricket_Ball_Red","Cricket_Ball_White","Cricket_Ball_Pink","Cricket_Stump","Cricket_Bail"}){Find(n+"_LOD1");if(n!="Cricket_Stump"&&n!="Cricket_Bail")Find(n+"_LOD2");} }catch(Exception e){EditorUtility.DisplayDialog("Import check",e.Message,"OK");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 try {
 var root=new GameObject("Cricket Prototype");var t=root.transform;
 Model("Cricket_Outfield",t,Vector3.zero);Model("Cricket_Pitch",t,Vector3.zero);Model("Cricket_Boundary_Rope",t,Vector3.zero);
 var floor=new GameObject("Prototype playing surface collider");floor.transform.SetParent(t,false);Box(floor,new Vector3(0,-.1f,0),new Vector3(150,.2f,160));
 for(int i=0;i<12;i++)Model("Cricket_Stadium_Section",t,Vector3.zero,i*30,3);
 foreach(float z in new[]{-10.0584f,10.0584f}){for(int i=-1;i<=1;i++){var s=Model("Cricket_Stump",t,new Vector3(i*.0963f,0,z),0,2);var c=s.AddComponent<CapsuleCollider>();c.radius=.018f;c.height=.7112f;c.center=new Vector3(0,.3556f,0);}
 for(int i=-1;i<=1;i+=2){var b=Model("Cricket_Bail",t,new Vector3(i*.05525f,.71283f,z),i<0?0:180,2);var c=b.AddComponent<CapsuleCollider>();c.direction=0;c.radius=.009f;c.height=.1095f;var rb=b.AddComponent<Rigidbody>();rb.mass=.02f;rb.isKinematic=true;}}
 var bat=Model("Cricket_Bat",t,new Vector3(.65f,.85f,9.5f),0,3);
 var ball=Model("Cricket_Ball_Red",t,new Vector3(0,1.8f,-9),0,3);var sphere=ball.AddComponent<SphereCollider>();sphere.radius=.036f;var body=ball.AddComponent<Rigidbody>();body.mass=.16f;body.isKinematic=true;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;body.interpolation=RigidbodyInterpolation.Interpolate;
 var test=root.AddComponent<CricketPrototypeTest>();test.ball=body;
 var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.position=new Vector3(6,5,-15);cam.transform.LookAt(new Vector3(0,.5f,2));cam.farClipPlane=350;cam.gameObject.AddComponent<AudioListener>();
 var sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(50,-30,0);sun.intensity=1.2f;
 Directory.CreateDirectory("Assets/Scenes");AssetDatabase.Refresh();var path=AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/CricketPrototype.unity");EditorSceneManager.SaveScene(scene,path);Selection.activeGameObject=root;EditorUtility.DisplayDialog("Prototype created",path+"\nPress Play and Bowl / Reset. Check Console.","OK");
 }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Build incomplete",e.Message+"\nScene not saved. Fix and rerun.","OK");}
 }
}
