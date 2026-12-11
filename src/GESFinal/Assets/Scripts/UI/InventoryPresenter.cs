using Greed.Containers;
using Greed.Player;
using UnityEngine;

namespace Greed.UI
{
    public class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerInputs input;
        [SerializeField] private ContainerView containerView;
        [SerializeField] private GameObject windowRoot;

        private void Start()
        {
            containerView.Bind(inventory.Container);
            windowRoot.SetActive(false);
        }

        private void Update()
        {
            if (input.ClearInventoryToggle())
                windowRoot.SetActive(!windowRoot.activeSelf);
        }
    }
}