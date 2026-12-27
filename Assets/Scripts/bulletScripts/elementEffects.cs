using System.Runtime.InteropServices;
using UnityEngine;
using System.Collections.Generic;

public static class ElementEffects
{
    //Water related
    const float WaterRadius = 4f;
    const float WaterDamageMultiplier = 0.5f;

    //Electricity related
    const int ChainTargets = 3;
    const float ChainRange = 12f;
    const float ChainDamageMultiplier = 0.5f;

    //Storm related
    const int StormTargets = 5;
    const float StormRange = 18f;
    const float StormExecuteChance = 0.10f;

    //Explosion related
    const float ExplosionRadius = 4f;
    public const float ExplosionDamageMultiplier = 0.8f;

    public static void OnHit(Element element, Combo combo, EnemyScript primary, Vector3 point, float damage, Vector3 hitDirection, GameObject impactPrefab = null)
    {
        if (combo != Combo.None)
        {
            switch (combo)
            {
                case Combo.Storm:
                    TryExecute(primary, StormExecuteChance);
                    Chain(primary, damage * ChainDamageMultiplier, StormTargets, StormRange, StormExecuteChance);
                    break;
                case Combo.Ice:
                    primary.ApplyIceStack();
                    break;
                case Combo.Explosion:
                    primary.ApplyBurn(2, 0.05f);
                    break;
                case Combo.Lava:
                case Combo.Mud:
                    SpawnPool(impactPrefab, point, damage);
                    break;
            }
            return;
        }

        switch (element)
        {
            case Element.Water:
                Splash(primary, point, damage * WaterDamageMultiplier, WaterRadius);
                break;
            case Element.Fire:
                primary.ApplyBurn(2, 0.05f);
                break;
            case Element.Ground:
                primary.ApplySlow(2f, 0.7f);
                break;
            case Element.Wind:
                primary.ApplyKnockback(hitDirection, 18f);
                break;
            case Element.Electricity:
                Chain(primary, damage * ChainDamageMultiplier, ChainTargets, ChainRange);
                break;
        }
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////WATER RELATED FUNCTIONS///////////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    static void Splash(EnemyScript primary, Vector3 center, float damage, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);
        var alreadyHit = new System.Collections.Generic.HashSet<EnemyScript>();

        foreach (Collider c in hits)
        {
            EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
            if (enemy == null || enemy == primary) continue;
            if (!alreadyHit.Add(enemy)) continue;

            enemy.TakeDamage(damage);
        }
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////ELECTRICITY RELATED FUNCTIONS/////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    static void Chain(EnemyScript primary, float damage, int totalTargets, float range, float executeChance = 0f)
    {
        var alreadyHit = new HashSet<EnemyScript> { primary };
        EnemyScript current = primary;

        for (int i = 0; i < totalTargets; i++)
        {
            EnemyScript next = FindNearest(current.transform.position, range, alreadyHit);
            if (next == null) break;

            next.TakeDamage(damage);
            if (executeChance > 0f) TryExecute(next, executeChance);

            alreadyHit.Add(next);
            current = next;
        }
    }
    //Storm execute
    static void TryExecute(EnemyScript target, float chance)
    {
        if (target == null || target.IsDead || target.isBoss) return;
        if (Random.value < chance)
        {
            target.TakeDamage(999999f);
            Debug.Log("SMITTEN");
        }

    }

    static EnemyScript FindNearest(Vector3 from, float range, HashSet<EnemyScript> exclude)
    {
        Collider[] hits = Physics.OverlapSphere(from, range, ~0, QueryTriggerInteraction.Collide);

        EnemyScript best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider collider in hits)
        {
            EnemyScript enemy = collider.GetComponent<EnemyScript>();
            if (enemy == null || enemy.IsDead || exclude.Contains(enemy)) continue;

            float distance = (enemy.transform.position - from).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = enemy;
            }
        }
        return best;
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////EXPLOSION COMBO RELATED FUNCTIONS/////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    public static void Explode(EnemyScript source, Vector3 center, float damage)
    {
        Collider[] hits = Physics.OverlapSphere(center, ExplosionRadius, ~0, QueryTriggerInteraction.Collide);
        var alreadyHit = new HashSet<EnemyScript>();

        foreach (Collider c in hits)
        {
            EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
            if (enemy == null || enemy == source || enemy.IsDead) continue;
            if (!alreadyHit.Add(enemy)) continue;

            enemy.TakeDamage(damage);
        }
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////POOL COMBOS RELATED FUNCTIONS/////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    static void SpawnPool(GameObject prefab, Vector3 point, float damage)
    {
        if (prefab == null) return;

        Vector3 groundPos = new Vector3(point.x, 0.05f, point.z);
        GameObject poolObj = Object.Instantiate(prefab, groundPos, Quaternion.identity);
        poolObj.GetComponent<HazardPool>()?.Init(damage);
    }

}
