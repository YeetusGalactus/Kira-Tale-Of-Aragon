using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{

    public Transform attackPoint;
    public float weaponRange = 0.2f;
    public float knockbackForce = 10;
    public float stunTime = 1;
    public LayerMask enemyLayer;
    public int damage = 1;

    public Animator anim;
    public float cooldown;
    private float timer;

    private void Update() {
        
        if(timer > 0) {
            timer -= Time.deltaTime;
        }
    }

    public void Attack(InputAction.CallbackContext context) {

        if(context.performed) {
            if (GameManager.Instance.DialogueManager.isDialogueActive) {
                return;
            }

            if (timer <= 0) {
                float lookX = anim.GetFloat("LastInputX");
                float lookY = anim.GetFloat("LastInputY");

                anim.SetFloat("lookX", lookX);
                anim.SetFloat("lookY", lookY);

                anim.SetTrigger("Attack");
                
                timer = cooldown;
            }
        }
    }

    public void DealDamage() {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, enemyLayer);

        if (enemies.Length > 0) {
            enemies[0].GetComponent<EnemyHealth>().ChangeHealth(-damage);
            enemies[0].GetComponent<EnemyKnockback>().Knockback(transform, knockbackForce, stunTime);
        }
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
