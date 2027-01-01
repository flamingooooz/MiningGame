using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

[System.Serializable]
public class SlotSymbol
{
    public Sprite sprite;
    public int multiplier = 4;    // voittokerroin, kun tulee 3 samaa
    public int weight = 10;       // mitä isompi, sitä yleisempi
}

public class SlotMachine : MonoBehaviour
{
    [Header("Symbolit ja rullat")]
    public SlotSymbol[] symbols;
    public Image[] reels;         // 3 kuvaa, yksi per rulla

    [Header("UI")]
    public GameObject panel;
    public Button spinButton;
    public TMP_Text moneyText;
    public TMP_Text resultText;
    public Button betDownButton;
    public Button betUpButton;
    public Button doubleButton;
    public TMP_Text betText;
    public GameObject gambleText;

    [Header("Asetukset")]
    public int[] bets = { 10, 25, 50, 200, 500, 1000 };
    [Range(0f, 1f)] public float doubleChance = 0.48f;
    public float spinTime = 1f;
    public float stopDelay = 0.5f;
    public float speed = 1500f;
    public Transform player;
    public float useRange = 3f;

    int betIndex = 0;
    int lastWin = 0;
    bool playerNear;
    bool spinning;
    int bet => bets[betIndex];

    void Start()
    {
        spinButton.onClick.AddListener(Spin);
        betDownButton.onClick.AddListener(() => ChangeBet(-1));
        betUpButton.onClick.AddListener(() => ChangeBet(1));
        doubleButton.onClick.AddListener(DoubleOrNothing);
        doubleButton.interactable = false;
        ChangeBet(0);

        foreach (Image reel in reels)
            reel.sprite = RandomSprite();

        resultText.text = "";
        panel.SetActive(false);
    }

    void Update()
    {
        playerNear = Vector3.Distance(player.position, transform.position) < useRange;

        if (playerNear && !spinning && Keyboard.current.eKey.wasPressedThisFrame)
            SetOpen(!panel.activeSelf);
        else if (!playerNear && panel.activeSelf)
            SetOpen(false);

        // teksti näkyy, kun olet lähellä ja kone on kiinni
        gambleText.SetActive(playerNear && !panel.activeSelf);

        if (panel.activeSelf)
            UpdateMoney();
    }

    void LateUpdate()
    {
        if (panel.activeSelf)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void SetOpen(bool open)
    {
        panel.SetActive(open);
        SellNpc.MenuOpen = open; // estää lyömisen

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        // vanhaa voittoa ei voi tuplata myöhemmin
        if (!spinning)
        {
            lastWin = 0;
            doubleButton.interactable = false;
        }
    }

    void ChangeBet(int direction)
    {
        betIndex = Mathf.Clamp(betIndex + direction, 0, bets.Length - 1);
        betText.text = "Bet: " + bet;
    }

    void DoubleOrNothing()
    {
        if (lastWin <= 0) return;

        if (Random.value < doubleChance)
        {
            Inventory.Instance.AddMoney(lastWin);
            lastWin *= 2;
            resultText.text = "Doubled! Your win is now " + lastWin;
        }
        else
        {
            Inventory.Instance.TrySpend(lastWin);
            lastWin = 0;
            resultText.text = "You lost your win!";
            doubleButton.interactable = false;
        }
    }

    public void Spin()
    {
        if (spinning) return;

        if (!Inventory.Instance.TrySpend(bet))
        {
            resultText.text = "Not enough money!";
            return;
        }

        spinning = true;
        lastWin = 0;
        SetButtons(false);
        resultText.text = "";
        StartCoroutine(SpinAll());
    }

    IEnumerator SpinAll()
    {
        int[] result = new int[reels.Length];
        Coroutine[] spins = new Coroutine[reels.Length];

        for (int i = 0; i < reels.Length; i++)
        {
            result[i] = RandomIndex();
            spins[i] = StartCoroutine(SpinReel(reels[i], symbols[result[i]].sprite, spinTime + i * stopDelay));
        }

        foreach (Coroutine spin in spins)
            yield return spin;

        CheckWin(result);
        spinning = false;
        SetButtons(true);
        doubleButton.interactable = lastWin > 0;
    }

    IEnumerator SpinReel(Image reel, Sprite finalSprite, float duration)
    {
        RectTransform rt = reel.rectTransform;
        float height = rt.rect.height;
        Vector2 pos = rt.anchoredPosition;
        float startY = pos.y;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            pos.y -= speed * Time.deltaTime;

            if (pos.y <= startY - height)
            {
                pos.y = startY + height;
                reel.sprite = RandomSprite();
            }

            rt.anchoredPosition = pos;
            yield return null;
        }

        reel.sprite = finalSprite;
        pos.y = startY + height;

        while (pos.y > startY)
        {
            pos.y = Mathf.MoveTowards(pos.y, startY, speed * Time.deltaTime);
            rt.anchoredPosition = pos;
            yield return null;
        }
    }

    void CheckWin(int[] r)
    {
        int win = 0;

        if (r[0] == r[1] && r[1] == r[2])
            win = bet * symbols[r[0]].multiplier;
        else if (r[0] == r[1] || r[1] == r[2])
            win = bet * symbols[r[1]].multiplier / 2;

        if (win > 0) Inventory.Instance.AddMoney(win);

        lastWin = win;
        resultText.text = win > 0 ? "You won " + win + "!" : "No win";
    }

    Sprite RandomSprite()
    {
        return symbols[Random.Range(0, symbols.Length)].sprite;
    }

    int RandomIndex()
    {
        int total = 0;
        foreach (SlotSymbol s in symbols)
            total += s.weight;

        int roll = Random.Range(0, total);
        for (int i = 0; i < symbols.Length; i++)
        {
            roll -= symbols[i].weight;
            if (roll < 0) return i;
        }
        return symbols.Length - 1;
    }

    void SetButtons(bool on)
    {
        spinButton.interactable = on;
        betDownButton.interactable = on;
        betUpButton.interactable = on;
        doubleButton.interactable = on;
    }

    void UpdateMoney()
    {
        moneyText.text = "Money: " + Inventory.Instance.Money;
    }
}