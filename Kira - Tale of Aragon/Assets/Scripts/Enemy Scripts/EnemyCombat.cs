using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    public int damage = 1;
    public Transform attackPoint;
    public float weaponRange;
    public float knockbackForce;
    public float stunTime;
    public LayerMask playerLayer;

    public void Attack() {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);

        if(hits.Length > 0) {
            hits[0].GetComponent<PlayerHealth>().ChangeHealth(-damage);
            hits[0].GetComponent<PlayerMovement>().Knockback(transform, knockbackForce, stunTime);
        }
    }

    private void OnDrawGizmos() {
        // Make sure attack point exists
        if (attackPoint == null)
            return;

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);

        // Attack point marker
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(attackPoint.position, 0.1f);

        // Optional: draw attack direction line
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, attackPoint.position);
    }
}
