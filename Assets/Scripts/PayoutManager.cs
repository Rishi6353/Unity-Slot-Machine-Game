/// <summary>
/// Knows the payout table and works out how much a spin pays.
/// It only does maths, so it can be tested without Unity.
/// </summary>
public class PayoutManager
{
    /// <summary>How many times the bet is paid when all three reels show this symbol.</summary>
    public int GetMultiplier(SlotSymbol symbol)
    {
        switch (symbol)
        {
            case SlotSymbol.Seven:    return 24;
            case SlotSymbol.Bar:      return 16;
            case SlotSymbol.Bell:     return 12;
            case SlotSymbol.Cherries: return 8;
            default:                  return 0;
        }
    }

    /// <summary>A spin wins only when all reels show the same symbol.</summary>
    public bool IsWin(SlotSymbol[] results)
    {
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != results[0]) return false;
        }
        return true;
    }

    /// <summary>Total amount paid back for this spin (0 for a loss).</summary>
    public int CalculatePayout(SlotSymbol[] results, int bet)
    {
        if (!IsWin(results)) return 0;
        return GetMultiplier(results[0]) * bet;
    }
}