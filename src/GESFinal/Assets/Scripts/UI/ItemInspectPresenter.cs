using Greed.Items;
using UnityEngine;
using UnityEngine.UI;

namespace Greed.UI
{
    /// <summary>
    /// Connects the selection to the Inspect button and the popup. Lives on the Canvas (always active).
    /// </summary>
    public class ItemInspectPresenter : MonoBehaviour
    {
        [SerializeField] private SlotSelection selection;
        [SerializeField] private Button inspectButton;
        [SerializeField] private ItemInspectWindow window;

        private void OnEnable()
        {
            selection.SelectionChanged += RefreshButton;
            inspectButton.onClick.AddListener(Inspect);
            RefreshButton();
        }

        private void OnDisable()
        {
            selection.SelectionChanged -= RefreshButton;
            inspectButton.onClick.RemoveListener(Inspect);
        }

        private void RefreshButton() => inspectButton.interactable = selection.SelectedItem != null;

        private void Inspect()
        {
            ItemInstance item = selection.SelectedItem;
            if (item != null) { window.Show(item); }
        }
    }
}