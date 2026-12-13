using Greed.Items;
using PlasticPipe.PlasticProtocol.Messages;
using System;

namespace Greed.Containers
{
    public class ItemContainer
    {
        private readonly ItemInstance[] slots;
        public int Capacity => slots.Length;
        public event Action<int> SlotChanged;

        public ItemContainer(int capacity)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new ItemInstance[capacity];
        }

        public ItemInstance GetItemAt(int index) => slots[index];

        private bool IsValidIndex(int index) => index >= 0 && index < slots.Length;

        public ItemInstance Add(ItemInstance itemToAdd)
        {
            if (itemToAdd == null) throw new ArgumentNullException(nameof(itemToAdd));


            // Pass 1: top up existing stacks
            for (int i = 0; i < slots.Length; i++)
            {
                ItemInstance slot = slots[i];
                if (slot == null || !slot.CanStackWith(itemToAdd) || slot.RemainingSpace == 0) continue;

                int accepted = Math.Min(slot.RemainingSpace, itemToAdd.Quantity);
                slot.Add(accepted);
                SlotChanged?.Invoke(i);

                if (accepted == itemToAdd.Quantity) return null;
                itemToAdd.Remove(accepted);
            }

            // Pass 2: first empty slot (a stack always fits in an empty slot)
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null) continue;
                slots[i] = itemToAdd;
                SlotChanged?.Invoke(i);
                return null;
            }

            return itemToAdd; // leftover
        }

        public bool TryRemoveAt(int index, out ItemInstance removed)
        {
            removed = null;

            if (!IsValidIndex(index) || slots[index] == null) return false;

            removed = slots[index];
            slots[index] = null;
            SlotChanged?.Invoke(index);
            return true;
        }
        public bool TryMove(int fromIndex, ItemContainer targetContainer, int toIndex)
        {
            if (targetContainer == null || !IsValidIndex(fromIndex) || !targetContainer.IsValidIndex(toIndex)) return false;
            if (targetContainer == this && fromIndex == toIndex) return false; //prevent errors from moving onto oneself

            ItemInstance source = slots[fromIndex];
            if (source == null) return false;

            ItemInstance destination = targetContainer.slots[toIndex];

            if (destination == null) // move
            {
                targetContainer.slots[toIndex] = source;
                slots[fromIndex] = null;
            }
            else if (destination.CanStackWith(source) && destination.RemainingSpace > 0) // stack
            {
                int moved = Math.Min(destination.RemainingSpace, source.Quantity);
                destination.Add(moved);
                if (moved == source.Quantity) slots[fromIndex] = null;
                else source.Remove(moved);
            }
            else // swap
            {
                targetContainer.slots[toIndex] = source;
                slots[fromIndex] = destination;
            }

            SlotChanged?.Invoke(fromIndex);
            targetContainer.SlotChanged?.Invoke(toIndex);
            return true;
        }

        public bool TrySetAt(int index, ItemInstance item)
        {
            if (item == null || !IsValidIndex(index) || slots[index] != null) { return false; }

            slots[index] = item;
            SlotChanged?.Invoke(index);
            return true;
        }

        public void Clear()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) { continue; }
                slots[i] = null;
                SlotChanged?.Invoke(i);
            }
        }

        public int CountOf(ItemDefinition definition)
        {
            int total = 0;
            foreach (ItemInstance slot in slots)
            {
                if (slot != null && slot.Definition == definition) { total += slot.Quantity; }
            }
            return total;
        }

        public bool Contains(ItemDefinition definition, int quantity = 1) => CountOf(definition) >= quantity;

        public bool TryConsume(ItemDefinition definition, int quantity = 1)
        {
            if (quantity < 1 || !Contains(definition, quantity)) { return false; }

            int remaining = quantity;

            for (int i = 9; i < slots.Length && remaining > 0; i++)
            {
                ItemInstance slot = slots[i];
                if (slot == null || slot.Definition != definition) { continue; }
                if (slot.Quantity <= remaining)
                {
                    remaining -= slot.Quantity;
                    slots[i] = null;
                }
                else
                {
                    slot.Remove(remaining);
                    remaining = 0;
                }
                SlotChanged?.Invoke(i);
            }

            return true;
        }
    }
}