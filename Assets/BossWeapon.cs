using UnityEngine;

public class BossWeapon : GenericThing
{
    private bool attackActive = false;
    private bool alreadyHit = false;
    private int damage;
    private BossController owner;

    public void BeginAttack(int attackDamage, BossController attackingBoss)
    {
        damage = attackDamage;
        owner = attackingBoss;
        alreadyHit = false;
        attackActive = true;
    }

    public void EndAttack()
    {
        attackActive = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryHitPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryHitPlayer(other);
    }

    private void TryHitPlayer(Collider other)
    {
        if (attackActive == false || alreadyHit == true)
        {
            return;
        }

        //stops this weapon from damaging anyone after its boss is disabled.
        if (owner == null || owner.isActiveAndEnabled == false)
        {
            return;
        }
        //touching the player's weapon trigger doesnt count as hitting their body.
        if (other.isTrigger == true)
        {
            return;
        }
        PlayerController hitPlayer = other.GetComponentInParent<PlayerController>();

        if (hitPlayer != null)
        {
            //mark the hit first, since takedamage could apparently trigger a parry.
            alreadyHit = true;
            hitPlayer.TakeDamage(damage);
            owner.OnAttackHit();
        }
    }
}

