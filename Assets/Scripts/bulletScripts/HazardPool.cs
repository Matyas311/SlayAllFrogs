using UnityEngine;
using System.Collections.Generic;

public class HazardPool : MonoBehaviour
{

    [Header("Timing & Area")]
    [SerializeField] float radius = 3.5f;
    [SerializeField] float lifetime = 2f;
    [SerializeField] float tickInterval = 0.5f;

    [Header("Damage (Lava)")]
    [SerializeField] float damageMultiplier = 0.333f;

    [Header("Slow (Mud)")]
    [SerializeField] float slowMultiplier = 1f;

    private float baseDamage;
    private float lifeTimer;
    private float tickTimer;

    public float Radius => radius;
    public float Lifetime => lifetime;
    public float TickInterval => tickInterval;


    public void Init(float damage)
    {
        baseDamage = damage;
        lifeTimer = lifetime;
        tickTimer = 0f;
        Tick(); // První tik hned při dopadu, ať i rychlá žába dostane zásah
    }

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            tickTimer -= tickInterval;
            Tick();
        }
    }

    void Tick()
    {
        if (damageMultiplier <= 0f && slowMultiplier >= 1f) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius, ~0, QueryTriggerInteraction.Collide);
        var alreadyHit = new HashSet<EnemyScript>();

        foreach (Collider c in hits)
        {
            EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
            if (enemy == null || enemy.IsDead || !alreadyHit.Add(enemy)) continue;

            if (damageMultiplier > 0f)
                enemy.TakeDamage(baseDamage * damageMultiplier);

            if (slowMultiplier < 1f)
                enemy.ApplySlow(tickInterval + 0.1f, slowMultiplier);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = damageMultiplier > 0f ? Color.red : new Color(0.55f, 0.35f, 0.15f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
