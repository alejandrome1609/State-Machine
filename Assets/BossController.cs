using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BossController : Character
{
    //recieved feedback that the boss should actually follow the player, so, these references here are the navmesh agent that moves our boss and the player it follows.
    public NavMeshAgent agent;
    public Transform player;
    //same idea as the player, these are the different states the boss can be in.
    protected enum BossState
    {
        Chase,
        Windup,
        Attack,
        Recover,
        Stunned,
        Dead
    }
    public float windupDuration = 1f;
    public float attackDuration = 0.2f;
    public float recoveryDuration = 1.5f;
    protected float stateTimeRemaining = 0f;
    public PlayerController playerController;
    public int attackDamage = 10;
    public float attackRange = 6.5f;
    public float stunDuration = 2f;
    public GameManager gameManager;
    public Slider healthBar;
    protected virtual void OnStateChanged()
    {
        //child bosses can respond when their state changes.
    }
    protected virtual BossState GetStateAfterAttack()
    {
        return BossState.Recover;
    }

    public virtual void OnAttackHit()
    {
        //most bosses dont need extra behavior after hitting the player.
    }
    public virtual void UpdateWindup()
    {
        //bosses can do something while preparing their attack.
    }
    public virtual bool MoveIntoPosition()
    {
        agent.SetDestination(player.position);

        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= agent.stoppingDistance + 0.5f;
    }
    public virtual void UpdateAttack()
    {
        //bosses can do something each frame while attacking.
    }
    public virtual void StopAnimation()
    {
        //bosses with animations can decide how to stop them.
    }
    public virtual void StopAttack()
    {
        //each boss can stop its own attack behavior.
    }
    public virtual float PrepareAttack()
    {
        return windupDuration;
    }
    public virtual void PerformAttack()
    {
        //each boss type will decide what its attack does.
    }
    //the player calls this when landing an attack, passing in how much damage it does.
    public override void TakeDamage(int damage)
    {
        if (currentState == BossState.Dead)
        {
            return;
        }

        base.TakeDamage(damage);

        //keeps health from showing negative numbers and enters the dead state.
        if (health <= 0)
        {
            SetState(BossState.Dead);
        }
        healthBar.value = health;
    }
    //boss starts by chasing the player.
    protected BossState currentState = BossState.Chase;
    //just like the player script, state changes go through this function.

    protected void SetState(BossState newState)
    {
        if (currentState == newState)
        {
            return;
        }

        //leaving Attack turns off whatever attack this boss was doing.
        if (currentState == BossState.Attack)
        {
            StopAttack();
        }

        currentState = newState;
        OnStateChanged();

        if (currentState == BossState.Chase)
        {
            agent.isStopped = false;
        }
        else if (currentState == BossState.Windup)
        {
            agent.isStopped = true;

            //faces the player once when preparing a new attack.
            Vector3 playerDirection = player.position - transform.position;
            playerDirection.y = 0f;

            if (playerDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(playerDirection);
            }

            stateTimeRemaining = PrepareAttack();
        }
        else if (currentState == BossState.Attack)
        {
            agent.isStopped = true;
            stateTimeRemaining = attackDuration;
            PerformAttack();
        }
        else if (currentState == BossState.Recover)
        {
            agent.isStopped = true;
            stateTimeRemaining = recoveryDuration;
        }
        else if (currentState == BossState.Stunned)
        {
            //a successful parry stops both movement and the weapon animation.
            agent.isStopped = true;
            stateTimeRemaining = stunDuration;
            StopAnimation();
        }
        else if (currentState == BossState.Dead)
        {
            agent.isStopped = true;
            gameManager.EndGame(true);
            StopAnimation();
        }
    }
    //the player calls this after a successful parry.
    public virtual void GetParried()
    {
        if (currentState == BossState.Dead)
        {
            return;
        }

        SetState(BossState.Stunned);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        healthBar.maxValue = health;
        healthBar.value = health;
    }

    // Update is called once per frame
    protected void Update()
    {
        //dead bosses shouldnt be chasing or attacking anyone lol.
        if (currentState == BossState.Dead)
        {
            return;
        }
        //start by assuming we stay in our current state, then check if we need to change.
        BossState nextState = currentState;

        if (currentState == BossState.Chase)
        {
            if (MoveIntoPosition() == true)
            {
                nextState = BossState.Windup;
            }
        }
        else
        {
            if (currentState == BossState.Windup)
            {
                UpdateWindup();
            }
            if (currentState == BossState.Attack)
            {
                UpdateAttack();
            }
            //the other living states use a countdown to decide when they finish
            stateTimeRemaining = stateTimeRemaining - Time.deltaTime;

            if (stateTimeRemaining <= 0f)
            {
                if (currentState == BossState.Windup)
                {
                    nextState = BossState.Attack;
                }
                else if (currentState == BossState.Attack)
                {
                    nextState = GetStateAfterAttack();
                }
                else if (currentState == BossState.Recover)
                {
                    nextState = BossState.Chase;
                }
                else if (currentState == BossState.Stunned)
                {
                    nextState = BossState.Chase;
                }
            }
        }
        //applies whatever state we decided on after checking everything above.
        SetState(nextState);
    }
}
