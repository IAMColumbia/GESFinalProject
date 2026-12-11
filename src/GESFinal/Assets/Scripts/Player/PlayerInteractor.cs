
using Greed.Interaction;
using System;
using UnityEngine;

namespace Greed.Player
{
    enum InteractorState
    {
        Idle,
        Interacting
    }

    [RequireComponent(
        typeof(PlayerInputs),
        typeof(CharacterController))]

    public class PlayerInteractor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;

        [Header("Player Interaction Settings")]
        [SerializeField] private float interactionRadius = 2f;
        [SerializeField] private LayerMask interactableLayers;

        private PlayerInputs input;
        private CharacterController controller;
        private float elapsed;
        private float duration;
        private InteractorState state = InteractorState.Idle;
        private IInteractable currentTarget;
        private const float MoveCancelThreshold = 0.01f;
        private IInteractable focusedTarget;

        // exposed events for future UI implmentattion
        public event Action<IInteractable> InteractionStarted;
        public event Action<float> InteractionProgressChanged; // 0..1
        public event Action InteractionCancelled;
        public event Action<IInteractable> InteractionCompleted;
        public event Action<IInteractable> FocusChanged; // null = nothing in reach

        private void Awake()
        {
            input = GetComponent<PlayerInputs>();
            controller = GetComponent<CharacterController>();

            if (playerCamera == null)
            {
                Debug.LogError(
                    "PlayerInteractor requires a camera reference.",
                    this
                );
            }
        }

        private void Update()
        {
            SetFocus(state == InteractorState.Idle ? FindTarget() : null);

            switch (state)
            {
                case InteractorState.Idle:
                    if (input.ClearInteractPress()) { TryBeginInteraction(); }
                    break;

                case InteractorState.Interacting:
                    input.ClearInteractPress(); // discard presses made mid-interaction
                    TickInteraction(Time.deltaTime);
                    break;
            }
        }

        private IInteractable FindTarget() => TryGetMouseTarget() ?? TryGetNearestTarget();

        private void SetFocus(IInteractable target)
        {
            if (target == focusedTarget) { return; }
            focusedTarget = target;
            FocusChanged?.Invoke(target);
        }

        private void TryBeginInteraction()
        {
            if (focusedTarget != null) { StartInteraction(focusedTarget); }
        }

        private IInteractable TryGetMouseTarget()
        {
            if (playerCamera == null)
            {
                return null;
            }

            Ray ray = playerCamera.ScreenPointToRay(input.AimInput);

            if (!Physics.Raycast(
                ray,
                out RaycastHit hitInfo,
                playerCamera.farClipPlane,
                interactableLayers))
            {
                return null;
            }

            return GetValidInteractable(hitInfo.collider);
        }
        private bool SupportsClosestPoint(Collider collider)
        {
            return collider is BoxCollider
                || collider is SphereCollider
                || collider is CapsuleCollider
                || (collider is MeshCollider mesh && mesh.convex);
        }

        private IInteractable TryGetNearestTarget()
        {
            Vector3 interactionOrigin = controller.bounds.center;

            Collider[] hitColliders = Physics.OverlapSphere(
                interactionOrigin,
                interactionRadius,
                interactableLayers
            );

            IInteractable nearestTarget = null;
            float nearestDistance = float.PositiveInfinity;

            foreach (Collider hitCollider in hitColliders)
            {
                IInteractable target = GetValidInteractable(hitCollider);

                if (target == null)
                {
                    continue;
                }

                Vector3 closestPoint = SupportsClosestPoint(hitCollider)
                ? hitCollider.ClosestPoint(interactionOrigin)
                : hitCollider.bounds.ClosestPoint(interactionOrigin);

                float distance = Vector3.Distance(
                    interactionOrigin,
                    closestPoint
                );

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTarget = target;
                }
            }

            return nearestTarget;
        }

        private IInteractable GetValidInteractable(Collider targetCollider)
        {
            IInteractable target =
                targetCollider.GetComponentInParent<IInteractable>();

            if (target == null || !target.IsAccessible) { return null; }

            Vector3 closestPoint = SupportsClosestPoint(targetCollider)
                ? targetCollider.ClosestPoint(controller.bounds.center)
                : targetCollider.bounds.ClosestPoint(controller.bounds.center);

            float distance = Vector3.Distance(
                controller.bounds.center,
                closestPoint
            );

            if (distance > interactionRadius)
            {
                return null;
            }

            return target;
        }

        private void StartInteraction(IInteractable target)
        {
            SetFocus(null);
            currentTarget = target;
            duration = target.InteractDuration;
            elapsed = 0f;
            state = InteractorState.Interacting;

            InteractionStarted?.Invoke(target);

            if (duration <= 0f) // instant interactions
            {
                CompleteInteraction();
            }
        }

        private void TickInteraction(float deltaTime)
        {
            if (ShouldCancel())
            {
                CancelInteraction();
                return;
            }

            elapsed += deltaTime;
            InteractionProgressChanged?.Invoke(Mathf.Clamp01(elapsed / duration));

            if (elapsed >= duration)
            {
                CompleteInteraction();
            }
        }

        private bool ShouldCancel()
        {
            return input.MoveInput.sqrMagnitude > MoveCancelThreshold
                || !currentTarget.IsAccessible;
            // TODO: check attacking, dying, out of range - an additional out of range check here would require adjusting IInterface to expose a method for checking distance to the interactor, or passing in the interactor's position to IsAccessible
            // additionally, eventually objects may be able to be broken and we'd need to check for that, currentTarget == null will not catch that
        }

        private void CancelInteraction()
        {
            Debug.Log($"{gameObject} cancelled interaction.");
            ResetInteraction();
            InteractionCancelled?.Invoke();
        }

        private void CompleteInteraction()
        {
            IInteractable completed = currentTarget;
            ResetInteraction(); // reset first so Interact() can't re-enter a half-finished state
            completed.Interact(gameObject);
            InteractionCompleted?.Invoke(completed);
        }

        private void ResetInteraction()
        {
            state = InteractorState.Idle;
            currentTarget = null;
            elapsed = 0f;
            duration = 0f;
        }
    }
}