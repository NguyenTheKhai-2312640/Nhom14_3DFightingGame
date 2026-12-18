using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    CHASE,
    ATTACK
}

public class EnemyController : MonoBehaviour
{
    [Header("Difficulty")]
    [HideInInspector] public float attackDamage = 10f;
    private CharacterAnimations enemyAnim;
    private NavMeshAgent navAgent;
    private Transform playerTarget;
    public float moveSpeed = 3.5f;
    public float attackDistance = 1f;
    public float chasePlayerAfterAttackDistance = 1f;
    private float waitBeforeAttackTime = 3f;
    private float attackTimer;
    private EnemyState enemyState;
    public GameObject attackPoint;

    private CharacterSoundFX soundFX;

    void Awake()
    {
        enemyAnim = GetComponent<CharacterAnimations>();
        navAgent = GetComponent<NavMeshAgent>();
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;
        soundFX = GetComponentInChildren<CharacterSoundFX>();
    }
    void Start()
    {
        enemyState = EnemyState.CHASE;
        attackTimer = waitBeforeAttackTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyState == EnemyState.CHASE)
        {
            ChasePlayer();
        }
        if (enemyState == EnemyState.ATTACK)
        {
            AttackPlayer();

        }
    }
    void ChasePlayer()
    {
        navAgent.SetDestination(playerTarget.position);
        navAgent.speed = moveSpeed;
        if (navAgent.velocity.sqrMagnitude == 0)
        {
            enemyAnim.Walk(false);
        }
        else
        {
            enemyAnim.Walk(true);
        }

        if (Vector3.Distance(transform.position, playerTarget.position) <= attackDistance)
        {
            enemyState = EnemyState.ATTACK;
        }
    }
    void AttackPlayer()
    {
        navAgent.velocity = Vector3.zero;
        navAgent.isStopped = true;
        enemyAnim.Walk(false);
        attackTimer += Time.deltaTime;
        if (attackTimer > waitBeforeAttackTime)
        {
            int randomAttack = Random.Range(0, 4);

            switch (randomAttack)
            {
                case 0:
                    enemyAnim.Attack_0();
                    soundFX.Attack_0();
                    break;

                case 1:
                    enemyAnim.Attack_1();
                    soundFX.Attack_1();
                    break;

                case 2:
                    enemyAnim.Attack_2();
                    soundFX.Attack_2();
                    break;

                case 3:
                    enemyAnim.Attack_3();
                    soundFX.Attack_3();
                    break;
            }
            attackTimer = 0f;
        } // if we can attack

        if (Vector3.Distance(transform.position, playerTarget.position) > attackDistance + chasePlayerAfterAttackDistance)
        {
            navAgent.isStopped = false;
            enemyState = EnemyState.CHASE;
        }
    }

    void Activate_AttackPoint()
    {
        attackPoint.SetActive(true);
    }
    void Deactivate_AttackPoint()
    {
        if (attackPoint.activeInHierarchy)
        {
            attackPoint.SetActive(false);
        }
    }

    public void SetAttackDamage(float damage)
    {
        attackDamage = damage;

        AttackDamage[] attackPoints =
            GetComponentsInChildren<AttackDamage>(true);

        foreach (AttackDamage point in attackPoints)
        {
            point.damage = attackDamage;
        }
    }
}
