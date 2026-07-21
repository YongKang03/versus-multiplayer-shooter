using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MouseButton { Left, Right, Middle }

public class PlayerCombat : NetworkBehaviour
{
    #region References
    [Header("References")]
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private PlayerIK playerIK;
    [SerializeField] private Animator animator;
    [SerializeField] private CombatStateManager combatStateManager;

    [Header("Weapon Settings")]
    [SerializeField] private Transform weaponAimHoldPoint;

    [Header("Input Key Settings")]
    [SerializeField] private MouseButton aimKey = MouseButton.Right;
    [SerializeField] private Key reloadKey = Key.R;
    #endregion

    #region Local State
    private Gun _currentGun;
    private Gun _aimGun;
    private Gun _reloadGun;

    // 瞄准/后坐力辅助
    private Vector3 _aimPoint;
    private Ray _cameraRay;

    public event System.Action<int, int> OnAmmoUpdated;

    private readonly SyncVar<bool> _syncedIsAiming = new();
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        if (equipment == null) equipment = GetComponent<PlayerEquipment>();
        if (mainCamera == null) mainCamera = Camera.main;

        if (equipment == null)
            Debug.LogError("[PlayerCombat] equipment is null! Please assign in Inspector.");
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _syncedIsAiming.OnChange += OnAimingStateChanged;
    }

    private void OnAimingStateChanged(bool oldVal, bool newVal, bool asServer)
    {
        if (!IsOwner && !IsServerInitialized)
        {
            ApplyWeaponParent(newVal);
            SetTargetIKWeight(newVal);
        }
    }

    private void OnEnable()
    {
        if (equipment != null) equipment.OnGunEquiped += OnWeaponEquipedHandler;
    }

    private void OnDisable()
    {
        if (equipment != null) equipment.OnGunEquiped -= OnWeaponEquipedHandler;
    }

    private void Update()
    {
        RunServerTest();
        if (!IsOwner || Mouse.current == null) return;
        UpdateAimPoint();
        ReadInput();
    }

    [ServerRpc]
    private void RunServerTest()
    {
        if (_currentGun == null) return;
        GetServerWeapon(_currentGun.transform);
    }

    [ObserversRpc]
    private void GetServerWeapon(Transform transform)
    {
        if (_currentGun == null) return;
        Debug.DrawRay(transform.position, transform.forward * 5f, Color.blue);
    }

    #endregion

    #region Weapon Switching & IK
    private void OnWeaponEquipedHandler()
    {
        // 1. 先清理旧的引用和事件
        if (_currentGun != null)
        {
            if (_currentGun.IsReloading) _currentGun.ExitReload();
            _currentGun.OnAmmoUpdatedEvent -= ForwardAmmoEvent;
            _currentGun.OnReloadStateChangedEvent -= HandleReloadAnim;
        }

        if (animator != null) animator.SetBool("IsReloading", false);

        // 2. 关键点：直接从 equipment 同步最新的状态
        _currentGun = equipment.CurrentGun;

        // 3. 如果有新枪，再注册监听
        if (_currentGun != null)
        {
            _currentGun.OnReloadStateChangedEvent += HandleReloadAnim;
            _currentGun.OnAmmoUpdatedEvent += ForwardAmmoEvent;
            SetHandIKTarget();
            SetServerWeaponParent(weaponAimHoldPoint);
            OnAmmoUpdated?.Invoke(_currentGun.GetCurrentAmmo(), _currentGun.weaponData.maxAmmo);
        }
        else
        {
            // 如果变成 null，清除 IK 目标或 UI
            if (playerIK != null)
            {
                playerIK.SetRightHandTarget(null);
                playerIK.SetLeftHandTarget(null);
            }
            OnAmmoUpdated?.Invoke(0, 0);
        }
    }

    private void ForwardAmmoEvent(int ammo, int maxAmmo)
    {
        OnAmmoUpdated?.Invoke(ammo, maxAmmo);
    }

    [Server]
    private void SetServerWeaponParent(Transform parent)
    {
        _currentGun.transform.SetParent(parent, false);
        _currentGun.transform.localPosition = Vector3.zero;
        _currentGun.transform.localRotation = Quaternion.identity;
    }

    // ==================== 输入检测 ====================

    private void HandleReloadAnim(bool isReloading)
    {
        if (animator != null) animator.SetBool("IsReloading", isReloading);
    }

    private void SetHandIKTarget()
    {
        if (playerIK == null || _currentGun == null) return;
        playerIK.SetRightHandTarget(_currentGun.rightHandHoldPoint);
        playerIK.SetLeftHandTarget(_currentGun.leftHandHoldPoint);
    }
    #endregion

    #region Input & Aiming Logic
    private void ReadInput()
    {
        if (_currentGun == null) return;

        if (CanPlayerShoot())
            ReadFireInput();
    }

    private bool GetMouseButton(MouseButton button)
    {
        if (Mouse.current == null) return false;
        switch (button)
        {
            case MouseButton.Left: return Mouse.current.leftButton.isPressed;
            case MouseButton.Right: return Mouse.current.rightButton.wasPressedThisFrame;
            case MouseButton.Middle: return Mouse.current.middleButton.wasPressedThisFrame;
        }
        return false;
    }

    private bool CanPlayerShoot()
    {
        if (_currentGun == null) return false;
        WeaponData data = _currentGun.weaponData;
        if (data != null && data.type != WeaponType.LongGun && data.type != WeaponType.Handgun) return false;
        if (combatStateManager != null && combatStateManager.GetCurrentStateType() != CombatStateType.Aim) return false;
        return true;
    }

    private void ReadFireInput()
    {
        WeaponData data = _currentGun.weaponData;
        bool shouldShoot = false;

        switch (data.fireMode)
        {
            case FireMode.Auto:
                shouldShoot = Mouse.current.leftButton.isPressed;
                break;
            case FireMode.Burst:
            case FireMode.Single:
                shouldShoot = Mouse.current.leftButton.wasPressedThisFrame;
                break;
        }

        if (shouldShoot && _currentGun.CanShoot())
        {
            Vector3 shootDir = GetRecoiledShootDirection();
            _currentGun.PerformShoot(shootDir);
        }
    }

    private void UpdateAimPoint()
    {
        _cameraRay = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(_cameraRay, out RaycastHit hit, 100f))
            _aimPoint = hit.point;
        else
            _aimPoint = _cameraRay.GetPoint(100f);
    }

    private Vector3 GetShootDirection(float maxAngleDeg = 15f)
    {
        Vector3 muzzlePos = _currentGun.firePoint.position;
        Vector3 muzzleForward = _currentGun.firePoint.forward;
        Vector3 toAim = (_aimPoint - muzzlePos).normalized;
        float angle = Vector3.Angle(muzzleForward, toAim);
        if (angle <= maxAngleDeg)
            return toAim;
        return muzzleForward.normalized;
    }

    private Vector3 GetRecoiledShootDirection()
    {
        if (_currentGun == null || _currentGun.firePoint == null) return transform.forward;
        Vector3 dir = GetShootDirection();
        Quaternion recoilRotation = Quaternion.AngleAxis(_currentGun.GetShootRecoil().x, Camera.main.transform.right) * Quaternion.AngleAxis(_currentGun.GetShootRecoil().y, Camera.main.transform.up);
        return recoilRotation * dir;
    }

    // ==================== 换弹逻辑（使用 SyncVar 同步状态） ====================

    public bool ReadReloadKeyInput()
    {
        if (!IsOwner) return false;
        return Keyboard.current != null && Keyboard.current[reloadKey].wasPressedThisFrame;
    }

    public bool CanReload() => _currentGun != null && _currentGun.CanReload();
    public void StartReload() { _reloadGun = _currentGun; _currentGun?.StartReload(); }
    public bool IsReloadCompleted() => _currentGun != null && _currentGun.IsReloadCompleted;
    public bool CanCancelReload() => _currentGun != null && _currentGun.IsReloading;
    public void ExitReload() { _reloadGun = null; _currentGun?.ExitReload(); }

    #endregion

    #region Combat State Manager Wrappers
    public bool ReadAimKeyInput()
    {
        if (!IsOwner) return false;
        return GetMouseButton(aimKey);
    }

    public void EnterAim()
    {
        SetSyncedIsAiming(true);
        if (animator != null)
            animator.SetBool("IsAiming", true);
        if (_currentGun != null)
        {
            _aimGun = _currentGun;
            ApplyWeaponParent(true);
        }
        if (playerIK != null) SetTargetIKWeight(true);
    }

    public void ExitAim()
    {
        SetSyncedIsAiming(false);
        if (animator != null) animator.SetBool("IsAiming", false);
        if (_currentGun != null) ApplyWeaponParent(false);
        if (playerIK != null) SetTargetIKWeight(false);
        _aimGun = null;
    }

    [ServerRpc]
    private void SetSyncedIsAiming(bool value)
    {
        _syncedIsAiming.Value = value;
    }

    private void ApplyWeaponParent(bool isAiming)
    {
        if (_currentGun == null) return;

        if (isAiming)
            _currentGun.transform.SetParent(weaponAimHoldPoint);
        else
            _currentGun.transform.SetParent(equipment.weaponHoldPoint);
    }

    private void SetTargetIKWeight(bool isAiming)
    {
        if (playerIK == null) return;

        if (isAiming)
            playerIK.SetTargetIKWeightForAim();
        else
            playerIK.SetTargetIKWeightForIdle();
    }

    // ==================== 公共接口 ====================

    public bool GetCurrentGun() => _currentGun != null;
    public bool IsReloadingCurrentGun() => _reloadGun != null && _reloadGun == _currentGun;
    public int GetCurrentAmmo() => _currentGun != null ? _currentGun.GetCurrentAmmo() : 0;
    public int GetMaxAmmo() => (_currentGun != null && _currentGun.weaponData != null) ? _currentGun.weaponData.maxAmmo : 0;
    public bool IsAimingWithCurrentGun() => _aimGun != null && _aimGun == _currentGun;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_aimPoint, 0.2f);
    }
    #endregion

}