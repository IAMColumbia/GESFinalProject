using Unity.Cinemachine;
using UnityEngine;


public class CameraTargetSwapper : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private string playerTag = "Player";

    private Transform targetA;
    private Transform targetB;

    public bool isTargetA = true;

    private void Awake()
    {
        targetA = transform.GetChild(0);
        targetB = transform.GetChild(1);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        SwapCameraTargets();
    }

    public void SwapCameraTargets()
    {
        isTargetA = !isTargetA;
        cinemachineCamera.Target.TrackingTarget = isTargetA ? targetA : targetB;
    }
}
