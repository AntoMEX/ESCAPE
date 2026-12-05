using UnityEngine;
using System.Collections;

public class RangedEnemy : AFuzzyEnemy
{
    public float AttackRange;
    [SerializeField] protected Gun myGun;
    public float badAquracymultiplyer = 5f;
    bool tryingToAttack = false;
    protected override void Start()
    {
        base.Start();
        alive = true;
        myGun.OnGrabbed();
        myGun.GetComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.Discrete;
        myGun.GetComponent<Rigidbody>().isKinematic = true;
        myGun.GetComponent<Rigidbody>().useGravity = false;
        StartCoroutine(BehaviourEvaluationRoutine());
    }

    private void Update()
    {
        if (tryingToAttack)
        {
            if (elapsedAttack == 0)
            {
                attacking = false;
                animator.SetBool("IsAttacking", attacking);
            }
            elapsedAttack += Time.deltaTime;
            LookTowards(player.position);
            if (elapsedAttack >= attackDelay)
            {
                attackDelay = Random.Range(1f, 2.5f);
                elapsedAttack = 0f;
                attacking = true;
                animator.SetBool("IsAttacking", attacking);
                Debug.Log("intento atacar");
                Attack();
            }
        }
    }

    // Update is called once per frame
    void EvaluateBehaviour()
    {
        float distToPlayer = Vector3.Distance(player.position, transform.position);

        float ruleStalkStrong = AND(HighHealth(healthComp.CURHP), CloseToPlayer(distToPlayer));
        float ruleStalkkMedium = AND(MediumHealth(healthComp.CURHP), CloseToPlayer(distToPlayer));
        float ruleFlee = AND(LowHealth(healthComp.CURHP), CloseToPlayer(distToPlayer));
        float rulePatrol = AND(HighHealth(healthComp.CURHP), FarToPlayer(distToPlayer));

        float stalk = (ruleStalkStrong * 1f) + (ruleStalkkMedium * 0.6f);
        float flee = ruleFlee * 0.7f;
        float patrol = rulePatrol * 1f;

        if (stalk > flee && stalk > patrol) Stalk();
        else if (flee > patrol) Flee();
        else Patrol();

        UpdateAnimations();
    }
    public override void Stalk()
    {
        LookTowards(player.position);
        tryingToAttack = true;

        if (goal == null)
        {
            goal = tacticBehaviour.GetBestPoint(EnemyState.Stalking);
            agent.SetDestination(goal.myTransform.position);
            agent.speed = normalSpeed;

        }
        if (goal != null)
        {
            if (!agent.pathPending && agent.remainingDistance < 1.5f)
            {
                pointsBoard.UnBannPoint(goal);
                goal = null;
            }
        }
    }
    public override void Flee()
    {
        tryingToAttack = false;
        if (goal == null)
        {
            goal = tacticBehaviour.GetBestPoint(EnemyState.Fleeing);
            agent.SetDestination(goal.myTransform.position);
            agent.speed = normalSpeed;
        }
        if (goal != null)
        {
            if (!agent.pathPending && agent.remainingDistance < 1.5f)
            {
                pointsBoard.UnBannPoint(goal);
                goal = null;
            }
        }
    }
    override public void Attack()
    {
        myGun.Shoot();
    }
    override public void Patrol()
    {
        tryingToAttack = false;
        if (goal == null)
        {
            goal = pointsBoard.ProvideRandomPoint();
            agent.SetDestination(goal.myTransform.position);
            agent.speed = patrolSpeed;
        }
        if (goal != null)
        {
            if (!agent.pathPending && agent.remainingDistance < 1.5f)
            {
                pointsBoard.UnBannPoint(goal);
                goal = null;
            }
        }
    }
    public override void OnRecibeDamage()
    {
        AudioManager.instance.PlaySound(hurtSound);
        EvaluateBehaviour();
    }
    public override void OnDeath()
    {
        alive = false;
        AudioManager.instance.PlaySound(deathSound);
        StopAllCoroutines();
        myGun.transform.SetParent(null);
        myGun.GetComponent<Rigidbody>().useGravity = true;
        myGun.GetComponent<Rigidbody>().isKinematic = false;
        myGun.GetComponent<Rigidbody>().detectCollisions = true;
        myGun.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;
        myGun.OnReleased();
        myGun = null;
        Object.Destroy(this.gameObject);
    }

    IEnumerator BehaviourEvaluationRoutine()
    {
        while (alive)
        {
            EvaluateBehaviour();
            float randDelay = 3f + Random.Range(0f, 2f); //de 3 a 5 segundos
            yield return new WaitForSeconds(randDelay);
        }
    }

    private void OnDrawGizmos()
    {
        if (debugActive)
        {
            //Detection
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 10f);
        }
    }
}
//Script original hecho por Diego Jiménez Cruzado, para el proyecto final de Inteligencia Artifical Avanzada