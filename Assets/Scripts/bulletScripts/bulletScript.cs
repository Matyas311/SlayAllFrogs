using UnityEngine;

public class bulletScript : MonoBehaviour
{
    public float bulletDamage;
    public float maxDistance = 30.0f;
    private float speed;
    private Vector3 direction;
    public Vector3 Direction => direction;
    private Vector3 spawnPosition;
    public Element element;
    public Combo combo;
    public bool isEmpowered;
    public GameObject impactPrefab;

    [Header("Behavior Flags")]
    public bool destroyOnHit = true;
    public bool dealsImpactDamage = true;

    private const float magnetSpeed = 20f;
    private const float magnetStopOffset = 20f;
    private const float magnetLingerDuration = 1f;
    private const float magnetPullRadius = 7f;
    private const float magnetPullSpeed = 15f;

    private bool isLingering;
    private float lingerTimer;

    public void Init(Vector3 dir, float damage, float projectileSpeed, Element elem, Combo activeCombo = Combo.None, bool empowered = false, GameObject impact = null)
    {
        direction = dir;
        bulletDamage = damage;
        speed = projectileSpeed;
        spawnPosition = transform.position;
        element = elem;
        combo = activeCombo;
        isEmpowered = empowered;
        impactPrefab = impact;

        if (combo == Combo.Magnet)
        {
            speed = magnetSpeed;
            bulletDamage = 0f;
            destroyOnHit = false;
            dealsImpactDamage = false;
        }
    }

    void Update()
    {
        if (combo == Combo.Magnet)
        {
            UpdateMagnet();
            return;
        }

        transform.position += direction * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, spawnPosition) >= maxDistance)
            Destroy(gameObject);
    }

    void UpdateMagnet()
    {
        PullEnemies();

        if (isLingering)
        {
            lingerTimer -= Time.deltaTime;
            if (lingerTimer <= 0f)
                Destroy(gameObject);
            return;
        }

        float travelLimit = Mathf.Max(1f, maxDistance - magnetStopOffset);
        float step = speed * Time.deltaTime;
        float traveled = Vector3.Distance(transform.position, spawnPosition);

        if (traveled + step >= travelLimit)
        {
            transform.position = spawnPosition + direction * travelLimit;
            isLingering = true;
            lingerTimer = magnetLingerDuration;
        }
        else
        {
            transform.position += direction * step;
        }
    }

    void PullEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, magnetPullRadius, ~0, QueryTriggerInteraction.Collide);
        var alreadyPulled = new System.Collections.Generic.HashSet<EnemyScript>();

        foreach (Collider c in hits)
        {
            EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
            if (enemy == null || enemy.IsDead || !alreadyPulled.Add(enemy)) continue;

            enemy.PullToward(transform.position, magnetPullSpeed);
        }
    }
}