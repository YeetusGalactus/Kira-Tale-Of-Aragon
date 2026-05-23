using System.Collections;
using UnityEngine;

public class UseItem : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;

    public void ApplyItemEffects(ItemSO itemSO) {
        if(itemSO.currentHealth > 0) {
            playerHealth.ChangeHealth(itemSO.currentHealth);
        }

        if(itemSO.speed > 0) {
            playerMovement.moveSpeed += itemSO.speed;
        }

        if(itemSO.damage > 0) {
            playerCombat.damage += itemSO.damage;
        }

        if(itemSO.duration > 0) {
            StartCoroutine(EffectTimer(itemSO, itemSO.duration));
        } 
    }

    private IEnumerator EffectTimer(ItemSO itemSO, float duration) {
        yield return new WaitForSeconds(duration);

        if (itemSO.speed > 0) {
            playerMovement.moveSpeed -= itemSO.speed;
        }

        if (itemSO.damage > 0) {
            playerCombat.damage -= itemSO.damage;
        }
    }
}
