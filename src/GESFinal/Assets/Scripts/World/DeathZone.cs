using Greed.Player;
using UnityEngine;

namespace Greed.World
{
    public class DeathZone : MonoBehaviour
    {
        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            PlayerRespawn playerRespawn = other.GetComponent<PlayerRespawn>();
            if (playerRespawn != null) { playerRespawn.Respawn(); }
        }
    }
}