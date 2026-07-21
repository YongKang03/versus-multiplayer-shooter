using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using GameKit.Dependencies.Utilities;
using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Gun : NetworkBehaviour, IPickupable
{
    #region Variables & References
    [Header("Weapon Data")]
    public WeaponData weaponData;

    [Header("Transforms")]
    public Transform weaponPivot;
    public Transform firePoint;
    public Transform rightHandHoldPoint;
    public Transform leftHandHoldPoint;

    [Header("Physics")]
    public Rigidbody rb;
    public Collider pickupCollider;
    public Collider physicsCollider;

    [Header("Animation & FX (Assigned from Prefab)")]
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private float shootAnimDuration = 0.5f;
    public GameObject hitImpactPrefab;
    public TrailRenderer bulletTrailPrefab;

    [Header("Recoil Settings")]
    public float snappiness = 5f;
    public float recoilRecoverSpeed = 10f;
    public float recoilZ = 0.1f;
    public float weaponBlendSpeed = 10f;

    [Header("Drop Settings")]
    [SerializeField] private float dropPhysicsDelay = 0.5f; // 延迟启用物理的时间

    // ========== SyncVar 状态同步 ==========
    private readonly SyncVar<bool> _syncedIsEquipped = new();
    public bool IsEquipped => _syncedIsEquipped.Value;

    private readonly SyncVar<int> _syncedAmmo = new();
    private readonly SyncVar<bool> _syncedIsReloading = new();
    private readonly SyncVar<bool> _syncedIsReloadCompleted = new();
    private readonly SyncVar<float> _syncedPickupCooldown = new();

    [SerializeField] private float _pickupCooldownDuration = 1.5f;

    private readonly SyncVar<int> _syncedDroppedByObjectId = new(-1);

    // ========== 局部状态 ==========
    private float _nextFireTime = 0f;
    private bool _isBurstShooting = false;
    private Coroutine _shootAnimCoroutine = null;
    private Coroutine _reloadCoroutine = null;
    private int _reloadStartAmmo = 0;

    // 后坐力状态
    private Vector3 _originalWeaponPosition;
    private Quaternion _originalWeaponRotation;
    private Vector3 _weaponRecoilPosition;
    private Vector3 _weaponRecoilRotation;
    private Vector2 _shootRecoil;

    // 投掷延迟用
    private Vector3 _pendingDropVelocity;

    // ========== 事件 ==========
    public event Action<int, int> OnAmmoUpdatedEvent;
    public event Action<bool> OnReloadStateChangedEvent;

    public bool IsReloading => _syncedIsReloading.Value;
    public bool IsReloadCompleted => _syncedIsReloadCompleted.Value;
    #endregion

    private Vector3 _debugHitPoint;

    #region Static Spawner
    /// <summary>
    /// 静态方法：在服务器上灵活生成一把枪。
    /// </summary>
    public static Gun Spawn(WeaponData weaponData, int ammo, GameObject targetParent = null, Vector3 specificPosition = default, Quaternion specificRotation = default)
    {
        if (weaponData == null || weaponData.weaponPrefab == null)
        {
            Debug.LogError("[Gun] Spawn Failed: WeaponData or Prefab is null.");
            return null;
        }

        Vector3 spawnPos = targetParent != null ? targetParent.transform.position : specificPosition;
        Quaternion spawnRot = targetParent != null ? targetParent.transform.rotation : specificRotation;

        GameObject gunObj = Instantiate(weaponData.weaponPrefab, spawnPos, spawnRot);

        FishNet.InstanceFinder.ServerManager.Spawn(gunObj);

        Gun gun = gunObj.GetComponent<Gun>();

        if (gun != null)
        {
            gun.Init(weaponData, ammo);
        }
        else
        {
            Debug.LogError($"[Gun] Spawn Failed: Prefab {weaponData.weaponPrefab.name} does not have a Gun component.");
            Destroy(gunObj);
            return null;
        }

        if (targetParent != null)
        {
            NetworkObject gunNetObj = gunObj.GetComponent<NetworkObject>();
            NetworkObject parentNetObj = targetParent.GetComponentInParent<NetworkObject>();

            if (parentNetObj != null)
            {
                gunNetObj.SetParent(parentNetObj);
                gunObj.transform.SetParent(targetParent.transform, true);
                gunObj.transform.localPosition = Vector3.zero;
                gunObj.transform.localRotation = Quaternion.identity;
            }
            else
            {
                Debug.LogWarning("[Gun] 目标父物体上找不到 NetworkObject，无法进行网络层级绑定，可能会导致坐标不同步！");
            }
        }
        else
        {
            gunObj.GetComponent<NetworkObject>().UnsetParent();
            gun.SetEquipped(false);
        }

        return gun;
    }
    #endregion

    #region Unity & FishNet Callbacks
    private void Awake()
    {
        if (gunAnimator == null) gunAnimator = GetComponent<Animator>();
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _syncedIsEquipped.OnChange += OnEquippedStateChanged;
        _syncedAmmo.OnChange += OnAmmoChanged;
        _syncedIsReloading.OnChange += OnReloadStateChanged;
    }

    private void Update()
    {
        if (IsServerInitialized && _syncedPickupCooldown.Value > 0f)
        {
            _syncedPickupCooldown.Value = Mathf.Max(0, _syncedPickupCooldown.Value - Time.deltaTime);
        }
    }

    private void LateUpdate()
    {
        if (!IsOwner || !IsEquipped) return;
        HandleWeaponRecoil();
        BlendWeaponPosition();
    }

    private void OnEquippedStateChanged(bool oldVal, bool newVal, bool asServer)
    {
        if (!asServer) ApplyEquippedState(newVal);
    }

    private void OnAmmoChanged(int oldVal, int newVal, bool asServer)
    {
        if (!asServer && weaponData != null)
            OnAmmoUpdatedEvent?.Invoke(newVal, weaponData.maxAmmo);
    }

    private void OnReloadStateChanged(bool oldVal, bool newVal, bool asServer)
    {
        if (gunAnimator != null) gunAnimator.SetBool("IsReloading", newVal);
        if (!asServer) OnReloadStateChangedEvent?.Invoke(newVal);
    }
    #endregion

    #region Initialization & Parenting
    public void Init(WeaponData data, int startingAmmo = -1)
    {
        weaponData = data;
        int max = data.maxAmmo;
        int current = startingAmmo >= 0 ? Mathf.Min(startingAmmo, max) : max;

        if (IsServerInitialized)
        {
            _syncedAmmo.Value = current;
            _syncedIsEquipped.Value = false;
            _syncedPickupCooldown.Value = 0f;
            _syncedDroppedByObjectId.Value = -1;
            ApplyEquippedState(false);
        }
    }

    [Server]
    public void SetEquipped(bool equipped)
    {
        _syncedIsEquipped.Value = equipped;
        ApplyEquippedState(equipped);
    }

    private void ApplyEquippedState(bool equipped)
    {
        if (gunAnimator != null) gunAnimator.enabled = equipped;

        if (rb != null)
        {
            if (equipped)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
            else
            {
                rb.isKinematic = !IsServerInitialized;
                rb.useGravity = IsServerInitialized;
            }
        }

        if (physicsCollider != null) physicsCollider.enabled = !equipped;
        if (pickupCollider != null) pickupCollider.enabled = !equipped;

        if (equipped)
        {
            if (weaponData != null)
            {
                transform.localPosition = weaponData.spawnPositionOffset;
                transform.localRotation = Quaternion.Euler(weaponData.spawnRotationOffset);
            }
            if (weaponPivot != null)
            {
                _originalWeaponPosition = weaponPivot.localPosition;
                _originalWeaponRotation = weaponPivot.localRotation;
            }
        }
        else
        {
            if (IsServerInitialized)
            {
                _syncedPickupCooldown.Value = _pickupCooldownDuration;
            }
            // 不修改 transform.position（让 NetworkTransform 同步）
        }
    }

    public int GetCurrentAmmo() => _syncedAmmo.Value;
    public Vector2 GetShootRecoil() => _shootRecoil;
    #endregion

    #region Shooting Logic
    public bool CanShoot()
    {
        if (!IsEquipped || _isBurstShooting || Time.time < _nextFireTime) return false;
        if (_syncedAmmo.Value <= 0 || _syncedIsReloading.Value) return false;
        return true;
    }

    public void PerformShoot(Vector3 shootDir)
    {
        if (!IsOwner || !CanShoot()) return;

        TriggerShootAnim();

        if (weaponData.burstCount > 1)
            StartCoroutine(BurstFire(shootDir));
        else
        {
            RequestShootServerRpc(shootDir);
            _nextFireTime = Time.time + weaponData.fireRate;
        }
    }

    private IEnumerator BurstFire(Vector3 baseDir)
    {
        _isBurstShooting = true;
        for (int i = 0; i < weaponData.burstCount; i++)
        {
            if (_syncedAmmo.Value <= 0) break;
            TriggerShootAnim();
            RequestShootServerRpc(baseDir);
            yield return new WaitForSeconds(weaponData.burstInterval);
        }
        _nextFireTime = Time.time + weaponData.fireRate;
        _isBurstShooting = false;
    }

    [ServerRpc(RequireOwnership = true)]
    private void RequestShootServerRpc(Vector3 shootDir, NetworkConnection requester = null)
    {
        if (_syncedAmmo.Value <= 0 || _syncedIsReloading.Value) return;

        _syncedAmmo.Value--;

        Vector3 startPoint = firePoint.position;
        int weaponLayer = LayerMask.NameToLayer("Gun");
        int layerMask = ~(1 << weaponLayer);
        Ray ray = new Ray(startPoint, shootDir);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, layerMask))
        {
            float distance = Vector3.Distance(startPoint, hit.point);
            float travelTime = distance / weaponData.bulletPrefab.GetComponent<Bullet>().bulletData.bulletSpeed;
            TargetFireVisual(requester, true, hit.point, hit.normal, shootDir, travelTime);
            ObserversFireVisual(requester, true, hit.point, hit.normal, shootDir, travelTime);
            StartCoroutine(DelayedHitCoroutine(requester, hit, travelTime));
        }
        else
        {
            Vector3 endPoint = ray.GetPoint(100f);
            TargetFireVisual(requester, false, endPoint, Vector3.zero, shootDir, 0f);
            ObserversFireVisual(requester, false, endPoint, Vector3.zero, shootDir, 0f);
            TargetShootResult(requester, false, endPoint, Vector3.zero);
            ObserversShootResult(requester, false, endPoint, Vector3.zero);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(_debugHitPoint, 0.2f);
    }

    private IEnumerator DelayedHitCoroutine(NetworkConnection requester, RaycastHit hit, float delay)
    {
        yield return new WaitForSeconds(delay);
        IDamagable damagable = hit.collider.GetComponent<IDamagable>();
        if (damagable != null) damagable.TakeDamage(weaponData.damage, requester.ClientId.ToString(), hit.point);

        TargetShootResult(requester, true, hit.point, hit.normal);
        ObserversShootResult(requester, true, hit.point, hit.normal);
    }
    #endregion

    #region Reloading Logic
    public bool CanReload()
    {
        if (weaponData == null || _syncedIsReloading.Value) return false;
        if (_syncedAmmo.Value >= weaponData.maxAmmo) return false;
        return true;
    }

    public void StartReload()
    {
        if (!IsOwner || !CanReload()) return;
        RequestReloadServerRpc();
    }

    [ServerRpc(RequireOwnership = true)]
    private void RequestReloadServerRpc()
    {
        if (!CanReload()) return;
        _syncedIsReloading.Value = true;
        _reloadStartAmmo = _syncedAmmo.Value;
        _reloadCoroutine = StartCoroutine(ReloadCoroutine(weaponData.reloadTime));
    }

    private IEnumerator ReloadCoroutine(float reloadTime)
    {
        yield return new WaitForSeconds(reloadTime);
        _syncedAmmo.Value = weaponData.maxAmmo;
        _syncedIsReloadCompleted.Value = true;
        _syncedIsReloading.Value = false;
        _reloadCoroutine = null;
    }

    public void ExitReload()
    {
        if (!IsOwner) return;
        RequestResetReloadCompletedServerRpc();
        if (_syncedIsReloading.Value)
            RequestCancelReloadServerRpc();
    }

    [ServerRpc]
    private void RequestResetReloadCompletedServerRpc()
    {
        if (_syncedIsReloadCompleted.Value) _syncedIsReloadCompleted.Value = false;
    }

    [ServerRpc]
    private void RequestCancelReloadServerRpc()
    {
        if (!_syncedIsReloading.Value) return;

        _syncedAmmo.Value = _reloadStartAmmo;
        if (_reloadCoroutine != null)
        {
            StopCoroutine(_reloadCoroutine);
            _reloadCoroutine = null;
        }
        _syncedIsReloading.Value = false;
    }
    #endregion

    #region VFX & Recoil Animation
    private void TriggerShootAnim()
    {
        if (gunAnimator == null) return;
        gunAnimator.SetBool("IsShooting", true);
        if (_shootAnimCoroutine != null) StopCoroutine(_shootAnimCoroutine);
        _shootAnimCoroutine = StartCoroutine(ResetShootAnimation());
    }

    private IEnumerator ResetShootAnimation()
    {
        yield return new WaitForSeconds(shootAnimDuration);
        if (gunAnimator != null) gunAnimator.SetBool("IsShooting", false);
        _shootAnimCoroutine = null;
    }

    [TargetRpc]
    private void TargetFireVisual(NetworkConnection target, bool hit, Vector3 point, Vector3 normal, Vector3 shootDir, float travelTime) => PlayFireVisual(hit, point, normal, shootDir, travelTime);

    [ObserversRpc]
    private void ObserversFireVisual(NetworkConnection skipOwner, bool hit, Vector3 point, Vector3 normal, Vector3 shootDir, float travelTime)
    {
        if (skipOwner == LocalConnection) return;
        PlayFireVisual(hit, point, normal, shootDir, travelTime);
    }

    private void PlayFireVisual(bool hit, Vector3 point, Vector3 normal, Vector3 shootDir, float travelTime)
    {
        if (weaponData.bulletPrefab != null && firePoint != null)
            SpawnProjectile(firePoint, shootDir, travelTime, weaponData, point);

        ApplyWeaponRecoil();

        if (bulletTrailPrefab != null && firePoint != null)
        {
            TrailRenderer trail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.LookRotation(shootDir));
            StartCoroutine(MoveTrail(trail, hit ? point : firePoint.position + shootDir * 100f));
        }
    }

    private void SpawnProjectile(Transform firePoint, Vector3 dir, float travelTime, WeaponData weapon, Vector3 endPoint)
    {
        Debug.DrawRay(firePoint.position, dir * 10f, Color.red, 1f);
        Debug.DrawLine(firePoint.position, endPoint, Color.purple, 1f);

        var bullet = ObjectPoolManager.Instance.Get(weapon.bulletPrefab.gameObject);
        if (bullet.TryGetComponent<Bullet>(out var bulletComp))
        {
            bulletComp.Initialize(firePoint.position, firePoint.rotation, dir, travelTime, endPoint);
        }
    }

    [TargetRpc]
    private void TargetShootResult(NetworkConnection target, bool hit, Vector3 point, Vector3 normal) => OnShootResult(hit, point, normal);

    [ObserversRpc]
    private void ObserversShootResult(NetworkConnection skipOwner, bool hit, Vector3 point, Vector3 normal)
    {
        if (skipOwner == LocalConnection) return;
        OnShootResult(hit, point, normal);
    }

    private void OnShootResult(bool hit, Vector3 point, Vector3 normal)
    {
        if (hit && hitImpactPrefab != null)
            Instantiate(hitImpactPrefab, point, Quaternion.LookRotation(normal));
    }

    private IEnumerator MoveTrail(TrailRenderer trail, Vector3 target)
    {
        float dur = 0.05f, t = 0f;
        Vector3 start = trail.transform.position;
        while (t < dur)
        {
            trail.transform.position = Vector3.Lerp(start, target, t / dur);
            t += Time.deltaTime;
            yield return null;
        }
        trail.transform.position = target;
        Destroy(trail.gameObject, trail.time);
    }

    private void ApplyWeaponRecoil()
    {
        if (weaponData == null) return;
        float _recoilX = -weaponData.recoil;
        float _recoilY = Random.Range(-weaponData.recoil, weaponData.recoil);
        float _recoilZ = -recoilZ;
        _weaponRecoilPosition += new Vector3(0, 0, _recoilZ);
        _weaponRecoilRotation += new Vector3(_recoilX, _recoilY, 0f);
        _shootRecoil += new Vector2(_recoilX, _recoilY);
    }

    private void HandleWeaponRecoil()
    {
        if (weaponPivot == null) return;
        weaponPivot.localPosition = Vector3.Lerp(weaponPivot.localPosition, _originalWeaponPosition + _weaponRecoilPosition, Time.deltaTime * snappiness);
        weaponPivot.localRotation = Quaternion.Lerp(weaponPivot.localRotation, _originalWeaponRotation * Quaternion.Euler(_weaponRecoilRotation), Time.deltaTime * snappiness);
        _weaponRecoilPosition = Vector3.Lerp(_weaponRecoilPosition, Vector3.zero, Time.deltaTime * recoilRecoverSpeed);
        _weaponRecoilRotation = Vector3.Lerp(_weaponRecoilRotation, Vector3.zero, Time.deltaTime * recoilRecoverSpeed);
        _shootRecoil = Vector2.Lerp(_shootRecoil, Vector2.zero, Time.deltaTime * recoilRecoverSpeed);
    }

    private void BlendWeaponPosition()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, weaponData.spawnPositionOffset, Time.deltaTime * weaponBlendSpeed);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.Euler(weaponData.spawnRotationOffset), Time.deltaTime * weaponBlendSpeed);
    }
    #endregion

    #region Pickup Logic
    private void OnTriggerEnter(Collider other) => TryPickup(other);
    private void OnTriggerStay(Collider other) => TryPickup(other);

    private void TryPickup(Collider other)
    {
        if (IsEquipped || pickupCollider == null || !pickupCollider.enabled) return;

        NetworkObject picker = other.GetComponentInParent<NetworkObject>();
        if (picker == null) return;

        if (IsServerInitialized) ExecutePickup(picker);
        else RequestPickupServerRpc(picker);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestPickupServerRpc(NetworkObject picker)
    {
        if (picker != null) ExecutePickup(picker);
    }

    [Server]
    public void ExecutePickup(NetworkObject picker)
    {
        if (picker == null || IsEquipped) return;

        PlayerEquipment playerEquipment = picker.GetComponent<PlayerEquipment>();
        if (playerEquipment == null) return;

        int pickerId = picker.ObjectId;
        if (pickerId == _syncedDroppedByObjectId.Value && _syncedPickupCooldown.Value > 0f) return;

        bool added = playerEquipment.AddWeapon(weaponData, GetCurrentAmmo());
        if (!added) return;

        _syncedDroppedByObjectId.Value = -1;
        FishNet.InstanceFinder.ServerManager.Despawn(gameObject);
    }

    [Server]
    public void SetDroppedBy(int objectId) => _syncedDroppedByObjectId.Value = objectId;
    #endregion

    #region Drop with Delay & Velocity
    /// <summary>
    /// 服务器调用：延迟指定的时间后，将枪设为未装备状态（启用物理碰撞），并施加初速度。
    /// </summary>
    [Server]
    public void DropWithDelay(Vector3 velocity)
    {
        if (!IsServerInitialized) return;
        _pendingDropVelocity = velocity;
        StartCoroutine(DelayedSetEquipped(false, dropPhysicsDelay));
    }

    private IEnumerator DelayedSetEquipped(bool equipped, float delay)
    {
        yield return new WaitForSeconds(delay);
        SetEquipped(equipped);
        if (rb != null && _pendingDropVelocity != Vector3.zero)
        {
            rb.AddForce(_pendingDropVelocity, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse);
        }
        _pendingDropVelocity = Vector3.zero;
    }
    #endregion
}