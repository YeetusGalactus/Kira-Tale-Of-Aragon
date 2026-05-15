using System.Collections;
using UnityEngine;

public class EnemyKnockback : MonoBehaviour
{
    private Rigidbody2D rb;
    EnemyMove enemyMove;


    private void Start() {
        rb = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<EnemyMove>();
    }

    public void Knockback(Transform playerTransform, float knockbackForce, float stunTime) {
        StartCoroutine(StunTimer(stunTime));
        Vector2 direction = (transform.position - playerTransform.position).normalized;

        rb.linearVelocity = direction * knockbackForce;
        Debug.Log("knockback applied");
    }

    IEnumerator StunTimer(float stunTime) {
        yield return new WaitForSeconds(stunTime);
        rb.linearVelocity = Vector2.zero;
        enemyMove.ChangeState(EnemyMove.EnemyState.Idle);
    }
}
