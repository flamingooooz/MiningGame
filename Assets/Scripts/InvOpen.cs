using UnityEngine;
using UnityEngine.InputSystem;

public class InvOpen : MonoBehaviour
{
    public GameObject Inventory;
    private bool invOpen;

    void Start()
    {
        Inventory.SetActive(false); 
    }

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            invOpen = !invOpen;
            Inventory.SetActive(invOpen);
        }
    }
}