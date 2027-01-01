using System;
using UnityEngine;

public class ShootScript : MonoBehaviour
{
    [SerializeField] Transform barrelTip;
    [SerializeField] PlayerStats stats;
    [SerializeField] playerLoadout loadout;
    [SerializeField] GameObject lavaPoolPrefab;
    [SerializeField] GameObject mudPoolPrefab;

    [Header("Bullet Prefabs")]
    [SerializeField] GameObject defaultBulletPrefab;
    [SerializeField] ElementBulletSet baseBullets;
    [SerializeField] ElementBulletSet empoweredBullets;
    [SerializeField] ComboBulletSet comboBullets;

    [Header("Plasma Combo")]
    [SerializeField] LineRenderer plasmaBeam;
    private const float PlasmaMaxRange = 30f;
    private const float PlasmaBeamRadius = 0.6f;
    private const float PlasmaTickInterval = 0.5f;
    private const float PlasmaDamageMultiplier = 0.5f;
    private LineRenderer plasmaBeamMirage;
    private float plasmaTickTimer;

    private float lastShotTime = 0.0f;
    private CharacterController playerController;
    private Transform playerRoot;
    private bulletScript activeLightBullet;
    private float mirageSpread = 1.2f;

    void Awake()
    {
        playerController = GetComponentInParent<CharacterController>();
        playerRoot = playerController != null ? playerController.transform : transform.root;

        if (plasmaBeam != null)
        {
            plasmaBeam.enabled = false;
            plasmaBeamMirage = Instantiate(plasmaBeam, plasmaBeam.transform.parent);
            plasmaBeamMirage.enabled = false;
        }
    }
    void Update()
    {
        ComboSlot slot = loadout.ActiveSlot;
        Combo activeCombo = slot.ActiveCombo;
        if (activeCombo == Combo.Plasma)
        {
            HandlePlasma();
            return;
        }
        else
        {
            DisablePlasmaBeams();
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (activeCombo == Combo.Light && activeLightBullet != null)
            {
                TeleportTo(activeLightBullet.transform.position);
                Destroy(activeLightBullet.gameObject);
                activeLightBullet = null;
                return;
            }

            float cooldown = activeCombo == Combo.Magnet ? stats.fireRate * 2f : stats.fireRate;
            if (Time.time - lastShotTime >= cooldown)
            {
                lastShotTime = Time.time;

                Vector3 direction = transform.forward;
                direction.y = 0f;
                direction.Normalize();

                Quaternion rotation = Quaternion.LookRotation(direction);
                Element current = slot.First;

                GameObject impact = null;
                if (activeCombo == Combo.Lava) impact = lavaPoolPrefab;
                else if (activeCombo == Combo.Mud) impact = mudPoolPrefab;

                GameObject prefab = ResolveBulletPrefab(slot);
                bool hasMirage = loadout.HasCombo(Combo.Mirage);

                if (hasMirage)
                {
                    Vector3 right = Vector3.Cross(Vector3.up, direction).normalized;
                    SpawnBullet(prefab, barrelTip.position - right * mirageSpread, rotation, direction, current, activeCombo, slot.IsEmpowered, impact);
                    SpawnBullet(prefab, barrelTip.position + right * mirageSpread, rotation, direction, current, activeCombo, slot.IsEmpowered, impact);
                }
                else
                {
                    SpawnBullet(prefab, barrelTip.position, rotation, direction, current, activeCombo, slot.IsEmpowered, impact);
                }
            }
        }
    }

    void TeleportTo(Vector3 targetPosition)
    {
        if (playerRoot == null) return;
        Vector3 destination = new Vector3(targetPosition.x, playerRoot.position.y, targetPosition.z);

        if (playerController != null)
        {
            playerController.enabled = false;
            playerRoot.position = destination;
            playerController.enabled = true;
        }
        else
        {
            playerRoot.position = destination;
        }
    }

