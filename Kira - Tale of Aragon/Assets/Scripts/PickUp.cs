using System;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    [Tooltip("the key image that is a child of this parent should be linked here.")]
    [SerializeField] GameObject keyDialog;
    [SerializeField] Transform player;

    [SerializeField] KeyCode pickupKey = KeyCode.E;

    [SerializeField] float minKeyTriggerDistance = 5.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyDialog.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        if(Vector3.Distance(player.position, transform.position) <= minKeyTriggerDistance)
        {
            keyDialog.gameObject.SetActive(true);
            print("in here!!");
            //if user clicks E key, then pickup item and put in inventory.
        }
        else
        {
            keyDialog.gameObject.SetActive(false);
        }
    }

    [ExecuteAlways]
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, minKeyTriggerDistance);
    }
}

