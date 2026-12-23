using UnityEngine;

public class Rock : MonoBehaviour
{
    public float health = 10f;
    public OreKind oreKind;

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log("Health: " + health);

        if (health <= 0)
        {
            int count = Random.Range(1, 4);
            Inventory.Instance.AddOre(oreKind, count);
            Destroy(gameObject);
        }
    }
}