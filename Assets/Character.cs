using UnityEngine;

public class Character : GenericThing
{
    public int health = 100;

    public virtual void TakeDamage(int damage)
    {
        health = health - damage;

        if (health < 0)
        {
            health = 0;
        }
    }
}
