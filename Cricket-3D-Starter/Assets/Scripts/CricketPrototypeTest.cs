using UnityEngine;
public class CricketPrototypeTest : MonoBehaviour {
 public Rigidbody ball;
 void OnGUI(){if(ball && GUI.Button(new Rect(20,20,180,60),"Bowl / Reset")){ball.isKinematic=true;ball.position=new Vector3(0,1.8f,-9);ball.rotation=Quaternion.identity;ball.isKinematic=false;ball.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;ball.linearVelocity=new Vector3(0,0,18);ball.angularVelocity=Vector3.zero;}}
}
