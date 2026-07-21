using UnityEngine;

public interface IDamagable
{
    void TakeDamage(int damage, string attackerName = "", Vector3? hitDirection = null);
}