
using Greed.Containers;
using Greed.Interaction;
using Greed.Items;
using Greed.Player;
using UnityEngine;

namespace Greed.World.Interactables
{
    public class Door : InteractableUnityObject
    {
        private Animator doorAnimator;
        private bool doorToggle = false;

        [Header("Lock Settings")]
        [SerializeField] private bool locked;
        [SerializeField] private ItemDefinition requiredKey;
        [SerializeField] private bool consumeKey = true;

        public bool Locked => locked;

        public override string InteractionPrompt =>
            locked && requiredKey != null
                ? $"Locked - needs {requiredKey.DisplayName}"
                : base.InteractionPrompt;

        public override void Interact(GameObject playerInteractor)
        {
            if (locked && !TryUnlock(playerInteractor)) { return; }

            doorToggle = !doorToggle;
            doorAnimator.SetBool("isOpen", doorToggle);
        }

        private bool TryUnlock(GameObject interactor)
        {
            if (requiredKey == null) { return false; }   // locked with no key assigned stays locked
            if (!interactor.TryGetComponent(out PlayerInventory inventory)) { return false; }

            if (!inventory.Container.Contains(requiredKey)) { return false; }

            if (consumeKey) { inventory.Container.TryConsume(requiredKey); }

            locked = false;
            return true;
        }

        private void Awake()
        {
            doorAnimator = GetComponentInParent<Animator>();
        }

        private void Start()
        {
            if (doorAnimator == null) { Debug.LogError("Door Animator was not found."); return; }
            doorAnimator.SetBool("isOpen", doorToggle);
        }
    }
}
