using UnityEngine;
using TMPro;

public class Rock : MonoBehaviour
{
    public float health = 10f;
    public OreKind oreKind;
    public TMP_Text oreText;

    private static TMP_Text popup; 

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log("Health: " + health);

        if (health <= 0)
        {
            Audiomanager.Instance.PlayDestroyed();
            int count = Random.Range(1, 4);
            Inventory.Instance.AddOre(oreKind, count);

            if (popup != null) Destroy(popup.gameObject); 
            popup = Instantiate(oreText, oreText.transform.parent);
            popup.text = "+" + count + " " + oreKind;
            popup.gameObject.SetActive(true);
            Destroy(popup.gameObject, 2f);

            Destroy(gameObject);
        }

        else
        {
            Audiomanager.Instance.PlayHit();
        }
    }
}