using UnityEngine;
namespace CricketSim {
[CreateAssetMenu(menuName="Cricket 3D/Physics Config")]
public class CricketPhysicsConfig : ScriptableObject {
 public float mass=.16f, radius=.036f, airDensity=1.2f, dragCoefficient=.45f, swingCoefficient=.12f, magnusCoefficient=.15f;
 public float restitution=.55f, friction=.35f, batRestitution=.65f, maxSpeed=65f;
}
}