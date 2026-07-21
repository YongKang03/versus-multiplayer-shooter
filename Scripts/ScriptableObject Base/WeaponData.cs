using UnityEngine;

public enum WeaponType
{
    LongGun,
    Handgun,
    Melee,
    Throwable
}

public enum FireMode
{
    Auto,
    Burst,
    Single
}

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game Data/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public WeaponType type;
    public FireMode fireMode;
    public Bullet bulletPrefab;

    [Header("视觉表现")]
    public GameObject weaponPrefab;
    public Vector3 spawnPositionOffset;
    public Vector3 spawnRotationOffset;

    [Header("战斗属性")]
    public int damage = 10;
    public int maxAmmo = 30;
    public float fireRate = 0.1f;
    public float reloadTime = 3f;
    public float recoil = 1f;
    public int burstCount = 1;
    public float burstInterval = 0.1f;
}