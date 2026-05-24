using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Loot : MonoBehaviour
{
    public ItemSO itemSO;
    public SpriteRenderer sr;
    public Animator anim;
    public GameObject pickUpIcon;

    public bool canBePickedUp = true;
    public bool playerInRange = false;

    public int quantity;
    public static event Action<ItemSO, int> OnItemLooted;

    private void OnValidate() {
        if(itemSO == null) {
            return;
        }

        UpdateAppearance();
    }

    private void Update() {
        if(playerInRange && canBePickedUp) {
            if(Keyboard.current.eKey.wasPressedThisFrame) {
                anim.Play("LootPickup");
                OnItemLooted?.Invoke(itemSO, quantity);
                Destroy(gameObject, 0.5f);
                playerInRange = false;
            }
        } else {
            return;
        }
    }


    public void Initialize(ItemSO itemSO, int quantity) {
        this.itemSO = itemSO;
        this.quantity = quantity;
        canBePickedUp = false;
        pickUpIcon.SetActive(false);
        UpdateAppearance();
    }


    private void OnTriggerEnter2D(Collider2D collision) {
        
        if (collision.CompareTag("Player") && canBePickedUp == true) {
            playerInRange = true;
            //add a check for "if pressed E to pick up item"
            pickUpIcon.SetActive(true);
            
        }
    }

    private void UpdateAppearance() {
        sr.sprite = itemSO.icon;
        this.name = itemSO.itemName;
    }


    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player") ) {
            playerInRange = false;
            pickUpIcon.SetActive(false);
            canBePickedUp = true;
        }
    }
}
