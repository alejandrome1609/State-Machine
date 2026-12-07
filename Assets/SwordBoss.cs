using UnityEngine;
public class SwordBoss : BossController
{
    public float sideSwingWindupDuration = 1f;
    public BossWeapon weapon;
    public Animator weaponAnimator;
    public override void StopAnimation()
    {
        weaponAnimator.speed = 0f;
    }
    public override float PrepareAttack()
    {
        //restores the animation speed in case a parry froze it.
        weaponAnimator.speed = 1.2f;

        //picks which sword attack we're preparing.
        int attackChoice = Random.Range(0, 2);

        if (attackChoice == 0)
        {
            weaponAnimator.Play("BossOverhead", 0, 0f);
            return windupDuration / 1.2f;
        }
        else
        {
            weaponAnimator.Play("BossSideSwing", 0, 0f);
            return sideSwingWindupDuration / 1.2f;
        }
    }
    public override void PerformAttack()
    {
        weapon.BeginAttack(attackDamage, this);
    }
    public override void StopAttack()
    {
        weapon.EndAttack();
    }
    
}
