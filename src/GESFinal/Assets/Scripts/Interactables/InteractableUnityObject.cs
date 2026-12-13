
using UnityEngine;

namespace Greed.Interaction
{
    public abstract class InteractableUnityObject : MonoBehaviour, IInteractable
    {
        [Header("Interaction Settings")]
        [SerializeField] private float interactDuration = 2f;
        [SerializeField] private string interactionPrompt = "Interact";
        [SerializeField] private Sprite icon;

        public float InteractDuration => interactDuration;
        public virtual bool IsAccessible => true;
        public virtual string InteractionPrompt => interactionPrompt;
        public Sprite Icon => icon;
        public abstract void Interact(GameObject interactor);
    }
}
