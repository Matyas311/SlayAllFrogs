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

    private const float PSSpeed = 20f;

    private const float magnetStopOffset = 20f;
    private const float magnetLingerDuration = 1f;
    private const float magnetPullRadius = 7f;
    private const float magnetPullSpeed = 15f;

    private bool isLingering;
    private float lingerTimer;
    private readonly System.Collections.Generic.HashSet<EnemyScript> hitEnemies = new System.Collections.Generic.HashSet<EnemyScript>();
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
            speed = PSSpeed;
            bulletDamage = 0f;
            destroyOnHit = false;
            dealsImpactDamage = false;
        }
        if (combo == Combo.Light)
        {
            speed = PSSpeed;
            destroyOnHit = false;
            dealsImpactDamage = true;
        }
    }

    void Update()
    {
        if (combo == Combo.Magnet)
        {
            UpdateMagnet();
            return;
        }

        float step = speed * Time.deltaTime;

        if (combo == Combo.Light && HitsObstacle(step))
        {
            Destroy(gameObject);
            return;
        }

        transform.position += direction * step;

        if (Vector3.Distance(transform.position, spawnPosition) >= maxDistance)
            Destroy(gameObject);
    }

    bool HitsObstacle(float step)
    {
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, step, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<EnemyScript>() != null) return false;
            if (hit.collider.CompareTag("Player") || hit.collider.GetComponentInParent<CharacterController>() != null) return false;
            if (hit.collider.CompareTag("Bullet")) return false;

            return true;
        }
        return false;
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

    public bool CanHit(EnemyScript enemy)
    {
        if (destroyOnHit) return true;
        return hitEnemies.Add(enemy);
    }

}