using Greed.Interaction;
using Greed.Player;
using TMPro;
using UnityEngine;

namespace Greed.UI
{
    /// <summary>
    /// Shows the focused target's prompt and a progress bar while interacting.
    /// Lives on an always-active UI object.
    /// </summary>
    public class InteractionHud : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor playerInteractor;

        [Header("Prompt")]
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private string promptFormat = "[Hold E] {0}";

        [Header("Progress")]
        [SerializeField] private GameObject progressRoot;
        [SerializeField] private RectTransform progressFill;

        private void Awake()
        {
            promptRoot.SetActive(false);
            progressRoot.SetActive(false);
        }

        private void OnEnable()
        {
            playerInteractor.FocusChanged += HandleFocusChanged;
            playerInteractor.InteractionStarted += HandleStarted;
            playerInteractor.InteractionProgressChanged += HandleProgress;
            playerInteractor.InteractionCancelled += HideProgress;
            playerInteractor.InteractionCompleted += HandleCompleted;
        }

        private void OnDisable()
        {
            playerInteractor.FocusChanged -= HandleFocusChanged;
            playerInteractor.InteractionStarted -= HandleStarted;
            playerInteractor.InteractionProgressChanged -= HandleProgress;
            playerInteractor.InteractionCancelled -= HideProgress;
            playerInteractor.InteractionCompleted -= HandleCompleted;
        }

        private void HandleFocusChanged(IInteractable target)
        {
            promptRoot.SetActive(target != null);
            if (target != null) { promptText.text = string.Format(promptFormat, target.InteractionPrompt); }
        }

        private void HandleStarted(IInteractable target)
        {
            SetProgress(0f);
            progressRoot.SetActive(true);
        }

        private void HandleProgress(float normalized) => SetProgress(normalized);
        private void HandleCompleted(IInteractable target) => HideProgress();
        private void HideProgress() => progressRoot.SetActive(false);

        private void SetProgress(float normalized)
        {
            progressFill.localScale = new Vector3(Mathf.Clamp01(normalized), 1f, 1f);
        }
    }
}