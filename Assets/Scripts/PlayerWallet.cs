/// <summary>
/// Holds the player's balance and chosen bet, and checks the player can afford it.
/// </summary>
public class PlayerWallet
{
    private readonly int startingBalance;
    private readonly int[] betOptions; // must be listed smallest to largest
    private int betIndex;

    public int Balance { get; private set; }
    public int CurrentBet { get { return betOptions[betIndex]; } }
    public bool CanAffordBet { get { return Balance >= CurrentBet; } }
    public bool CanAffordAnyBet { get { return Balance >= betOptions[0]; } }

    public PlayerWallet(int startingBalance, int[] betOptions)
    {
        this.startingBalance = startingBalance;
        this.betOptions = betOptions;
        Reset();
    }

    /// <summary>Moves to the next bet amount, going back to the smallest after the largest.</summary>
    public void NextBet()
    {
        betIndex = (betIndex + 1) % betOptions.Length;
    }

    /// <summary>Takes the bet from the balance. Returns false if the player cannot afford it.</summary>
    public bool TryPlaceBet()
    {
        if (!CanAffordBet) return false;
        Balance -= CurrentBet;
        return true;
    }

    public void AddWinnings(int amount)
    {
        Balance += amount;
    }

    /// <summary>Gives the player the starting balance again.</summary>
    public void Reset()
    {
        Balance = startingBalance;
        betIndex = 0;
    }
}