using UnityEngine;
using UnityEngine.AI;

public class RusherBoss : BossController
{
    //assigns these clockwise: north, east, south, west.
    public Transform[] points = new Transform[4];

    public float relocationSpeed = 12f;
    public float pauseDuration = 1f;

    private int currentPoint = 0;
    private int targetPoint = 0;
    private bool relocating = false;
    private float pauseTimeRemaining = 1f;
    public float retreatSpeed = 3f;
    public float retreatDuration = 0.15f;
    public float rushSpeed = 20f;
    public float maxRushDistance = 100f;
    private Vector3 rushEndPoint;
    private bool needsReturnToPoint = false;
    private float retreatTimeRemaining = 0f;
    private Vector3 rushDirection;
    public Collider bodyCollider;
    public BossWeapon rushHitbox;
    private bool isFollowUp = false;
    public override void GetParried()
    {
        //getting parried ends the combo, so the next rush starts fresh.
        isFollowUp = false;
        base.GetParried();
    }
    //the parent calls this whenever our state changes. boss only become still to the player during stun and recovery so rushing doesnt drag them around, which was a little annoying when testing.
    protected override void OnStateChanged()
    {
        bool ignorePlayer = true;

        if (currentState == BossState.Stunned || currentState == BossState.Recover)
        {
            ignorePlayer = false;
        }

        Physics.IgnoreCollision(bodyCollider,playerController.controller,ignorePlayer);
    }
    protected override BossState GetStateAfterAttack()
    {
        //only the first rush gets a chance to lead into another one.
        if (isFollowUp == false && Random.Range(0, 2) == 0)
        {
            isFollowUp = true;
            return BossState.Windup;
        }
        isFollowUp = false;
        return BossState.Recover;
    }

    public override void OnAttackHit()
    {
        if (currentState != BossState.Attack || isActiveAndEnabled == false)
        {
            return;
        }

        //normal contact only stops the second rush.
        if (isFollowUp == true)
        {
            isFollowUp = false;
            SetState(BossState.Recover);
        }
    }
    protected override void Start()
    {
        //still runs the parent's health bar setup.
        base.Start();

        //lets the player and rusher pass through each other.
        Physics.IgnoreCollision(bodyCollider,playerController.controller);
    }
    public override float PrepareAttack()
    {
        needsReturnToPoint = false;
        //the parent turns the boss toward the player.
        rushDirection = transform.forward;
        agent.updateRotation = false;

        retreatTimeRemaining = retreatDuration;
        pauseTimeRemaining = pauseDuration;

        return windupDuration;
    }

    public override void UpdateWindup()
    {
        if (retreatTimeRemaining > 0f)
        {
            float moveTime = Mathf.Min(Time.deltaTime, retreatTimeRemaining);
            agent.Move(-rushDirection * retreatSpeed * moveTime);
            retreatTimeRemaining = retreatTimeRemaining - moveTime;
        }
    }

    public override void PerformAttack()
    {
        //look far ahead along the direction we saved during windup.
        rushEndPoint = transform.position + rushDirection * maxRushDistance;
        NavMeshHit hit;

        //if the straight route reaches a navmesh boundary, stop there.
        if (agent.Raycast(rushEndPoint, out hit))
        {
            rushEndPoint = hit.position;
        }
        rushEndPoint.y = transform.position.y;
        rushEndPoint = Vector3.MoveTowards(rushEndPoint,transform.position,0.6f);

        float distance = Vector3.Distance(transform.position, rushEndPoint);

        //time needed to cross that distance at our rush speed.
        stateTimeRemaining = distance / rushSpeed;
        rushHitbox.BeginAttack(attackDamage, this);
    }

    public override void UpdateAttack()
    {
        Vector3 nextPosition = Vector3.MoveTowards(transform.position,rushEndPoint,rushSpeed * Time.deltaTime);
        agent.Move(nextPosition - transform.position);
    }
    public override void StopAttack()
    {
        //stops damage immediately when the rush ends or gets interrupted.
        rushHitbox.EndAttack();

        agent.updateRotation = true;
        needsReturnToPoint = true;
    }

    public override bool MoveIntoPosition()
    {
        if (needsReturnToPoint == true)
        {
            //start by treating point zero as the closest.
            targetPoint = 0;

            float closestDistance = Vector3.Distance(transform.position, points[0].position);

            //check whether another point is closer.
            for (int i = 1; i < points.Length; i++)
            {
                float distance = Vector3.Distance(transform.position, points[i].position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    targetPoint = i;
                }
            }

            agent.speed = relocationSpeed;
            agent.stoppingDistance = 0.2f;
            agent.isStopped = false;
            agent.SetDestination(points[targetPoint].position);

            relocating = true;
            needsReturnToPoint = false;

            return false;
        }
        if (relocating == false)
        {
            pauseTimeRemaining = pauseTimeRemaining - Time.deltaTime;

            if (pauseTimeRemaining <= 0f)
            {
                //half the time, prepare a player attack instead of relocating.
                if (Random.Range(0, 2) == 0)
                {
                    agent.isStopped = true;
                    return true;
                }
                //pick either the previous or next point.
                if (Random.Range(0, 2) == 0)
                {
                    targetPoint = currentPoint - 1;
                }
                else
                {
                    targetPoint = currentPoint + 1;
                }
                //wraps around the list, so north and west are still neighbors even though they're at opposite ends of the array.
                if (targetPoint < 0)
                {
                    targetPoint = points.Length - 1;
                }
                else if (targetPoint >= points.Length)
                {
                    targetPoint = 0;
                }

                agent.speed = relocationSpeed;
                agent.stoppingDistance = 0.2f;
                agent.isStopped = false;
                agent.SetDestination(points[targetPoint].position);

                relocating = true;
            }
        }
        else
        {
            //wait until the path is calculated before checking arrival.
            if (agent.pathPending == false && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                agent.isStopped = true;
                currentPoint = targetPoint;
                relocating = false;
                pauseTimeRemaining = pauseDuration;
            }
        }

        
        return false;
    }
}
