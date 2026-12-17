using UnityEngine;

public class Rock : MonoBehaviour
{
    public float health = 10f;
    public PickaxeHit pickaxeHit;

    public void TakeDamage(float amount)
    {
        health = health - pickaxeHit.damage;
        Debug.Log("Health: " + health);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}