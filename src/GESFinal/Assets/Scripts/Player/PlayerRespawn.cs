using Greed.Containers;
using System;
using UnityEngine;

namespace Greed.Player
{
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private bool clearInventoryOnRespawn = true;
        [SerializeField] private CameraTargetSwapper cameraSwapper;

        private CharacterController controller;

        public event Action Respawned; // to implement 'you died' message

        private void Awake() => controller = GetComponent<CharacterController>();

        public void Respawn()
        {
            controller.enabled = false; // disable controller to avoid it overriding the position change
            transform.position = respawnPoint.position;
            controller.enabled = true; // re-enable controller after position change

            if (clearInventoryOnRespawn) { inventory.Container.Clear(); }
            Respawned?.Invoke();

            if (cameraSwapper != null)
            {
                if (!cameraSwapper.isTargetA) { cameraSwapper.SwapCameraTargets(); }
            }
        }
    }
}