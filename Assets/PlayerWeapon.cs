using UnityEngine;

public class PlayerWeapon : GenericThing
{
    public float hitWindowDuration = 0.2f;

    private float hitTimeRemaining = 0f;
    private bool alreadyHit = false;
    private int damage;
    private PlayerController owner;

    public void BeginAttack(int attackDamage, PlayerController player)
    {
        damage = attackDamage;
        owner = player;
        alreadyHit = false;
        hitTimeRemaining = hitWindowDuration;
    }

    public void EndAttack()
    {
        hitTimeRemaining = 0f;
    }

    void Update()
    {
        if (hitTimeRemaining > 0f)
        {
            hitTimeRemaining = hitTimeRemaining - Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryHitBoss(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryHitBoss(other);
    }

    private void TryHitBoss(Collider other)
    {
        if (hitTimeRemaining <= 0f || alreadyHit == true)
        {
            return;
        }

        if (owner == null || owner.isActiveAndEnabled == false)
        {
            return;
        }

        //hitting another weapon's trigger doesnt count as hitting the boss.
        if (other.isTrigger == true)
        {
            return;
        }

        BossController hitBoss =
            other.GetComponentInParent<BossController>();

        if (hitBoss != null)
        {
            alreadyHit = true;
            hitBoss.TakeDamage(damage);
        }
    }
}
