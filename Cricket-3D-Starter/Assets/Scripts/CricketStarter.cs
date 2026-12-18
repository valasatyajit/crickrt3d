using UnityEngine;
public class CricketStarter : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void StartGame(){ if(Object.FindAnyObjectByType<MatchDay.MatchController>()!=null ||
 Object.FindAnyObjectByType<CricketSim.PhysicsTestController>()!=null ||
 Object.FindAnyObjectByType<CricketPrototypeTest>()!=null || Object.FindAnyObjectByType<CricketStarter>()!=null)return; new GameObject("Cricket Starter").AddComponent<CricketStarter>(); }
 GameObject ball; Rigidbody body;
 GameObject Shape(PrimitiveType type,string name,Vector3 pos,Vector3 scale,Color color){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.position=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material.color=color;return o;}
 void Start(){
 Shape(PrimitiveType.Cube,"Ground",new Vector3(0,-.1f,0),new Vector3(65,.2f,65),new Color(.22f,.55f,.22f));
 Shape(PrimitiveType.Cube,"Pitch",new Vector3(0,.015f,0),new Vector3(3.05f,.03f,20.12f),new Color(.65f,.49f,.30f));
 foreach(float z in new float[]{-10.06f,10.06f}){for(int i=-1;i<=1;i++)Shape(PrimitiveType.Cylinder,"Stump",new Vector3(i*.11f,.38f,z),new Vector3(.038f,.355f,.038f),Color.white);}
 ball=Shape(PrimitiveType.Sphere,"Ball",new Vector3(0,1.8f,-9),Vector3.one*.073f,Color.red);body=ball.AddComponent<Rigidbody>();body.mass=.16f;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;body.isKinematic=true;
 var cam=Camera.main;if(cam==null){var c=new GameObject("Main Camera");c.tag="MainCamera";cam=c.AddComponent<Camera>();}cam.transform.position=new Vector3(6,6,-15);cam.transform.LookAt(Vector3.zero);
 if(Object.FindAnyObjectByType<Light>()==null){var l=new GameObject("Sun").AddComponent<Light>();l.type=LightType.Directional;l.transform.rotation=Quaternion.Euler(50,-30,0);}
 }
 void Bowl(){body.isKinematic=true;ball.transform.position=new Vector3(0,1.8f,-9);body.isKinematic=false;body.linearVelocity=new Vector3(0,0,18);}
 void OnGUI(){if(GUI.Button(new Rect(20,20,180,60),"Bowl / Reset"))Bowl();}
}
