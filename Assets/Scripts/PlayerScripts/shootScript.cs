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
    private CharacterController playerController;
    private Transform playerRoot;
    private bulletScript activeLightBullet;

    void Awake()
    {
        playerController = GetComponentInParent<CharacterController>();
        playerRoot = playerController != null ? playerController.transform : transform.root;
    }
    void Update()
    {
        ComboSlot slot = loadout.ActiveSlot;
        Combo activeCombo = slot.ActiveCombo;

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

                GameObject prefab = GetPrefab(current);
                GameObject bulletObj = Instantiate(prefab, barrelTip.position, rotation);
                bulletScript bullet = bulletObj.GetComponent<bulletScript>();
                bullet.Init(direction, stats.damage, stats.projectileSpeed, current, activeCombo, slot.IsEmpowered, impact);

                if (activeCombo == Combo.Light)
                    activeLightBullet = bullet;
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

    GameObject GetPrefab(Element element)
    {
        foreach (ElementBullet eb in elementBullets)
            if (eb.element == element && eb.prefab != null)
                return eb.prefab;

        return bulletPrefab;
    }
}