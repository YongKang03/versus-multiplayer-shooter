using System.Collections.Generic;
using UnityEngine;

public enum PoolType
{
    Bullet,
    DroppedWeapon
}

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    private readonly Dictionary<GameObject, IObjectPool> _pools = new();
    private readonly Dictionary<GameObject, IObjectPool> _returnPools = new();

    private void Awake()
    {
        Instance = this;
    }

    public void CreatePool<T>(T prefab, Transform parent) where T : Component
    {
        var gameObj = prefab.gameObject;
        _pools[gameObj] = new ObjectPool<T>(prefab, parent);
    }

    public void Register(Component instance, GameObject prefab)
    {
        if (_pools.TryGetValue(prefab, out var pool))
        {
            _returnPools[instance.gameObject] = pool;
        }
    }

    public GameObject Get(GameObject prefab)
    {
        if (_pools.TryGetValue(prefab, out var pool))
            return pool.Get().gameObject;

        Debug.LogError($"Pool not found when getting: {prefab.name}");
        return null;
    }

    public void Return(GameObject obj)
    {
        if (_returnPools.TryGetValue(obj, out var pool))
        {
            pool.Return(obj.GetComponent<Component>());
            return;
        }

        Debug.LogError($"Pool not found when returning: {obj.name}");
    }
}
