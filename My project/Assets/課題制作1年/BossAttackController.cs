using System.Collections.Generic;
using UnityEngine;

public class BossAttackController : MonoBehaviour
{
    private Collider col;
    private BossState bossState;

    private HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

    void Awake()
    {
        col = GetComponent<Collider>();
        if (col == null) Debug.LogError("BossAttackController: Collider missing!");
        col.isTrigger = true;
        col.enabled = false;

        bossState = GetComponentInParent<BossState>();
        if (bossState == null) Debug.LogError("BossState not found!");
    }

    public void EnableCollider()
    {
        hitTargets.Clear();
        col.enabled = true;
        Debug.Log("Boss Collider Enabled");
    }

    public void DisableCollider()
    {
        col.enabled = false;
        hitTargets.Clear();
        Debug.Log("Boss Collider Disabled");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!col.enabled) return;

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null) damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null) return;

        if (hitTargets.Contains(damageable)) return;

        damageable.TakeDamage(bossState.attackPower);
        hitTargets.Add(damageable);
        Debug.Log("Boss Hit: " + other.name);
    }
}