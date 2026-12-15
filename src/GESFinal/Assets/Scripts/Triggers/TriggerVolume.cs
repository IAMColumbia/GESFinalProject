using UnityEngine;
using UnityEngine.Events;

public class TriggerVolume : MonoBehaviour
{
    [SerializeField] private UnityEvent onPlayerEnter;
    [SerializeField] private bool isReusable;

    private bool hasBeenTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isReusable || !hasBeenTriggered)
            {
                onPlayerEnter?.Invoke(); hasBeenTriggered = true;
            }
        }
    }
}
