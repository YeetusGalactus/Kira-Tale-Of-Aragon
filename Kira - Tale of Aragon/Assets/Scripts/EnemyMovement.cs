using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
    
{

    //Will be a list of empty game objects that act as patrol points
    public List<Transform> patrolPoints;
    [SerializeField] Transform player;

    [SerializeField] float visibility = 10.0f;
    [SerializeField] float minDistanceFromPlayer = 2.0f;

    [SerializeField] float attackExitBuffer = 0.5f;

    //Ignore the z axis
    private Vector3 initialPosition;
    [SerializeField] NavMeshAgent navigator;
    
    // "patrolling", "chasing", "attacking"
    [SerializeField] String enemyState = "patrolling"; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navigator = GetComponent<NavMeshAgent>();
        navigator.updateRotation = false;
        navigator.updateUpAxis = false;
        initialPosition = new Vector2(-9999, -9999);
    }

    // Update is called once per frame
    void Update()
    {
        navigator.SetDestination(player.position);
        
    }

    void performActionByState(String state)
    {
        if(state == "patrolling")
        {
            //patrol to different points
        }else if(state == "chasing" && player.position != initialPosition)
        {
            initialPosition = player.transform.position;
            navigator.SetDestination(initialPosition);
            
        }
    }

    void handleStateSwitches()
    {
        if(enemyState == "chasing" && Vector3.Distance(player.position, transform.position) <= minDistanceFromPlayer)
        {
            enemyState = "attacking";
        }else if(enemyState == "attacking" && Vector3.Distance(player.position, transform.position) >= minDistanceFromPlayer + attackExitBuffer)
        {
            enemyState = "chasing";
        }else if(enemyState == "patrolling" && Vector3.Distance(player.position, transform.position) <= visibility)
        {
            enemyState = "chasing";
        }
    }
}
