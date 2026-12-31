namespace BetTracker.Core.Services;

public class ProfitCalculatorService : IProfitCalculatorService
{
    public decimal CalculateNetProfit(decimal backStake, decimal backOdds, decimal layStake, decimal layOdds)
    {
        // Two bookmakers, opposite outcomes: only one of the two bets pays out.
        var worstReturn = Math.Min(backStake * backOdds, layStake * layOdds);
        return worstReturn - (backStake + layStake);
    }

    public decimal CalculateLiability(decimal layStake, decimal layOdds)
    {
        return layStake * (layOdds - 1);
    }
}
