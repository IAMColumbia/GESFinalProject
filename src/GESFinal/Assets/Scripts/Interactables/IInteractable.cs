using UnityEngine;
namespace Greed.Interaction
{
    public interface IInteractable
    {
        float InteractDuration { get; }
        bool IsAccessible { get; }
        string InteractionPrompt { get; }

        void Interact(GameObject interactor); // maybe in the future i change gameobject to a string or int to represent an id of what the interactor is rather than the object itself?
    }
}