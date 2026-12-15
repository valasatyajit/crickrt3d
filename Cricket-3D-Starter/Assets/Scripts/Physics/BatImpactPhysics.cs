using UnityEngine;
namespace CricketSim {
public class BatImpactPhysics : MonoBehaviour {
 public CricketPhysicsConfig config;public Vector3 faceNormal=Vector3.forward;public Vector3 sweetSpot=new Vector3(0,-.45f,0);
 public bool TryStrike(CricketBallPhysics ball,Vector3 contact,Vector3 batVelocity){if(!config||!ball||!ball.Body||ball.Body.isKinematic)return false;var n=transform.TransformDirection(faceNormal).normalized;var relative=ball.Body.linearVelocity-batVelocity;float approach=Vector3.Dot(relative,n);if(approach>=0)return false;float quality=Mathf.Lerp(.45f,1,1-Mathf.Clamp01(Vector3.Distance(transform.InverseTransformPoint(contact),sweetSpot)/.35f));ball.Body.linearVelocity=Vector3.ClampMagnitude(ball.Body.linearVelocity-(1+config.batRestitution*quality)*approach*n,config.maxSpeed);return true;}
}
}