    GameObject ResolveBulletPrefab(ComboSlot slot)
    {
        Combo combo = slot.ActiveCombo;
        Element first = slot.First;

        if (combo != Combo.None)
        {
            GameObject comboPrefab = comboBullets.Get(combo);
            if (comboPrefab != null) return comboPrefab;
        }
        else if (slot.IsEmpowered)
        {
            GameObject empPrefab = empoweredBullets.Get(first);
            if (empPrefab != null) return empPrefab;
        }

        GameObject basePrefab = baseBullets.Get(first);
        return basePrefab != null ? basePrefab : defaultBulletPrefab;
    }

    void SpawnBullet(GameObject prefab, Vector3 pos, Quaternion rot, Vector3 dir, Element elem, Combo activeCombo, bool empowered, GameObject impact)
    {
        GameObject bulletObj = Instantiate(prefab, pos, rot);
        bulletScript bullet = bulletObj.GetComponent<bulletScript>();
        bullet.Init(dir, stats.damage, stats.projectileSpeed, elem, activeCombo, empowered, impact);

        if (activeCombo == Combo.Light)
            activeLightBullet = bullet;
    }


    void HandlePlasma()
    {
        Vector3 direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();

        plasmaTickTimer += Time.deltaTime;
        bool doDamage = false;
        if (plasmaTickTimer >= PlasmaTickInterval)
        {
            plasmaTickTimer -= PlasmaTickInterval;
            doDamage = true;
        }

        float tickDamage = stats.damage * PlasmaDamageMultiplier;

        if (loadout.HasCombo(Combo.Mirage))
        {
            Vector3 right = Vector3.Cross(Vector3.up, direction).normalized;
            UpdateSingleBeam(plasmaBeam, barrelTip.position - right * mirageSpread / 4, direction, doDamage, tickDamage);
            UpdateSingleBeam(plasmaBeamMirage, barrelTip.position + right * mirageSpread / 4, direction, doDamage, tickDamage);
        }
        else
        {
            UpdateSingleBeam(plasmaBeam, barrelTip.position, direction, doDamage, tickDamage);
            if (plasmaBeamMirage != null) plasmaBeamMirage.enabled = false;
        }
    }

    void UpdateSingleBeam(LineRenderer beam, Vector3 origin, Vector3 direction, bool doDamage, float tickDamage)
    {
        float beamLength = PlasmaMaxRange;
        RaycastHit[] wallHits = Physics.RaycastAll(origin, direction, PlasmaMaxRange, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in wallHits)
        {
            if (hit.collider.GetComponentInParent<EnemyScript>() != null) continue;
            if (hit.collider.CompareTag("Player") || hit.collider.GetComponentInParent<CharacterController>() != null) continue;
            if (hit.collider.CompareTag("Bullet")) continue;

            if (hit.distance < beamLength)
                beamLength = hit.distance;
        }

        if (beam != null)
        {
            beam.enabled = true;
            beam.positionCount = 2;
            beam.SetPosition(0, origin);
            beam.SetPosition(1, origin + direction * beamLength);
        }

        if (!doDamage) return;
        var hitEnemies = new System.Collections.Generic.HashSet<EnemyScript>();

        Collider[] pointBlank = Physics.OverlapSphere(origin, PlasmaBeamRadius, ~0, QueryTriggerInteraction.Collide);
        foreach (Collider c in pointBlank)
        {
            EnemyScript enemy = c.GetComponentInParent<EnemyScript>();
            if (enemy != null && !enemy.IsDead && hitEnemies.Add(enemy))
                enemy.TakeDamage(tickDamage);
        }

        RaycastHit[] beamHits = Physics.SphereCastAll(origin, PlasmaBeamRadius, direction, beamLength, ~0, QueryTriggerInteraction.Collide);
        foreach (RaycastHit hit in beamHits)
        {
            EnemyScript enemy = hit.collider.GetComponentInParent<EnemyScript>();
            if (enemy != null && !enemy.IsDead && hitEnemies.Add(enemy))
                enemy.TakeDamage(tickDamage);
        }
    }

    void DisablePlasmaBeams()
    {
        plasmaTickTimer = 0f;
        if (plasmaBeam != null && plasmaBeam.enabled) plasmaBeam.enabled = false;
        if (plasmaBeamMirage != null && plasmaBeamMirage.enabled) plasmaBeamMirage.enabled = false;
    }
}