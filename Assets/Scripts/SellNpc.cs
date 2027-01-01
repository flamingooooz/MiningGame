using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;

[System.Serializable]
public class SellRow
{
    public OreKind kind;
    public TMP_Text text;
    [HideInInspector] public int selected;
}

public class SellNpc : MonoBehaviour
{
    public SellRow[] rows;
    public GameObject menu;
    public Transform player, elevator, elevatorStop;
    public float talkRange = 3f, walkSpeed = 2f, liftHeight = 10f, liftSpeed = 3f;

    public static bool MenuOpen;
    private bool busy;
    public GameObject TalkText;

    private void Start() => menu.SetActive(false);

    private void Update()
    {
        bool near = Vector3.Distance(player.position, transform.position) < talkRange;

        if (!busy && near && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (menu.activeSelf) Close();
            else Open();
        }
        else if (menu.activeSelf && !near) Close();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TalkText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TalkText.SetActive(false);
        }
    }

    private void Open()
    {
        MenuOpen = true;
        foreach (SellRow row in rows) { row.selected = 0; Refresh(row); }
        menu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Close()
    {
        MenuOpen = false;
        menu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (MenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    //----------------------------------------------

    public void Plus(int i) => Change(i, 1);
    public void Minus(int i) => Change(i, -1);

    private void Change(int i, int step)
    {
        SellRow row = rows[i];
        int max = Inventory.Instance.GetSlot(row.kind).amount;
        row.selected = Mathf.Clamp(row.selected + step, 0, max);
        Refresh(row);
    }

    private void Refresh(SellRow row) => row.text.text = row.selected.ToString();

    public void Confirm()
    {
        Audiomanager.Instance.PlaySell();
        int total = 0;
        foreach (SellRow row in rows)
        {
            total += row.selected * Inventory.Instance.GetSlot(row.kind).price;
            Inventory.Instance.RemoveOre(row.kind, row.selected);
        }
        Close();
        if (total > 0) StartCoroutine(Deliver(total));
    }

    private IEnumerator Deliver(int total)
    {
        busy = true;
        Vector3 home = transform.position;
        Vector3 bottom = elevator.position;

        yield return Move(transform, elevatorStop.position, walkSpeed);
        yield return Move(elevator, bottom + Vector3.up * liftHeight, liftSpeed);
        yield return new WaitForSeconds(2f);
        yield return Move(elevator, bottom, liftSpeed);

        Inventory.Instance.AddMoney(total);
        yield return Move(transform, home, walkSpeed);
        busy = false;
    }

    private IEnumerator Move(Transform obj, Vector3 target, float speed)
    {
        while (obj.position != target)
        {
            obj.position = Vector3.MoveTowards(obj.position, target, speed * Time.deltaTime);
            yield return null;
        }
    }
}