
using Greed.Interaction;
using Greed.Player;
using UnityEngine;

namespace Greed.World.Interactables
{
    public class Door : InteractableUnityObject
    {
        private Animator doorAnimator;
        private bool doorToggle = false;
        [SerializeField] private bool locked;

        public bool Locked => locked;

        public void Awake()
        {
            doorAnimator = GetComponentInParent<Animator>();
        }

        public void Start()
        {
            if (doorAnimator == null)
            {
                Debug.LogError("Door Animator was not found.");
            }
            doorAnimator.SetBool("isOpen", doorToggle);
        }

        public override void Interact(GameObject playerInteractor)
        {
            DoInteract(playerInteractor);
        }

        protected void DoInteract(GameObject playerInteractor)
        {
            if (!locked)
            {
                doorToggle = !doorToggle;
                doorAnimator.SetBool("isOpen", doorToggle);
                Debug.Log("Door was interacted with!");
            }
        }

        public void ToggleLockDoor() { locked = !locked; }
    }
}
