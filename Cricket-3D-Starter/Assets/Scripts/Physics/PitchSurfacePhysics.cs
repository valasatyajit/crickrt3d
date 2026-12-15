using UnityEngine;
namespace CricketSim {
[RequireComponent(typeof(Collider))]
public class PitchSurfacePhysics : MonoBehaviour {
 public CricketPhysicsConfig config;[Range(0,1)]public float bounceMultiplier=1,frictionMultiplier=1;PhysicsMaterial material;
 void Awake(){if(!config)return;material=new PhysicsMaterial("Cricket surface");material.bounciness=Mathf.Clamp01(config.restitution*bounceMultiplier);material.dynamicFriction=material.staticFriction=Mathf.Clamp01(config.friction*frictionMultiplier);material.bounceCombine=PhysicsMaterialCombine.Maximum;material.frictionCombine=PhysicsMaterialCombine.Maximum;GetComponent<Collider>().material=material;}
 void OnDestroy(){if(material)Destroy(material);}
}
}