using System;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] float HP;
    public float contactDamage = 12f;
    public float enemyMoveSpeed;
    public bool isBoss = false;

    [Header("Visuals")]
    [SerializeField] Material frozenMaterial;

    private float maxHP;
    private GameObject player;

    public static event Action OnEnemyDeath;
    private float enemyRotateSpeed = 100.0f;
    private bool isDead;
    public bool IsDead => isDead;

    //Fire related
    private int burnTicksLeft;
    private float burnTimer;
    private float burnPercent;

    //Ground related
    private float slowTimeLeft;
    private float slowMultiplier = 1f;

    //Wind related
    private Vector3 knockbackVelocity;
    private float knockbackDrag = 24f;

    private HitFlash hitFlash;

    //Ice related
    private int iceStacks;
    private float iceSlowMultiplier = 1f;
    private bool isFrozen;
    private float freezeTimeLeft;

    //Explosion related
    private float primedExplosionDamage;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        hitFlash = GetComponent<HitFlash>();
        maxHP = HP;

    }

    void Update()
    {
        HandleFreeze();
        if (player && !isFrozen)
        {
            Vector3 direction = player.transform.position - transform.position;
            direction.y = 0f;
            float distance = direction.magnitude;
            direction.Normalize();

            float singleStep = enemyRotateSpeed * Time.deltaTime;
            Vector3 newDirection = Vector3.RotateTowards(transform.forward, direction, singleStep, 0.0f);
            transform.rotation = Quaternion.LookRotation(newDirection);

            if (distance > 7f)
                transform.position += direction * enemyMoveSpeed * slowMultiplier * iceSlowMultiplier * Time.deltaTime;
        }

        HandleBurn();
        HandleSlow();
        HandleKnockback();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        hitFlash?.Flash(damage, maxHP);
        HP -= damage;
        if (HP <= 0f)
        {
            isDead = true;
            if (primedExplosionDamage > 0f)
            {
                float expDamage = primedExplosionDamage;
                primedExplosionDamage = 0f;
                ElementEffects.Explode(this, transform.position, expDamage);
            }
            OnEnemyDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Bullet")) return;

        bulletScript bullet = other.GetComponent<bulletScript>();
        if (bullet == null || !bullet.CanHit(this)) return;
        if (bullet.dealsImpactDamage)
        {
            bool wasFrozen = isFrozen;
            float finalDamage = bullet.bulletDamage;

            if (wasFrozen)
            {
                finalDamage *= 1.5f;
                Unfreeze();
            }
            else if (bullet.combo == Combo.Ice)
            {
                finalDamage *= 0.5f;
            }

            if (bullet.combo == Combo.Explosion)
                primedExplosionDamage = bullet.bulletDamage * ElementEffects.ExplosionDamageMultiplier;
            else
                primedExplosionDamage = 0f;

            TakeDamage(finalDamage);

            if (!isDead && !(wasFrozen && bullet.combo == Combo.Ice))
            {
                ElementEffects.OnHit(bullet.element, bullet.combo, this, transform.position, finalDamage, bullet.Direction, bullet.impactPrefab, bullet.isEmpowered);
            }
        }

        if (bullet.destroyOnHit)
            Destroy(other.gameObject);
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////FIRE RELATED FUNCTIONS////////////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////

    public void ApplyBurn(int ticks, float percentOfHP)
    {
        if (burnTicksLeft <= 0) burnTimer = 0f;
        burnTicksLeft = ticks;
        burnPercent = percentOfHP;

    }

    void HandleBurn()
    {
        if (burnTicksLeft <= 0) return;

        burnTimer += Time.deltaTime;
        if (burnTimer >= 1f)
        {
            burnTimer -= 1f;
            burnTicksLeft--;
            TakeDamage(maxHP * burnPercent);
            if (burnTicksLeft <= 0 && !isDead)
                primedExplosionDamage = 0f;
        }
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////GROUND ELEMENT RELATED FUNCTIONS//////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    public void ApplySlow(float seconds, float speedMultiplier)
    {
        if (slowTimeLeft > 0f && speedMultiplier > slowMultiplier) return;

        slowMultiplier = speedMultiplier;
        slowTimeLeft = seconds;
    }

    void HandleSlow()
    {
        if (slowTimeLeft <= 0f) return;

        slowTimeLeft -= Time.deltaTime;
        if (slowTimeLeft <= 0f)
        {
            slowMultiplier = 1f;
        }
    }



    //////////////////////////////////////////////////////////////////////////////////////
    ////////WIND ELEMENT RELATED FUNCTIONS////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    public void ApplyKnockback(Vector3 direction, float force)
    {
        direction.y = 0f;
        knockbackVelocity = direction.normalized * force;
    }

    void HandleKnockback()
    {
        if (knockbackVelocity == Vector3.zero) return;

        transform.position += knockbackVelocity * Time.deltaTime;
        knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, knockbackDrag * Time.deltaTime);
    }


    //////////////////////////////////////////////////////////////////////////////////////
    ////////ICE COMBO RELATED FUNCTIONS///////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    public void ApplyIceStack()
    {
        if (isFrozen) return;

        iceStacks++;
        float freezeChance = iceStacks * 0.15f;

        if (UnityEngine.Random.value < freezeChance)
            Freeze(2.5f);
        else
            iceSlowMultiplier = Mathf.Max(0.36f, 1f - iceStacks * 0.08f);

    }

    void Freeze(float duration)
    {
        isFrozen = true;
        freezeTimeLeft = duration;
        iceStacks = 0;
        iceSlowMultiplier = 1f;
        hitFlash?.SetOverrideMaterial(frozenMaterial);
    }

    void Unfreeze()
    {
        isFrozen = false;
        freezeTimeLeft = 0f;
        hitFlash?.SetOverrideMaterial(null);
    }

    void HandleFreeze()
    {
        if (!isFrozen) return;

        freezeTimeLeft -= Time.deltaTime;
        if (freezeTimeLeft <= 0f)
            Unfreeze();
    }

    //////////////////////////////////////////////////////////////////////////////////////
    ////////MAGNET COMBO RELATED FUNCTIONS////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////
    public void PullToward(Vector3 targetPosition, float pullSpeed)
    {
        if (isDead) return;

        Vector3 flatTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        transform.position = Vector3.MoveTowards(transform.position, flatTarget, pullSpeed * Time.deltaTime);
    }
}
