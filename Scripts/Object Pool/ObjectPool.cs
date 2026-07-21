using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> : IObjectPool where T : Component
{
    private readonly Queue<T> _pool;
    private readonly T _prefab;
    private readonly Transform _parent;

    public ObjectPool(T prefab, Transform parent)
    {
        _pool = new Queue<T>();
        _prefab = prefab;
        _parent = parent;
    }

    private T CreateObject()
    {
        var obj = Object.Instantiate(_prefab, _parent);
        ObjectPoolManager.Instance.Register(obj, _prefab.gameObject);
        obj.gameObject.SetActive(false);
        return obj;
    }

    public T GetObject()
    {
        /*
        T obj;
        if (_pool.Count > 0)
        {
            obj = _pool.Dequeue();
        }
        else
        {
            obj = CreateObject();
        }
        */

        T obj = _pool.Count > 0 ? _pool.Dequeue() : CreateObject();
        obj.gameObject.SetActive(true);
        if (obj is IPoolable p) p.OnGetObject();
        return obj;
    }

    public void ReturnObject(T obj)
    {
        obj.gameObject.SetActive(false);
        obj.gameObject.transform.SetParent(_parent, false);
        if (obj is IPoolable p) p.OnReturnObject();
        _pool.Enqueue(obj);
    }

    Component IObjectPool.Get()
    {
        return GetObject();
    }

    void IObjectPool.Return(Component obj)
    {
        ReturnObject((T)obj);
    }
}