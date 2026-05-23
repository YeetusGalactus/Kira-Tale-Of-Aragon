using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    public int currentHealth;
    public int maxHealth;
    public int health { get { return currentHealth; } }



    public void Start() {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount) {
        if(currentHealth <= 0) {
            gameObject.SetActive(false);
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
    }

    

}
