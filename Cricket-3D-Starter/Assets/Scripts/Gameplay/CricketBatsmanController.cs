using System.Collections;
using UnityEngine;

namespace CricketSim.Gameplay
{
    public enum CricketShotType { Defensive, StraightDrive, CoverDrive, Pull, Cut, Lofted }

    /// <summary>Simple input-driven bat swing. Assign the bat pivot in the Inspector.</summary>
    public sealed class CricketBatsmanController : MonoBehaviour
    {
        public Transform batPivot;
        [Min(0.05f)] public float swingDuration = 0.24f;
        [Range(15f, 150f)] public float swingAngle = 75f;
        [Min(0f)] public float swingSpeed = 12f;
        public CricketShotType selectedShot = CricketShotType.StraightDrive;

        public bool IsSwinging { get; private set; }
        public CricketShotType ActiveShot { get; private set; }
        public Vector3 BatVelocity { get; private set; }

        Quaternion restRotation;
        Coroutine swingRoutine;

        void Awake()
        {
            if (batPivot) restRotation = batPivot.localRotation;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) selectedShot = CricketShotType.Defensive;
            if (Input.GetKeyDown(KeyCode.Alpha2)) selectedShot = CricketShotType.StraightDrive;
            if (Input.GetKeyDown(KeyCode.Alpha3)) selectedShot = CricketShotType.CoverDrive;
            if (Input.GetKeyDown(KeyCode.Alpha4)) selectedShot = CricketShotType.Pull;
            if (Input.GetKeyDown(KeyCode.Alpha5)) selectedShot = CricketShotType.Cut;
            if (Input.GetKeyDown(KeyCode.Alpha6)) selectedShot = CricketShotType.Lofted;
            if (Input.GetMouseButtonDown(0)) SwingSelectedShot();
        }

        public void SwingSelectedShot() => Swing(selectedShot);

        public void Swing(CricketShotType shot)
        {
            if (!batPivot || IsSwinging) return;
            ActiveShot = shot;
            if (swingRoutine != null) StopCoroutine(swingRoutine);
            swingRoutine = StartCoroutine(SwingRoutine());
        }

        IEnumerator SwingRoutine()
        {
            IsSwinging = true;
            float direction = ActiveShot == CricketShotType.Pull || ActiveShot == CricketShotType.Cut ? -1f : 1f;
            float elapsed = 0f;
            Quaternion target = restRotation * Quaternion.Euler(0f, 0f, swingAngle * direction);

            while (elapsed < swingDuration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / (swingDuration * 0.5f));
                batPivot.localRotation = Quaternion.Slerp(restRotation, target, t);
                BatVelocity = batPivot.forward * swingSpeed;
                yield return null;
            }

            elapsed = 0f;
            Quaternion swung = batPivot.localRotation;
            while (elapsed < swingDuration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / (swingDuration * 0.5f));
                batPivot.localRotation = Quaternion.Slerp(swung, restRotation, t);
                BatVelocity = batPivot.forward * swingSpeed * (1f - t);
                yield return null;
            }

            batPivot.localRotation = restRotation;
            BatVelocity = Vector3.zero;
            IsSwinging = false;
            swingRoutine = null;
        }
    }
}