using UnityEngine;

[System.Serializable]
public class PickaxeTier
{
    public GameObject model;
    public int price;
    public float damageMultiplier = 1f;
}

public class PickaxeUpgrade : MonoBehaviour
{
    public PickaxeTier[] tiers; 
    private int current;

    public float Multiplier => tiers[current].damageMultiplier;

    private void Start() => ShowCurrent();

    public void Upgrade()
    {
        int next = current + 1;
        if (next >= tiers.Length) return;
        if (!Inventory.Instance.TrySpend(tiers[next].price)) return;

        current = next;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        for (int i = 0; i < tiers.Length; i++)
        {
            tiers[i].model.SetActive(i == current);
        }
    }
}