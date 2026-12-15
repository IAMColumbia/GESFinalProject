using Greed.Containers;
using Greed.Items;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;
/// <summary>
/// Represents a single slot in the inventory.
/// Strictly UI, does not touch interactables or containers.
/// </summary>

namespace Greed.UI
{
    public class SlotView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text quantityText;
        [SerializeField] private GameObject selectionHighlight;

        private ItemContainer container;
        private DragVisual dragVisual;
        private SlotSelection selection;

        public int Index { get; private set; }

        public void Initialize(ItemContainer owner, int index, DragVisual visual, SlotSelection slotSelection)
        {

            container = owner;
            dragVisual = visual;
            Index = index;
            selection = slotSelection;
            SetSelected(false);
            Render(null);
        }

        public void Render(ItemInstance item)
        {
            bool hasItem = item != null;

            icon.sprite = hasItem ? item.Definition.Icon : null;
            icon.enabled = icon.sprite != null; // missing sprite to clearly indicate empty slot

            bool showQuantity = hasItem && item.Quantity > 1;
            quantityText.enabled = showQuantity;
            if (showQuantity) { quantityText.text = item.Quantity.ToString(); }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            ItemInstance item = container.GetItemAt(Index);
            if (item == null || item.Definition.Icon == null) { return; } // prevents any visual from moving an item without an icon, but still allows the item to be moved by OnDrop
            dragVisual.Show(item.Definition.Icon);
            dragVisual.Follow(eventData.position);
        }

        public void OnDrag(PointerEventData eventData) => dragVisual.Follow(eventData.position);

        public void OnEndDrag(PointerEventData eventData) => dragVisual.Hide();

        public void OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null) { return; }
            SlotView source = eventData.pointerDrag.GetComponent<SlotView>();
            if (source == null) { return; }

            source.container.TryMove(source.Index, container, Index);
        }
        public void SetSelected(bool selected) => selectionHighlight.SetActive(selected);
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) { return; }
            selection.Select(container, Index);
        }
    }
}