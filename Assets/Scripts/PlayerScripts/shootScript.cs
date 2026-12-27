using System;
using UnityEngine;

public class ShootScript : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] ElementBullet[] elementBullets;
    [SerializeField] Transform barrelTip;
    [SerializeField] PlayerStats stats;
    [SerializeField] playerLoadout loadout;
    [SerializeField] GameObject lavaPoolPrefab;
    [SerializeField] GameObject mudPoolPrefab;

    private float lastShotTime = 0.0f;

    void Update()
    {
        ComboSlot slot = loadout.ActiveSlot;
        Combo activeCombo = slot.ActiveCombo;
        float cooldown = activeCombo == Combo.Magnet ? stats.fireRate * 2f : stats.fireRate;

        if (Input.GetMouseButtonDown(0) && Time.time - lastShotTime >= cooldown)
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

            GameObject prefab = GetPrefab(current);
            GameObject bullet = Instantiate(prefab, barrelTip.position, rotation);
            bullet.GetComponent<bulletScript>().Init(direction, stats.damage, stats.projectileSpeed, current, activeCombo, slot.IsEmpowered, impact);
        }
    }

    GameObject GetPrefab(Element element)
    {
        foreach (ElementBullet eb in elementBullets)
            if (eb.element == element && eb.prefab != null)
                return eb.prefab;

        return bulletPrefab;
    }
}