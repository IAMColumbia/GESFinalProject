using Greed.Containers;
using Greed.Items;
using System;
using UnityEngine;

namespace Greed.UI
{
    /// <summary>
    /// Which slot (in which container) the player has selected. UI state only.
    /// Shared by every container window.
    /// </summary>
    public class SlotSelection : MonoBehaviour
    {
        private ItemContainer container;
        private int index;

        public event Action SelectionChanged;

        // always the current contents of the selected slot, or null if empty or nothing selected.
        public ItemInstance SelectedItem => container?.GetItemAt(index);

        public bool IsSelected(ItemContainer other, int otherIndex) =>
            container != null && other == container && otherIndex == index;

        public void Select(ItemContainer newContainer, int newIndex)
        {
            if (IsSelected(newContainer, newIndex)) { return; }

            Detach();
            container = newContainer;
            index = newIndex;
            container.SlotChanged += HandleSlotChanged;
            SelectionChanged?.Invoke();
        }

        public void Clear()
        {
            if (container == null) { return; }

            Detach();
            SelectionChanged?.Invoke();
        }

        public void ClearIfFrom(ItemContainer other)
        {
            if (container != null && container == other) { Clear(); }
        }

        private void HandleSlotChanged(int changedIndex)
        {
            // the selected slot's contents changed, so listeners (the button) should re-check
            if (changedIndex == index) { SelectionChanged?.Invoke(); }
        }

        private void Detach()
        {
            if (container != null) { container.SlotChanged -= HandleSlotChanged; }
            container = null;
        }

        private void OnDestroy() => Detach();
    }
}