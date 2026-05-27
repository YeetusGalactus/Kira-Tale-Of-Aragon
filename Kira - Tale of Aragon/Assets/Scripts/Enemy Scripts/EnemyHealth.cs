using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    protected EntityVFX entityVFX;

    private void Awake() {
        entityVFX = GetComponent<EntityVFX>();
    }
    private void Start() {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount) {
        if(amount < 0) {
            entityVFX.PlayOnDamageVFX();
        }

        currentHealth += amount;

        if(currentHealth > maxHealth) {
            currentHealth = maxHealth;
        }
        else if (currentHealth <= 0) {
            if(name == "Boss") {
                SceneManager.LoadScene("WinScreen");
            }
            Destroy(gameObject);
        }
    }
}
