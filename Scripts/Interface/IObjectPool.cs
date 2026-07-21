using UnityEngine;

public interface IObjectPool
{
    Component Get();
    void Return(Component obj);
}