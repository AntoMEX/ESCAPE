using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class MeleeEnemy : AEnemy
{
    [SerializeField] float chaseSpeed;

    [Header("Ranges")]
    [SerializeField] float detectionRange;
    [SerializeField] float chaseRange;
    [SerializeField] float attackRange;
    [SerializeField] float lowHealthVal;

    private Coroutine attackCooldownRoutine;
    [SerializeField] AudioClip attackSound;
    private void Update()
    {
        if (!PlayerInDetectRange())
            Patrol();
        else if (IsLowHealth() || PlayerInChaseRange())
            Chase();
        else
            Stalk();

        UpdateAnimations();
    }
    bool IsLowHealth()
    {
        return healthComp.CURHP <= lowHealthVal;
    }
    bool PlayerInDetectRange()
    {
        return Vector3.Distance(player.position, transform.position) < detectionRange;
    }
    bool PlayerInChaseRange()
    {
        return Vector3.Distance(player.position, transform.position) < chaseRange;
    }
    public override void Patrol()
    {
        Debug.Log("Patrol");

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
    public override void Stalk()
    {
        Debug.Log("Stalking");

        LookTowards(player.position);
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
    public void Chase()
    {
        Debug.Log("Chasing");

        LookTowards(player.position);

        agent.SetDestination(player.position);
        agent.speed = chaseSpeed;
        if (Vector3.Distance(player.position, transform.position) < attackRange && !attacking)
            Attack();

    }
    public override void Attack()
    {
        if(!attacking) {
            Debug.Log("Attacking");
            //cosas de atacar
            Collider[] colls = Physics.OverlapSphere(transform.position, 1f);
            foreach (Collider coll in colls) {
                HealthComponent hpcomp = coll.gameObject.GetComponent<HealthComponent>();
                if (hpcomp != null && coll.gameObject.CompareTag("Player"))
                {
                    Debug.Log("Player hit");
                    hpcomp.RecibeDamage(30);
                    break;
                }
            }

            AudioManager.instance.PlaySound(attackSound);
            attacking = true;
            animator.SetBool("IsAttacking", attacking);
            attackCooldownRoutine = StartCoroutine(AttackDelayRoutine());
        }
    }
    public override void OnRecibeDamage()
    {
        AudioManager.instance.PlaySound(hurtSound);
    }
    public override void OnDeath()
    {
        alive = false;
        AudioManager.instance.PlaySound(deathSound);
        if (attackCooldownRoutine != null) 
            StopCoroutine(attackCooldownRoutine);
        Object.Destroy(this.gameObject);
    }
    public override void Flee() { }

    IEnumerator AttackDelayRoutine()
    {
        yield return new WaitForSeconds(attackDelay);
        attacking = false;
    }

    private void OnDrawGizmos()
    {
        if (debugActive)
        {
            //Detection
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            //Chase
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
            //Attack
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            Gizmos.color = Vector3.Distance(player.position, transform.position) < attackRange? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, player.position);

            //ATTACK COLL
            if (attacking)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, 1f);
            }
        }
    }
}
//Script original hecho por Diego Jiménez Cruzado, para el proyecto final de Inteligencia Artifical Avanzada