
using UnityEngine;

namespace Greed.Player
{
    /// <summary>
    /// Handles Player direction.
    /// </summary>
    public class PlayerFacing : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform visualRoot;

        [Header("Rotation Settings")]
        [SerializeField, Range(0f, 0.5f)]
        private float rotationSmoothTime = 0.12f;

        private PlayerInputs input;

        private float rotationVelocity;
        private bool facingOverrideActive; // for attacking in different directions than movement

        private void Awake()
        {
            input = GetComponent<PlayerInputs>();
        }

        private void Update()
        {
            if (facingOverrideActive)
            {
                return;
            }

            RotateTowardsMovement();
        }

        private void RotateTowardsMovement()
        {
            Vector2 moveInput = input.MoveInput;

            if (moveInput.sqrMagnitude < 0.001f) // no rotation when not moving prevents random/weird rotation
            {
                return;
            }

            Vector3 moveDirection = new Vector3(
                moveInput.x,
                0f,
                moveInput.y
            ).normalized;

            float targetRotation = Mathf.Atan2(
                moveDirection.x,
                moveDirection.z
            ) * Mathf.Rad2Deg;

            float currentRotation = visualRoot.eulerAngles.y;

            float rotation = Mathf.SmoothDampAngle(
                currentRotation,
                targetRotation,
                ref rotationVelocity,
                rotationSmoothTime
            );

            visualRoot.rotation = Quaternion.Euler(0f, rotation, 0f);
        }

        public void SetFacingOverride(Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            facingOverrideActive = true;

            visualRoot.rotation = Quaternion.LookRotation( // actions 'snap' player rotation instead of moving smoothly
                direction.normalized,
                Vector3.up
            );

            rotationVelocity = 0f;
        }

        public void ClearFacingOverride()
        {
            facingOverrideActive = false;
            rotationVelocity = 0f;
        }
    }
}
