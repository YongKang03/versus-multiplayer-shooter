using NUnit.Framework.Internal;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour, IPoolable
{
    public BulletData bulletData;
    public TrailRenderer trail;
    public GameObject hitParticlePrefab;

    private Vector3 _direction;
    private float _bulletSpeed;
    private float _lifeTime;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;

    private float _elapsedTime;


    public void Initialize(Vector3 startPosition, Quaternion startRotation, Vector3 direction, float travelTime, Vector3 endPoint)
    {
        transform.SetParent(null);
        transform.SetPositionAndRotation(startPosition, startRotation);
        _direction = direction;

        if (trail != null)
        {
            trail.Clear();
            trail.emitting = true;
        }

        if (travelTime > 0f)
        {
            _lifeTime = travelTime;
        }
        else if (bulletData != null && bulletData.hasTimeLimit)
        {
            _lifeTime = bulletData.timeToDetonate;
        }
        else
        {
            _lifeTime = 2f;
        }

        if (bulletData != null)
        {
            _bulletSpeed = bulletData.bulletSpeed;
        }
        else
        {
            _bulletSpeed = 100f;
        }

        _startPosition = transform.position;
        //_targetPosition = transform.position + _bulletSpeed * _lifeTime * _direction;
        _targetPosition = endPoint;
        _elapsedTime = 0f;
    }

    private void Update()
    {
        if (_direction == Vector3.zero) return;
        //transform.position += _bulletSpeed * Time.deltaTime * _direction;
        _elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsedTime / _lifeTime);
        transform.position = Vector3.Lerp(_startPosition, _targetPosition, t);
        if (t >= 1f)
        {
            Instantiate(hitParticlePrefab, transform.position, Quaternion.LookRotation(_direction));
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        ObjectPoolManager.Instance.Return(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 仅播放命中特效，不造成伤害
        GameObject effect = hitParticlePrefab;
        if (bulletData != null && bulletData.impactEffectPrefab != null)
            effect = bulletData.impactEffectPrefab;

        if (effect != null)
            Instantiate(effect, transform.position, Quaternion.LookRotation(_direction));

        ObjectPoolManager.Instance.Return(gameObject);
    }

    public void OnGetObject()
    {
        _direction = Vector3.zero;
        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
        }
    }

    public void OnReturnObject()
    {
        _direction = Vector3.zero;
        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
        }
    }
}