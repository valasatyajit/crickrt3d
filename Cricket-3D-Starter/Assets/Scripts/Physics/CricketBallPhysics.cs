using UnityEngine;
namespace CricketSim {
[RequireComponent(typeof(Rigidbody),typeof(SphereCollider))]
public class CricketBallPhysics : MonoBehaviour {
 public CricketPhysicsConfig config; public Rigidbody Body {get;private set;} public float wear;
 void Awake(){Body=GetComponent<Rigidbody>();if(!config){enabled=false;Debug.LogWarning("CricketBallPhysics needs a config.");return;}Body.mass=config.mass;GetComponent<SphereCollider>().radius=config.radius;Body.linearDamping=0;Body.angularDamping=.05f;Body.maxAngularVelocity=200;Body.interpolation=RigidbodyInterpolation.Interpolate;}
 public void Launch(Vector3 position,Vector3 velocity,Vector3 spin){if(!Body||!config)return;Body.isKinematic=true;Body.position=position;Body.rotation=Quaternion.identity;Body.isKinematic=false;Body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;Body.linearVelocity=velocity;Body.angularVelocity=spin;}
 void FixedUpdate(){if(config&&Body&&!Body.isKinematic)Body.linearVelocity=Vector3.ClampMagnitude(Body.linearVelocity,config.maxSpeed);}
 void OnCollisionEnter(Collision c){if(c.collider.GetComponent<PitchSurfacePhysics>())wear=Mathf.Clamp01(wear+.002f);}
}
}