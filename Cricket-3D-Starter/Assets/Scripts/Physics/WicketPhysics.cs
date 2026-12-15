using UnityEngine;
namespace CricketSim {
public class WicketPhysics : MonoBehaviour {
 public Rigidbody[] bails;public bool disturbed;public float threshold=.3f;
 void OnCollisionEnter(Collision c){if(disturbed||!c.rigidbody||!c.rigidbody.GetComponent<CricketBallPhysics>()||c.impulse.magnitude<threshold)return;disturbed=true;if(bails==null)return;foreach(var bail in bails){if(!bail)continue;bail.isKinematic=false;bail.AddForce(c.impulse*.15f,ForceMode.Impulse);}}
}
}