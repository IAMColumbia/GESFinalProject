using Greed.Interaction;
using Greed.Items;
using System.Collections.Generic;
using UnityEngine;

namespace Greed.World.Interactables
{
    public class WorkingTestChest : InteractableUnityObject
    {
        [Header("Chest Settings")]
        [SerializeField] private bool isAccessible = true;
        [SerializeField] private LootTable lootTable;

        private List<ItemInstance> contents;

        public override bool IsAccessible => isAccessible;
        public IReadOnlyList<ItemInstance> Contents => contents;

        public override void Interact(GameObject interactor)
        {
            if (contents == null) { RollLoot(); }
        }

        private void RollLoot()
        {
            if (lootTable == null)
            {
                Debug.LogError("Assign a LootTable first.", this);
                return;
            }

            contents = new LootGenerator(new System.Random()).Generate(lootTable);
        }
    }
}