using Greed.Containers;
using Greed.Interaction;
using Greed.Items;
using UnityEngine;

namespace Greed.Containers
{
    public class Chest : InteractableUnityObject, IContainerSource
    {
        [Header("Chest Settings")]
        [SerializeField] private bool isAccessible = true; // for locking
        [SerializeField] private LootTable lootTable;
        [SerializeField] private string displayName = "Chest";
        [SerializeField, Min(1)] private int capacity = 12;

        private bool hasGeneratedLoot = false;
        public string DisplayName => displayName;
        public ItemContainer Container { get; private set; }
        public override bool IsAccessible => isAccessible;

        protected void Awake()
        {
            Container = new ItemContainer(capacity);
        }
        public override void Interact(GameObject interactor)
        {
            if (hasGeneratedLoot) { return; }
            GenerateLoot();
            for (int i = 0; i < Container.Capacity; i++)
            {
                ItemInstance item = Container.GetItemAt(i);
                if (item != null) Debug.Log($"Slot {i}: {item.Definition.DisplayName} x{item.Quantity}");
            }
        }

        private void GenerateLoot()
        {
            if (lootTable == null) { Debug.LogWarning($"{name} has no loot table assigned.", this); return; }

            var generator = new LootGenerator(new System.Random());

            foreach (ItemInstance item in generator.Generate(lootTable))
            {
                ItemInstance leftover = Container.Add(item);

                if (leftover != null)
                {
                    Debug.LogWarning($"{name} is full. Lost {leftover.Quantity}x{leftover.Definition}", this);
                }
            }
            hasGeneratedLoot = true;
        }
    }
}