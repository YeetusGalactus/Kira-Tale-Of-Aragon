using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float health = 20.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Damage(float damage)
    {
        this.health -= damage;
        if(this.health <= 0)
        {
            //play death sound and animation
        }
        else
        {
            //play hurt animation
        }
    }
}
