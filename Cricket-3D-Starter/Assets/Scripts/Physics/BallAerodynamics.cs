using UnityEngine;
namespace CricketSim {
[RequireComponent(typeof(CricketBallPhysics))]
public class BallAerodynamics : MonoBehaviour {
 public Vector3 wind;[Range(-1,1)]public float seamBias=.5f;CricketBallPhysics ball;
 void Awake(){ball=GetComponent<CricketBallPhysics>();}
 void FixedUpdate(){if(!ball||!ball.config||!ball.Body||ball.Body.isKinematic)return;var c=ball.config;var v=ball.Body.linearVelocity-wind;float s=v.magnitude;if(s<.01f)return;float q=.5f*c.airDensity*Mathf.PI*c.radius*c.radius*s*s;var side=Vector3.Cross(Vector3.up,v.normalized).normalized;ball.Body.AddForce(-v.normalized*q*c.dragCoefficient+side*q*c.swingCoefficient*seamBias*(1-ball.wear));}
}
}