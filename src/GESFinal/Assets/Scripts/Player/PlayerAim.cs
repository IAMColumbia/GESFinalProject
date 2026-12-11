
using UnityEngine;

namespace Greed.Player
{
    /// <summary>
    /// Finds player's mouse position in world space and calculates the direction to aim in.
    /// </summary>
    [RequireComponent(typeof(PlayerInputs))]
    public class PlayerAim : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;

        public Vector3 AimDirection { get; private set; }
        public Vector3 AimTargetPosition { get; private set; }

        private PlayerInputs input;

        private void Awake()
        {
            input = GetComponent<PlayerInputs>();

            if (playerCamera == null)
            {
                Debug.LogError(
                    "PlayerAim requires a camera reference.",
                    this
                );
            }
        }

        private void Update()
        {
            UpdateAim();
        }

        private void UpdateAim()
        {
            if (playerCamera == null) { return; }

            Ray aimRay = playerCamera.ScreenPointToRay(input.AimInput);

            Plane aimPlane = new Plane(
                Vector3.up,
                new Vector3(0f, transform.position.y, 0f) // using a plane based on player height to discern where they're aiming
            );

            if (!aimPlane.Raycast(aimRay, out float distance)) { return; } // quits if it finds no intersection

            AimTargetPosition = aimRay.GetPoint(distance);

            Vector3 direction = AimTargetPosition - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f) { return; } // avoids rotation weirdness for if aiming at self

            AimDirection = direction.normalized;
        }
    }
}
