using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [Tooltip("the key image that is a child of this parent should be linked here.")]
    [SerializeField] GameObject keyDialog;
    [SerializeField] Transform player;

    [SerializeField] PlayerHealth playerHealth;

    [SerializeField] int healAmount = 5;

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
           
            //if user clicks E key, then pickup item and put in inventory.
        }
        else
        {
            keyDialog.gameObject.SetActive(false);
        }
    }

    public void PickUpItem(InputAction.CallbackContext context) {

        if(context.performed){
            if(Vector3.Distance(player.position, transform.position) <= minKeyTriggerDistance)
            {
                playerHealth.ChangeHealth(healAmount);
                Destroy(this.gameObject);
            
                //if user clicks E key, then pickup item and put in inventory.
            }
        }
    }

    [ExecuteAlways]
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, minKeyTriggerDistance);
    }
}

