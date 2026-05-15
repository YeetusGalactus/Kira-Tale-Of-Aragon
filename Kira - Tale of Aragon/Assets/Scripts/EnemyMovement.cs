using System;
using System.Collections.Generic;
using NavMeshPlus.Extensions;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.AI;



public class EnemyMovement : MonoBehaviour
    
{
    //variables------------------------------------------------------------------------------------------
    //Will be a list of empty game objects that act as patrol points
    public List<Transform> patrolPoints;
    
    private int currentPatrolPoint = 0;
    [SerializeField] Transform player;

    [SerializeField] float visibility = 10.0f;
    [SerializeField] float minDistanceFromPlayer = 2.0f;

    [SerializeField] float attackExitBuffer = 0.5f;

    //Ignore the z axis
    private Vector3 initialPosition;
    [SerializeField] NavMeshAgent navigator;
    
    // "patrolling", "chasing", "attacking"
    [SerializeField] string enemyState = "patrolling";

    private int facingDirection = 1;
    private Animator anim;

    //variables------------------------------------------------------------------------------------------


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        navigator = GetComponent<NavMeshAgent>();
        navigator.updateRotation = false;
        navigator.updateUpAxis = false;
        initialPosition = new Vector2(-9999, -9999);

    }

    // Update is called once per frame
    void Update()
    {
        handleStateSwitches();
        performActionByState(enemyState);
        print(enemyState);
        
    }

    public void performActionByState(string state)
    {
        if(state == "patrolling")
        {
            patrolLocations(patrolPoints);
        }else if(state == "chasing" && player.position != initialPosition)
        {
            initialPosition = player.position;
            if(player.position.x > transform.position.x && facingDirection == -1 || player.position.x < transform.position.x && facingDirection == 1) {
                Flip();
            }
            navigator.SetDestination(initialPosition);
            
        }
    }

    public void patrolLocations(List<Transform> patrolPoints)
    {
        Transform currentPoint = patrolPoints[currentPatrolPoint];

        if(currentPoint.position != transform.position)
        {
            navigator.SetDestination(currentPoint.position);
        }
        else
        {
            currentPatrolPoint = (currentPatrolPoint + 1) % patrolPoints.Count;
        }
    }

    public void handleStateSwitches()
    {
        if(enemyState == "chasing" && Vector3.Distance(player.position, transform.position) <= minDistanceFromPlayer)
        {
            navigator.ResetPath();
            enemyState = "attacking";
        }else if(enemyState == "attacking" && Vector3.Distance(player.position, transform.position) >= minDistanceFromPlayer + attackExitBuffer)
        {
            enemyState = "chasing";
        }else if(enemyState == "patrolling" && Vector3.Distance(player.position, transform.position) <= visibility)
        {
            print("state changed from patrol to chasing");
            enemyState = "chasing";
        }
    }

    void Flip() {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }


    [ExecuteAlways]
    public void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        // Draws a wire sphere at the object's position
        Gizmos.DrawWireSphere(transform.position, visibility);

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, minDistanceFromPlayer);

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(transform.position, minDistanceFromPlayer + attackExitBuffer);
    }
}
