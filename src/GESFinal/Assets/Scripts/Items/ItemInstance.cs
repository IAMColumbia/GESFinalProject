using System;

namespace Greed.Items
{
    public class ItemInstance
    {
        /// <summary>
        /// Represents a specific instance of an item, with a definition and quantity
        /// to be used by containers.
        /// Does not contain any unique data for each item.
        /// </summary>
        public ItemDefinition Definition { get; }
        public int Quantity { get; private set; }
        public int RemainingSpace => Definition.MaxStackSize - Quantity;
        public ItemInstance(ItemDefinition definition, int quantity)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (quantity < 1 || quantity > definition.MaxStackSize)
                throw new ArgumentOutOfRangeException(nameof(quantity),
                    $"Quantity {quantity} must be 1..{definition.MaxStackSize} for {definition.Id}");

            Definition = definition;
            Quantity = quantity;
        }
        public bool CanStackWith(ItemInstance other) => other != null && other.Definition == Definition;
        public void Remove(int amount)   // must leave at least 1
        {
            if (amount < 1 || amount >= Quantity) throw new ArgumentOutOfRangeException(nameof(amount));
            Quantity -= amount;
        }
        /// <summary>
        /// Returns how many items were accepted.
        /// </summary>
        public int Add(int amount)
        {
            if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));
            int accepted = Math.Min(amount, RemainingSpace);
            Quantity += accepted;
            return accepted;
        }
        private ItemInstance CreateOverflowItem(int amount)
        {
            ItemInstance newInstance = new ItemInstance(Definition, amount);
            return newInstance;
        }
    }
}