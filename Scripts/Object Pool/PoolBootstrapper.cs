using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PoolBootstrapper : MonoBehaviour
{
    [SerializeField] private List<PoolDefinition> pools;
    [SerializeField] private Transform rootParent;

    private void Start()
    {
        foreach (var pool in pools)
        {
            if (pools.Count > 0)
            {
                var poolParent = Instantiate(pool.root, rootParent);
                ObjectPoolManager.Instance.CreatePool(pool.prefab, poolParent);
                Debug.Log("[PoolBootstrapper] created pool, prefab: " + pool.prefab + ", root: " + poolParent);
            }
            else
            {
                Debug.LogError("[PoolBootstrapper] pool prefab is null for root: " + pool.root);
            }

        }
    }
}