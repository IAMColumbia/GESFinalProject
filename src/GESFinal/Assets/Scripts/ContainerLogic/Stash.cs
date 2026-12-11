using Greed.Containers;
using Greed.Interaction;
using UnityEngine;

namespace Greed.Containers
{
    /// <summary>
    /// The Stash is the hub world item container.
    /// Player can safely store items retrieved from the dungeon here 
    /// and it is persistent across game sessions.
    /// </summary>
    public class Stash : InteractableUnityObject, IContainerSource
    {
        [SerializeField, Min(1)] private int capacity = 24;
        [SerializeField] private string displayName = "Stash";

        public string DisplayName => displayName;
        public ItemContainer Container { get; private set; }

        private void Awake() { Container = new ItemContainer(capacity); }

        public override void Interact(GameObject interactor) { } // stash is always accessible, no special interaction logic needed, but presenter needs to open it
    }
}