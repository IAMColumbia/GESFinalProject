using Greed.Interaction;
using Greed.Items;
using Greed.Player;
using Greed.World.Interactables;
using UnityEngine;
/// <summary>
/// Temporary debug overlay for displaying the contents of a chest when the player interacts with it.
/// Made for Proof of Concept
/// </summary>

namespace Greed.UI
{
    public class LootDebugOverlay : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor playerInteractor;

        private WorkingTestChest openChest;

        private void OnEnable() => playerInteractor.InteractionCompleted += HandleCompleted;
        private void OnDisable() => playerInteractor.InteractionCompleted -= HandleCompleted;

        private void HandleCompleted(IInteractable target)
        {
            openChest = target as WorkingTestChest;
        }

        private void OnGUI()
        {
            if (openChest == null || openChest.Contents == null) { return; }

            GUILayout.BeginArea(new Rect(Screen.width / 2f - 150f, Screen.height / 2f - 150f, 300f, 300f), GUI.skin.box);
            GUILayout.Label("Chest");

            foreach (ItemInstance item in openChest.Contents)
            {
                GUILayout.Label($"{item.Definition.DisplayName} x{item.Quantity}");
            }

            if (GUILayout.Button("Close")) { openChest = null; }
            GUILayout.EndArea();
        }
    }
}