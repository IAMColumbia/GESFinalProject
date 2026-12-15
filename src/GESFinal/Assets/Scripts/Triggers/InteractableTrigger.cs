using Greed.Interaction;
using UnityEngine;
using UnityEngine.Events;

public class InteractableTrigger : InteractableUnityObject
{
    [SerializeField] private UnityEvent onInteractedWith;

    public override void Interact(GameObject playerInteractor)
    {
        onInteractedWith?.Invoke();
    }
}
