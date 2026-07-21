using Assets.StarterAssets.ThirdPersonController.Scripts;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Serializing.Helping;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.U2D;

public class PlayerCharacterAimController : NetworkBehaviour
{
    [SerializeField] private Transform playerCharacter;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform spineBone;
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private CombatStateManager combatStateManager;
    [SerializeField] private ThirdPersonController thirdPersonController;
    [SerializeField] private float characterBlendSpeed = 10f;

    private Quaternion _originalSpineBoneRotation;
    private Quaternion _characterCameraRotation;
    private Quaternion _spineCameraRotation;
    private NetworkObject _networkObject;
    private readonly SyncVar<Quaternion> _syncedCameraDirection = new();

    private float _currentPitch;

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _syncedCameraDirection.OnChange += OnSyncedCameraDirectionChanged;
    }

    public override void OnStopNetwork()
    {
        base.OnStopNetwork();
        _syncedCameraDirection.OnChange -= OnSyncedCameraDirectionChanged;
    }

    private void OnSyncedCameraDirectionChanged(Quaternion oldValue, Quaternion newValue, bool asServer)
    {
        //if (spineBone != null)
        //{
        //    spineBone.rotation = newValue;
        //}
    }

    private void Awake()
    {
        _networkObject = GetComponent<NetworkObject>();
    }

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindAnyObjectByType<Camera>();
        }

        if (spineBone != null)
        {
            _originalSpineBoneRotation = spineBone.localRotation;
        }
    }

    private void LateUpdate()
    {
        //if (_networkObject != null && !_networkObject.IsOwner) return;

        //if (playerCombat.GetCurrentGun() && combatStateManager.GetCurrentStateType() == CombatStateType.Aim)
        //{
        //    GetCameraForwardForCharacter();
        //    GetCameraForwardForSpine();
        //    RotateCharacterToCamera();
        //    RotateSpineToCamera();
        //    SetCameraDirectionServerRpc(_spineCameraRotation);
        //}
        //else
        //{
        //    ResetSpineRotation();
        //}

        if (_networkObject.IsOwner)
        {
            if (playerCombat.GetCurrentGun() && combatStateManager.GetCurrentStateType() == CombatStateType.Aim)
            {
                GetCameraForwardForCharacter();
                GetCameraForwardForSpine();
                RotateCharacterToCamera();
                RotateSpineToCamera();
                SetCameraDirectionServerRpc(_spineCameraRotation);
            }
            else
            {
                ResetSpineRotation();
                SetCameraDirectionServerRpc(_spineCameraRotation);
            }
        }
        else
        {
            ApplyRemoteSpineDirection();
        }
    }

    private void GetCameraForwardForCharacter()
    {
        if (mainCamera == null) return;
        Vector3 cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0;
        if (cameraForward.sqrMagnitude > 0.001f)
        {
            _characterCameraRotation = Quaternion.LookRotation(cameraForward);
        }
    }

    private void GetCameraForwardForSpine()
    {
        if (mainCamera == null) return;
        Vector3 cameraForward = mainCamera.transform.forward;
        if (cameraForward.sqrMagnitude > 0.001f)
        {
            _spineCameraRotation = Quaternion.LookRotation(cameraForward);
        }

        //if (mainCamera == null) return;
        //Vector3 cameraForward = mainCamera.transform.forward;
        //if (cameraForward.sqrMagnitude > 0.001f)
        //{
        //    Vector3 localCamDir = playerCharacter.InverseTransformDirection(mainCamera.transform.forward);
        //    _currentPitch = Mathf.Atan2(localCamDir.y, localCamDir.z) * Mathf.Rad2Deg;
        //}
    }

    private void RotateCharacterToCamera()
    {
        playerCharacter.rotation = _characterCameraRotation;
    }

    private void RotateSpineToCamera()
    {
        spineBone.rotation = _spineCameraRotation;

        //spineBone.localRotation =
        //    _originalSpineBoneRotation *
        //    Quaternion.Euler(-_currentPitch, 0f, 0f);
    }

    private void ResetSpineRotation()
    {
        spineBone.localRotation = Quaternion.Lerp(spineBone.localRotation, _originalSpineBoneRotation, Time.deltaTime * characterBlendSpeed);
        _spineCameraRotation = spineBone.rotation;
    }

    [ServerRpc]
    private void SetCameraDirectionServerRpc(Quaternion rotation)
    {
        _syncedCameraDirection.Value = rotation;
    }

    private void ApplyRemoteSpineDirection()
    {
        spineBone.rotation = _syncedCameraDirection.Value;
        //spineBone.rotation = Quaternion.Lerp(spineBone.rotation, _syncedCameraDirection.Value, Time.deltaTime * characterBlendSpeed);
    }

    public void PrintClientSpineLog()
    {
        Debug.Log("Client spine rotation: " + spineBone.transform.rotation);
        Debug.Log("Client spine local rotation: " + spineBone.transform.localRotation);
    }

    [Server]
    public void PrintServerSpineLog()
    {
        Debug.Log("Server spine rotation: " + spineBone.transform.rotation);
        Debug.Log("Server spine local rotation: " + spineBone.transform.localRotation);
    }
}