using Greed.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Greed.UI
{
    /// <summary>
    /// Popup showing one item's details. Pure view: it knows nothing about selection or containers.
    /// This component lives on an always-active object; the visible part is panelRoot.
    /// </summary>
    public class ItemInspectWindow : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Button closeButton;

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);
            Hide();
        }

        public void Show(ItemInstance item)
        {
            ItemDefinition definition = item.Definition;

            icon.sprite = definition.Icon;
            icon.enabled = definition.Icon != null;
            nameText.text = definition.DisplayName;
            descriptionText.text = string.IsNullOrWhiteSpace(definition.Description)
                ? "No description."
                : definition.Description;

            panelRoot.SetActive(true);
        }

        public void Hide() => panelRoot.SetActive(false);
    }
}