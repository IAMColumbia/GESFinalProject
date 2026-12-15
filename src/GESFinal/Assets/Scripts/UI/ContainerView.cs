using Greed.Containers;
using System.Collections.Generic;
using UnityEngine;

namespace Greed.UI
{
    /// <summary>
    /// UI element for a whole container, which consists of multiple slots (SlotView).
    /// UI strictly, does not touch interactables or containers.
    /// </summary>
    public class ContainerView : MonoBehaviour
    {
        [SerializeField] private SlotView slotPrefab;
        [SerializeField] private Transform slotParent;
        [SerializeField] private DragVisual dragVisual;
        [SerializeField] private SlotSelection selection;

        private List<SlotView> slotViews = new List<SlotView>();
        private ItemContainer boundContainer;

        public void Bind(ItemContainer container)
        {
            Unbind(); // Unbind any previous container
            boundContainer = container;

            for (int i = 0; i < container.Capacity; i++)
            {
                SlotView slot = Instantiate(slotPrefab, slotParent);
                slot.Initialize(boundContainer, i, dragVisual, selection);
                slot.Render(container.GetItemAt(i));
                slotViews.Add(slot);
            }
            container.SlotChanged += HandleSlotChanged;
            selection.SelectionChanged += RefreshHighlights;
        }

        public void Unbind()
        {
            if (boundContainer != null)
            {
                boundContainer.SlotChanged -= HandleSlotChanged;

                if (selection != null)
                {
                    selection.SelectionChanged -= RefreshHighlights;
                    selection.ClearIfFrom(boundContainer); // a closed window can't keep a selection
                }

                boundContainer = null;
            }

            foreach (SlotView slot in slotViews) { Destroy(slot.gameObject); }
            slotViews.Clear();
        }

        private void HandleSlotChanged(int index)
        {
            slotViews[index].Render(boundContainer.GetItemAt(index));
        }

        private void OnDestroy() => Unbind();

        private void RefreshHighlights()
        {
            for (int i = 0; i < slotViews.Count; i++)
            {
                slotViews[i].SetSelected(selection.IsSelected(boundContainer, i));
            }
        }
    }
}