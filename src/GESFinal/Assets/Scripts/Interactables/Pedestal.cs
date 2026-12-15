using Greed.Containers;
using Greed.Interaction;
using Greed.Items;
using PlasticPipe.PlasticProtocol.Client.Proxies;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace Greed.Interaction
{
    public class Pedestal : InteractableUnityObject
    {
        [Header("Lock Settings")]
        [SerializeField] private bool locked;
        [SerializeField] private ItemDefinition requiredKey;
        [SerializeField] private bool consumeKey = true;
        [SerializeField] private GameObject changedObject;

        public bool Locked => locked;

        public override string InteractionPrompt =>
            locked && requiredKey != null
                ? $"An empty looking pedestal."
                : base.InteractionPrompt;

        public override void Interact(GameObject playerInteractor)
        {
            if (locked && !TryUnlock(playerInteractor)) { return; }
            changedObject.SetActive(false);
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
    }
}