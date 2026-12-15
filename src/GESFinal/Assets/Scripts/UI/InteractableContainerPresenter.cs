using Greed.Containers;
using Greed.Interaction;
using Greed.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Greed.UI
{
    /// <summary>
    /// Presenter for a container window for interactables, like chests.
    /// Handles the coupling of interaction and inventory systems with the UI.
    /// Should live on a persistent UI root object like a Canvas.
    /// </summary>
    public class InteractableContainerPresenter : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private GameObject windowRoot;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private ContainerView containerView;

        private void Awake()
        {
            windowRoot.SetActive(false);
        }

        private void OnEnable()
        {
            playerInteractor.InteractionCompleted += HandleInteractionCompleted;
            closeButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            playerInteractor.InteractionCompleted -= HandleInteractionCompleted;
            closeButton.onClick.RemoveListener(Close);
        }

        private void HandleInteractionCompleted(IInteractable target)
        {
            if (target is IContainerSource source) { Open(source); }
        }

        private void Open(IContainerSource source)
        {
            titleText.text = source.DisplayName;
            closeButton.GetComponentInChildren<TMP_Text>().text = $"Close {source.DisplayName}";
            containerView.Bind(source.Container);
            windowRoot.SetActive(true);
        }

        private void Close()
        {
            containerView.Unbind();
            windowRoot.SetActive(false);
        }

    }
}