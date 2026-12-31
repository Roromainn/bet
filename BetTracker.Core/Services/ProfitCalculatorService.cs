namespace BetTracker.Core.Services;

public class ProfitCalculatorService : IProfitCalculatorService
{
    /// <summary>
    /// Guaranteed net profit of two cash bets on opposite outcomes: only one pays out.
    /// </summary>
    public decimal CalculateNetProfit(decimal stake1, decimal odds1, decimal stake2, decimal odds2)
    {
        return Math.Min(stake1 * odds1, stake2 * odds2) - (stake1 + stake2);
    }
}
