using Greed.Containers;
using Greed.Interaction;
using Greed.Items;
using UnityEngine;
namespace Greed.Interaction
{
    public class ItemPickup : InteractableUnityObject
    {
        [Header("Pickup")]
        [SerializeField] private ItemDefinition item;
        [SerializeField] private int quantity = 1;
        [SerializeField] private bool destroyOnPickup = true;

        public override void Interact(GameObject interactor)
        {
            if (item == null) { Debug.LogError($"{name} has no item assigned.", this); return; }

            if (!interactor.TryGetComponent(out PlayerInventory inventory)) { return; }

            ItemInstance leftover = inventory.Container.Add(new ItemInstance(item, quantity));

            if (leftover == null)
            {
                if (destroyOnPickup)
                {
                    Destroy(gameObject);
                }
                return;
            }

            quantity = leftover.Quantity;
            Debug.Log("Item impartially collected.");
        }

        private void OnValidate()
        {
            if (item != null) { quantity = Mathf.Clamp(quantity, 1, item.MaxStackSize); }
        }
    }
}