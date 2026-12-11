using Greed.Containers;
using Greed.Items;
using UnityEngine;

namespace Greed.SaveLoad
{
    /// <summary>
    /// Maps container save data to container objects in the scene.
    /// </summary>
    public class ContainerSaveMapper
    {
        private readonly ItemDatabase database;

        public ContainerSaveMapper(ItemDatabase database)
        {
            this.database = database ?? throw new System.ArgumentNullException(nameof(database));
        }

        public ContainerSaveData ToSaveData(ItemContainer container)
        {
            var data = new ContainerSaveData();

            for (int i = 0; i < container.Capacity; i++)
            {
                ItemInstance item = container.GetItemAt(i);
                if (item == null) { continue; }

                data.slots.Add(new SlotSaveData
                {
                    slot = i,
                    item = new ItemSaveData
                    {
                        itemId = item.Definition.Id,
                        quantity = item.Quantity
                    }
                });
            }
            return data;
        }

        public void ApplyTo(ItemContainer container, ContainerSaveData data)
        {
            if (data == null || data.slots == null) { return; }

            foreach (SlotSaveData entry in data.slots)
            {
                if (TryBuildItem(entry, out ItemInstance item) && !container.TrySetAt(entry.slot, item))
                {
                    Debug.LogWarning($"Save slot {entry.slot} is out of rangeg or already occupied and has been skipped.");
                }
            }
        }

        private bool TryBuildItem(SlotSaveData entry, out ItemInstance item)
        {
            item = null;

            if (entry == null || entry.item == null)
            {
                Debug.LogWarning("Save entry is missing item data. Skipped.");
                return false;
            }

            if (!database.TryGetDefinition(entry.item.itemId, out ItemDefinition definition))
            {
                Debug.LogWarning($"Unknown item id '{entry.item.itemId}' in save. Skipped.");
                return false;
            }

            if (entry.item.quantity < 1 || entry.item.quantity > definition.MaxStackSize)
            {
                Debug.LogWarning($"Invalid quantity {entry.item.quantity} for '{definition.Id}'. Skipped.");
                return false;
            }

            item = new ItemInstance(definition, entry.item.quantity);
            return true;
        }
    }
}