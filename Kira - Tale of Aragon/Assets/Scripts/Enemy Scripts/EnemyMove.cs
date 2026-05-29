using Cinemachine.Utility;
using System;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class EnemyMove : MonoBehaviour
{
    public float attackRange = 2;
    public float speed;
    public float attackCooldown = 2;
    public float playerDetectRange = 5;
    public Transform detectionPoint;
    public Transform combatPoint;
    public LayerMask playerLayer;

    private float attackCooldownTimer;
    private int facingDirection = 1;
    private EnemyState enemyState;
    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    [SerializeField] NavMeshAgent navigator;
    private Vector3 initialPosition;
    public List<Transform> patrolPoints;
    public float patrolPointTolerance = 0.2f;
    private int currentPatrolPoint = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        navigator.updateRotation = false;
        navigator.updateUpAxis = false;
        initialPosition = new Vector2(-9999, -9999);
        ChangeState(EnemyState.Idle);
        navigator.updatePosition = true;
        navigator.speed = speed;
    }

    // Update is called once per frame
    void Update() {
        CheckForPlayer();
        if (attackCooldownTimer > 0) {
            attackCooldownTimer -= Time.deltaTime;
        }
        switch (enemyState) {
            case EnemyState.Patrolling:
                Patrol();
                break;

            case EnemyState.Chasing:
                Chase();
                break;

            case EnemyState.Attacking:
                // rb.linearVelocity = Vector2.zero;
                if (Vector2.Distance(combatPoint.position, player.position) > attackRange) {
                    ChangeState(EnemyState.Chasing);
                }
                navigator.ResetPath();
                break;

            case EnemyState.Idle:
                //navigator.ResetPath();
                //rb.linearVelocity = Vector2.zero;
                
                break;
        }
    }

    void Patrol() {
        if (patrolPoints.Count == 0) {
            // rb.linearVelocity = Vector2.zero;
            return;
        }

        Transform targetPoint = patrolPoints[currentPatrolPoint];

        Vector2 direction = (targetPoint.position - transform.position).normalized;

        // rb.linearVelocity = direction * speed;
        navigator.SetDestination(targetPoint.position);

        // Flip sprite
        if (direction.x > 0 && facingDirection == -1 ||
            direction.x < 0 && facingDirection == 1) {
            Flip();
        }

        // Reached patrol point
        if (Vector2.Distance(transform.position, targetPoint.position) < patrolPointTolerance) {
            currentPatrolPoint = (currentPatrolPoint + 1) % patrolPoints.Count;
        }
    }

    void Chase() {

        if (player.position.x > transform.position.x && facingDirection == -1 ||
                player.position.x < transform.position.x && facingDirection == 1) {
            Flip();
        }
        Vector2 direction = (player.position - transform.position).normalized;
        // rb.linearVelocity = direction * speed;
        navigator.SetDestination(player.position);
    }

    private void CheckForPlayer() {

        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, playerDetectRange, playerLayer);

        if (hits.Length > 0) {
            player = hits[0].transform;

            if (Vector2.Distance(combatPoint.position, player.position) < attackRange && attackCooldownTimer <= 0) {
                attackCooldownTimer = attackCooldown;
                ChangeState(EnemyState.Attacking);

            } else if (Vector2.Distance(combatPoint.position, player.position) > attackRange && enemyState != EnemyState.Attacking) {
                ChangeState(EnemyState.Chasing);
            }
        } else {
            player = null;

            navigator.ResetPath();
            rb.linearVelocity = Vector2.zero;

            if (patrolPoints.Count == 0) {
                ChangeState(EnemyState.Idle);
            } else {
                ChangeState(EnemyState.Patrolling);
            }

        }

    }

    void Flip() {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    public enum EnemyState
    {
        Idle,
        Patrolling,
        Chasing,
        Attacking
    }

    public void ChangeState(EnemyState newState) {

        //if (enemyState == newState) {
        //    return;
        //}
            

        if (enemyState == EnemyState.Idle) {
            anim.SetBool("isIdle", false);
        } else if (enemyState == EnemyState.Chasing) {
            anim.SetBool("isChasing", false);
        } else if (enemyState == EnemyState.Attacking) {
            anim.SetBool("isAttacking", false);
        } else if (enemyState == EnemyState.Patrolling) {
            anim.SetBool("isPatrolling", false);
        }


        enemyState = newState;

        if (enemyState == EnemyState.Idle) {
            anim.SetBool("isIdle", true);
        } else if (enemyState == EnemyState.Chasing) {
            anim.SetBool("isChasing", true);
        } else if (enemyState == EnemyState.Attacking) {
            anim.SetBool("isAttacking", true);
        } else if (enemyState == EnemyState.Patrolling) {
            anim.SetBool("isPatrolling", true);
        }
    }



    [ExecuteAlways]
    private void OnDrawGizmos() {
        // Detection range
        Gizmos.color = Color.blue;

        Vector3 detectPos = detectionPoint != null
            ? detectionPoint.position
            : transform.position;

        Gizmos.DrawWireSphere(detectPos, playerDetectRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(combatPoint.position, attackRange);

        // Detection point marker
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(detectPos, 0.1f);

        // Patrol points + path lines
        if (patrolPoints != null && patrolPoints.Count > 0) {
            Gizmos.color = Color.green;

            for (int i = 0; i < patrolPoints.Count; i++) {
                if (patrolPoints[i] == null)
                    continue;

                // Draw patrol point
                Gizmos.DrawSphere(patrolPoints[i].position, 0.15f);

                // Draw line to next patrol point
                Transform current = patrolPoints[i];
                Transform next = patrolPoints[(i + 1) % patrolPoints.Count];

                if (next != null) {
                    Gizmos.DrawLine(current.position, next.position);
                }
            }
        }

        // Draw current nav destination
        if (navigator != null && navigator.hasPath) {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, navigator.destination);
            Gizmos.DrawSphere(navigator.destination, 0.12f);
        }
    }
}