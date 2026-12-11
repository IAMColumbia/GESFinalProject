
using Greed.Interaction;
using UnityEngine;

namespace Greed.World.Interactables
{
    public class Door : InteractableUnityObject
    {
        [SerializeField] private bool isAccessible = true;
        public override bool IsAccessible => isAccessible;
        public override void Interact(GameObject interactor)
        {
            Debug.Log($"{interactor.name} interacted with the door.");
        }
    }
}
