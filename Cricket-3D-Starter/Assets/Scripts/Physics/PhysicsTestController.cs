using UnityEngine;
namespace CricketSim {
public class PhysicsTestController : MonoBehaviour {
 public CricketBallPhysics ball;public float speed=30;public float spin=40;
 void OnGUI(){if(!ball||!ball.Body)return;GUI.Label(new Rect(20,20,300,25),"Speed: "+(ball.Body.linearVelocity.magnitude*3.6f).ToString("F1")+" km/h");if(GUI.Button(new Rect(20,50,180,45),"Pace delivery"))ball.Launch(new Vector3(0,1.8f,-9),new Vector3(0,-1,speed),Vector3.zero);if(GUI.Button(new Rect(20,100,180,45),"Spin delivery"))ball.Launch(new Vector3(0,1.8f,-9),new Vector3(0,1,18),new Vector3(spin,0,spin));}
}
}