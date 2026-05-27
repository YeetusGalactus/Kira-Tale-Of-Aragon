using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    public int currentHealth;
    public int maxHealth;
    protected EntityVFX entityVFX;
    public int health { get { return currentHealth; } }


    public void Awake() {
        entityVFX = GetComponent<EntityVFX>();
    }

    public void Start() {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount) {
        if(currentHealth <= 0) {
            SceneManager.LoadScene("LoseScreen");
            //gameObject.SetActive(false);
        }

        if(amount < 0) {
            entityVFX.PlayOnDamageVFX();
        }
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
    }

    

}
