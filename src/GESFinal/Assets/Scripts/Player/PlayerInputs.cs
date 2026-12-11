
using UnityEngine;
using UnityEngine.InputSystem;

namespace Greed.Player
{
    public class PlayerInputs : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 AimInput { get; private set; }
        public bool JumpInput { get; private set; }
        public bool SprintInput { get; private set; }
        public bool InteractInput { get; private set; }
        public bool InteractPressedThisFrame { get; private set; } // used to detect if the interact button was pressed this frame, for one-time interactions. begins to bloat the once elegant and sleek inputs class, but it is input functionality...
        public bool InventoryTogglePressed { get; private set; }

        public void OnMove(InputValue value) { MoveInput = value.Get<Vector2>(); }
        public void OnAim(InputValue value) { AimInput = value.Get<Vector2>(); }
        public void OnJump(InputValue value) { JumpInput = value.isPressed; }
        public void OnSprint(InputValue value) { SprintInput = value.isPressed; }
        public void OnToggleInventory(InputValue value) { if (value.isPressed) { InventoryTogglePressed = true; } }
        public void OnInteract(InputValue value)
        {
            InteractInput = value.isPressed;

            if (value.isPressed)
            {
                InteractPressedThisFrame = true;
            }
        }

        public void ClearJumpInput() { JumpInput = false; }
        public void ClearSprintInput() { SprintInput = false; }
        public bool ClearInventoryToggle()
        {
            bool pressed = InventoryTogglePressed;
            InventoryTogglePressed = false;
            return pressed;
        }
        public bool ClearInteractPress()
        {
            if (!InteractPressedThisFrame)
            {
                return false;
            }

            InteractPressedThisFrame = false;
            return true;
        }
    }
}
