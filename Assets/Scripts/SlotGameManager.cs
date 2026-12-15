using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runs the game: takes the bet, spins the reels, pays winnings and updates the UI.
/// </summary>
public class SlotGameManager : MonoBehaviour
{
    [Header("Reels (left to right)")]
    [SerializeField] private SlotReel[] reels;

    [Header("Controls")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button betButton;

    [Header("UI")]
    [SerializeField] private SlotUIManager ui;

    [Header("Lever")]
    [SerializeField] private SpriteRenderer lever;
    [SerializeField] private Sprite leverUp;
    [SerializeField] private Sprite leverDown;

    [Header("Money")]
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private int[] betOptions = { 10, 50, 100 }; // smallest first

    [Header("Timing (seconds)")]
    [SerializeField] private float firstReelTime = 1.5f;
    [SerializeField] private float delayBetweenStops = 0.5f;
    [SerializeField] private float leverHoldTime = 0.3f;

    private PlayerWallet wallet;
    private PayoutManager payouts;
    private bool isSpinning;

    private void Awake()
    {
        wallet = new PlayerWallet(startingBalance, betOptions);
        payouts = new PayoutManager();

        spinButton.onClick.AddListener(Spin);
        betButton.onClick.AddListener(ChangeBet);
    }

    private void Start()
    {
        RefreshUI();
        ui.SetWin(0);
        ui.SetMessage("Press SPIN to play!");
    }

    /// <summary>Cycles the bet 10 / 50 / 100. Not allowed during a spin.</summary>
    public void ChangeBet()
    {
        if (isSpinning) return;
        wallet.NextBet();
        RefreshUI();
    }

    /// <summary>Starts a round. Ignored while a round is already running.</summary>
    public void Spin()
    {
        if (isSpinning) return;

        // Player ran out of money: start again with the starting balance.
        if (!wallet.CanAffordAnyBet)
        {
            wallet.Reset();
            RefreshUI();
            ui.SetWin(0);
            ui.SetMessage("Balance reset. Good luck!");
            return;
        }

        // Insufficient balance for the chosen bet.
        if (!wallet.TryPlaceBet())
        {
            ui.SetMessage("Not enough balance. Lower your bet!");
            return;
        }

        StartCoroutine(PlayRound(wallet.CurrentBet));
    }

    private IEnumerator PlayRound(int bet)
    {
        isSpinning = true;
        spinButton.interactable = false;
        betButton.interactable = false;

        RefreshUI();
        ui.SetWin(0);
        ui.SetMessage("Spinning...");

        // The results are decided before the animation starts.
        // Each reel is picked independently, with an equal chance for every symbol.
        int symbolCount = System.Enum.GetValues(typeof(SlotSymbol)).Length;
        SlotSymbol[] results = new SlotSymbol[reels.Length];
        for (int i = 0; i < results.Length; i++)
        {
            results[i] = (SlotSymbol)Random.Range(0, symbolCount);
        }
        
        lever.sprite = leverDown;

        // Start all reels together; each one spins a little longer than the last.
        Coroutine[] spins = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            float duration = firstReelTime + i * delayBetweenStops;
            spins[i] = StartCoroutine(reels[i].Spin(results[i], duration, 3 + i));
        }

        yield return new WaitForSeconds(leverHoldTime);
        lever.sprite = leverUp;

        // Wait until every reel has stopped.
        foreach (Coroutine spin in spins)
        {
            yield return spin;
        }

        // Work out the result once the reels have stopped.
        int payout = payouts.CalculatePayout(results, bet);
        wallet.AddWinnings(payout);

        Debug.Log("Result: " + string.Join(" | ", results) + "  Bet: " + bet + "  Payout: " + payout);

        RefreshUI();
        ui.SetWin(payout);

        if (payout > 0)
            ui.SetMessage("WIN! Three " + results[0] + " pay " + payout + "!");
        else if (!wallet.CanAffordAnyBet)
            ui.SetMessage("Out of credits! Press SPIN to restart.");
        else
            ui.SetMessage("No win. Try again!");

        spinButton.interactable = true;
        betButton.interactable = true;
        isSpinning = false;
    }

    private void RefreshUI()
    {
        ui.SetBalance(wallet.Balance);
        ui.SetBet(wallet.CurrentBet);
    }
}