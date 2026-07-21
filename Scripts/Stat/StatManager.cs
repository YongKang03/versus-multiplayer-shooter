using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Component.Spawning;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class StatManager : NetworkBehaviour, IDamagable
{
    [Header("Stats")]
    public List<Stat> stats = new List<Stat>();

    [Header("Regeneration Settings")]
    [Tooltip("受伤后等待多久开始回血（秒）")]
    public float regenDelay = 3f;
    [Tooltip("每次回血量")]
    public float regenAmountPerTick = 1f;
    [Tooltip("回血间隔（秒）")]
    public float regenInterval = 0.5f;

    private DeathManager _deathManager;

    private Stat _healthStat;
    private readonly SyncVar<float> _syncedHealth = new();
    private float _lastDamageTime = -999f;
    private Coroutine _regenCoroutine;

    private LifeStateManager _lifeStateManager;

    public static StatManager LocalInstance { get; private set; }

    private void Awake()
    {
        Init();
        _healthStat = GetStat(StatType.Health);
        if (_healthStat != null && IsServerInitialized)
            _syncedHealth.Value = _healthStat.GetCurrentValue();

        _lifeStateManager = GetComponent<LifeStateManager>();
        _deathManager = GetComponent<DeathManager>();
    }

    private void OnDestroy()
    {
        if (LocalInstance == this)
            LocalInstance = null;
    }


    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _syncedHealth.OnChange += OnHealthChanged;

        if (Owner.IsLocalClient)
        {
            LocalInstance = this;
            Debug.Log($"[StatManager] LocalInstance set for: {gameObject.name}");
        }
    }

    public override void OnStopNetwork()
    {
        base.OnStopNetwork();
        _syncedHealth.OnChange -= OnHealthChanged;

        if (LocalInstance == this)
            LocalInstance = null;
    }

    private void OnHealthChanged(float oldVal, float newVal, bool asServer)
    {
        if (_healthStat != null)
            _healthStat.SetCurrentValueDirectly(newVal);
    }

    public void Init()
    {
        foreach (var stat in stats)
        {
            if (stat.statData != null)
                stat.Init(stat.statData.baseValue, stat.statData.maxValue);
            else
                Debug.LogWarning($"[StatManager] StatData is null for {stat.statType}");
        }
    }

    public Stat GetStat(StatType type) => stats.Find(s => s.statType == type);

    [Server]
    public void TakeDamage(int damage, string attackerName = "", Vector3? hitDirection = null)
    {
        if (_healthStat == null || _deathManager.IsDead()) return;

        if (hitDirection.HasValue)
            _deathManager.SetLastDamageDirection(hitDirection.Value);
        _deathManager.SetLastKillerName(attackerName);

        float currentHealth = _healthStat.GetCurrentValue();
        float newHealth = currentHealth - damage;

        if (newHealth <= 0)
        {
            _healthStat.SetCurrentValueDirectly(0);
            _syncedHealth.Value = 0;
            _deathManager.SetIsDead(true);

            // 禁用控制（移动/视角）
            _deathManager.DisablePlayerControls();

            if (_lifeStateManager != null)
                _lifeStateManager.ServerSetState(LifeStateType.Dead);
        }
        else
        {
            _healthStat.Modify(-damage);
            _syncedHealth.Value = _healthStat.GetCurrentValue();
        }

        _lastDamageTime = Time.time;
        if (_regenCoroutine != null)
            StopCoroutine(_regenCoroutine);
        _regenCoroutine = StartCoroutine(RegenCoroutine());
    }

    [ServerRpc(RequireOwnership = true)]
    public void RequestTakeDamage(int damage, string attackerName = "", Vector3? hitDirection = null)
    {
        if (damage <= 0) return;
        TakeDamage(damage, attackerName, hitDirection);
    }

    [Server]
    public void ResetHealth()
    {
        if (_healthStat != null)
        {
            float max = _healthStat.GetMaxValue();
            _healthStat.SetCurrentValueDirectly(max);
            _syncedHealth.Value = max;
        }
    }

    private IEnumerator RegenCoroutine()
    {
        yield return new WaitForSeconds(regenDelay);

        while (_healthStat != null && _healthStat.GetCurrentValue() < _healthStat.GetMaxValue() && !_deathManager.IsDead())
        {
            float max = _healthStat.GetMaxValue();
            float current = _healthStat.GetCurrentValue();
            float regen = Mathf.Min(regenAmountPerTick, max - current);
            _healthStat.Modify(regen);
            _syncedHealth.Value = _healthStat.GetCurrentValue();
            yield return new WaitForSeconds(regenInterval);
        }
        _regenCoroutine = null;
    }

    public float GetCurrentHealth() => _healthStat?.GetCurrentValue() ?? 0;
    public float GetMaxHealth() => _healthStat?.GetMaxValue() ?? 0;
    public bool IsDead() => _deathManager.IsDead() || GetCurrentHealth() <= 0;
}