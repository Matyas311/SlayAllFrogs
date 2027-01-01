using System.Collections.Generic;
using UnityEngine;

public class DustTrail : MonoBehaviour
{
    [SerializeField] playerLoadout loadout;
    [SerializeField] PlayerStats stats;
    [SerializeField] HazardPool dustPoolPrefab;
    [SerializeField] float damageMultiplier = 0.5f;
    [SerializeField] float trackOffset = 0.9f;

    private struct TrailNode
    {
        public Vector3 position;
        public float expireTime;
        public int trackId;
    }

    private readonly List<TrailNode> nodes = new List<TrailNode>();
    private Vector3 lastSpawnPos;
    private bool hasLastPos;
    private float tickTimer;

    void Update()
    {
        float radius = dustPoolPrefab != null ? dustPoolPrefab.Radius : 2f;
        float lifetime = dustPoolPrefab != null ? dustPoolPrefab.Lifetime : 3f;
        float tickInterval = dustPoolPrefab != null ? dustPoolPrefab.TickInterval : 0.5f;
        float spacing = radius * 1.2f;

        if (loadout != null && loadout.HasCombo(Combo.Dust) && dustPoolPrefab != null)
        {
            Vector3 flatPos = new Vector3(transform.position.x, 0.05f, transform.position.z);

            if (!hasLastPos || nodes.Count == 0 || Vector3.Distance(flatPos, lastSpawnPos) >= spacing)
            {
                bool hasMirage = loadout.HasCombo(Combo.Mirage);

                if (hasMirage)
                {
                    Vector3 moveDir = (hasLastPos && (flatPos - lastSpawnPos).sqrMagnitude > 0.0001f)
                        ? (flatPos - lastSpawnPos).normalized
                        : new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;

                    Vector3 right = Vector3.Cross(Vector3.up, moveDir).normalized;
                    SpawnNode(flatPos - right * trackOffset, lifetime, 0);
                    SpawnNode(flatPos + right * trackOffset, lifetime, 1);
                }
                else
                {
                    SpawnNode(flatPos, lifetime, 0);
                }

                lastSpawnPos = flatPos;
                hasLastPos = true;
            }
        }
        else
        {
            hasLastPos = false;
        }

        if (nodes.Count == 0) return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            tickTimer -= tickInterval;
            TickDamage(radius);
        }
    }

    void SpawnNode(Vector3 pos, float lifetime, int trackId)
    {
        HazardPool visual = Instantiate(dustPoolPrefab, pos, Quaternion.identity);
        visual.Init(0f);

        nodes.Add(new TrailNode
        {
            position = pos,
            expireTime = Time.time + lifetime,
            trackId = trackId
        });
    }

    void TickDamage(float radius)
    {
        for (int i = nodes.Count - 1; i >= 0; i--)
        {
            if (Time.time >= nodes[i].expireTime)
                nodes.RemoveAt(i);
        }

        if (nodes.Count == 0) return;

        var alreadyHit = new HashSet<(EnemyScript, int)>();
        float damage = stats.damage * damageMultiplier;

        foreach (TrailNode node in nodes)
        {
            Collider[] hits = Physics.OverlapSphere(node.position, radius, ~0, QueryTriggerInteraction.Collide);
            foreach (Collider c in hits)
            {
                EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
                if (enemy == null || enemy.IsDead || !alreadyHit.Add((enemy, node.trackId))) continue;

                enemy.TakeDamage(damage);
            }
        }
    }
}