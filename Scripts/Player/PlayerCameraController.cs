using FishNet.Object;
using System.Globalization;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCameraController : NetworkBehaviour
{
    [SerializeField] private Transform cinemachineCameraTarget;
    [SerializeField] private CinemachineCamera defaultCamera;
    [SerializeField] private CinemachineCamera aimCamera;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!IsOwner)
            return;

        BindCamera();
    }

    private void BindCamera()
    {
        var defaultCam = GameObject.Find("Third Person Camera")?.GetComponent<CinemachineCamera>();
        var aimCam = GameObject.Find("Third Person Aim Camera")?.GetComponent<CinemachineCamera>();

        if (defaultCam == null || aimCam == null)
        {
            Debug.LogError("Camera not found in scene!");
            return;
        }

        defaultCamera = defaultCam;
        aimCamera = aimCam;

        defaultCamera.Follow = cinemachineCameraTarget;
        defaultCamera.LookAt = cinemachineCameraTarget;

        aimCamera.Follow = cinemachineCameraTarget;
        aimCamera.LookAt = cinemachineCameraTarget;
    }

    public void EnterAim()
    {
        if (!IsOwner) return;
        defaultCamera.Priority = 10;
        aimCamera.Priority = 20;
    }

    public void ExitAim()
    {
        if (!IsOwner) return;   
        defaultCamera.Priority = 20;
        aimCamera.Priority = 10;
    }
}
