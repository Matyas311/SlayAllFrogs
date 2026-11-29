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
    const float ChainRange = 10f;
    const float ChainDamageMultiplier = 0.5f;

    public static void OnHit(Element element, EnemyScript primary, Vector3 point, float damage, Vector3 hitDirection)
    {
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
    static void Chain(EnemyScript primary, float damage, int totalTargets, float range)
    {
        var alreadyHit = new HashSet<EnemyScript> { primary };
        EnemyScript current = primary;

        for (int i = 0; i < totalTargets; i++)
        {
            EnemyScript next = FindNearest(current.transform.position, range, alreadyHit);
            if (next == null) break;
            next.TakeDamage(damage);
            alreadyHit.Add(next);

            current = next;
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

}
