using UnityEngine;
namespace CricketSim {
[RequireComponent(typeof(CricketBallPhysics))]
public class BallSpinPhysics : MonoBehaviour {
 CricketBallPhysics ball;void Awake(){ball=GetComponent<CricketBallPhysics>();}
 void FixedUpdate(){if(!ball||!ball.config||!ball.Body||ball.Body.isKinematic)return;var v=ball.Body.linearVelocity;float s=v.magnitude;if(s<.1f)return;var c=ball.config;var cross=Vector3.Cross(ball.Body.angularVelocity,v);float ratio=Mathf.Clamp01(ball.Body.angularVelocity.magnitude*c.radius/s);ball.Body.AddForce(cross.normalized*(.5f*c.airDensity*Mathf.PI*c.radius*c.radius*s*s*c.magnusCoefficient*ratio));}
}
}