using BetTracker.Core.Models;

namespace BetTracker.Core.Services;

/// <summary>
/// Implementation of bet calculation service for EV and profit calculations.
/// </summary>
public class BetCalculationService : IBetCalculationService
{
    /// <summary>
    /// Guaranteed net profit of a free bet covered by a cash bet on the opposite
    /// outcome at another bookmaker. The free bet stake is not paid back.
    /// Free bet wins: freeBet * (freeBetOdds - 1) - coverStake
    /// Cover wins:    coverStake * (coverOdds - 1)
    /// </summary>
    public decimal CalculateFreeBetProfit(decimal freeBetAmount, decimal freeBetOdds, decimal coverStake, decimal coverOdds)
    {
        if (freeBetOdds <= 0 || coverOdds <= 0)
        {
            throw new ArgumentException("Odds must be greater than 0");
        }

        if (freeBetAmount < 0 || coverStake < 0)
        {
            throw new ArgumentException("Stakes cannot be negative");
        }

        var ifFreeBetWins = freeBetAmount * (freeBetOdds - 1) - coverStake;
        var ifCoverWins = coverStake * (coverOdds - 1);

        return Math.Min(ifFreeBetWins, ifCoverWins);
    }

    /// <summary>
    /// Calculate profit for matched bets.
    /// When both bets hit, the profit is guaranteed if properly matched.
    /// Formula: Profit = (stake1 * odds1) - stake1 + (stake2 * odds2) - stake2
    /// Simplified: Profit = stake1 * (odds1 - 1) + stake2 * (odds2 - 1) - total_stakes
    /// </summary>
    public decimal CalculateMatchedBetProfit(decimal stake1, decimal odds1, decimal stake2, decimal odds2)
    {
        if (odds1 <= 0 || odds2 <= 0)
        {
            throw new ArgumentException("Odds must be greater than 0");
        }

        if (stake1 < 0 || stake2 < 0)
        {
            throw new ArgumentException("Stakes cannot be negative");
        }

        // In a perfectly matched bet scenario:
        // One bet wins and covers the other
        var totalStakes = stake1 + stake2;
        var returns1 = stake1 * odds1;
        var returns2 = stake2 * odds2;

        // Expected profit if one scenario hits
        // This assumes the back bet wins and the lay bet loses (most conservative)
        var profit = Math.Min(returns1, returns2) - totalStakes;

        return profit;
    }

    /// <summary>
    /// Realised net profit, from the executed stakes and odds and the match result.
    /// </summary>
    public decimal CalculateActualEV(Calcul calcul, Execution execution)
    {
        if (calcul == null || execution == null)
        {
            throw new ArgumentNullException("Calcul and Execution cannot be null");
        }

        var isFreeBet = calcul.Offre?.Type == TypeOffre.FreeBet;
        var stake1 = execution.MiseReelleBook1;
        var stake2 = execution.MiseReelleBook2;
        var cashStakes = (isFreeBet ? 0 : stake1) + stake2;

        return execution.ResultatMatch switch
        {
            // A free bet pays the winnings only, a cash bet pays stake and winnings.
            ResultatMatch.Book1Gagne => stake1 * (execution.CoteReelleBook1 - (isFreeBet ? 1 : 0)) - cashStakes,
            ResultatMatch.Book2Gagne => stake2 * execution.CoteReelleBook2 - cashStakes,
            _ => 0m // Cancelled: every stake is returned
        };
    }

    /// <summary>
    /// Calculate coverage loss (perte de couverture) for a bet.
    /// This is the amount lost when the coverage isn't perfect.
    /// </summary>
    public decimal CalculateCoverageLoss(decimal stake1, decimal odds1, decimal stake2, decimal odds2)
    {
        if (odds1 <= 0 || odds2 <= 0)
        {
            throw new ArgumentException("Odds must be greater than 0");
        }

        if (stake1 < 0 || stake2 < 0)
        {
            throw new ArgumentException("Stakes cannot be negative");
        }

        // Coverage loss is the gap between what you get from one outcome
        // and what you lose in the other
        var outcome1 = stake1 * odds1;      // Return if bet 1 wins
        var outcome2 = stake2 * odds2;      // Return if bet 2 wins
        var totalStakes = stake1 + stake2;

        // The loss is the difference between stakes and minimum return
        var minOutcome = Math.Min(outcome1, outcome2);
        var loss = totalStakes - minOutcome;

        return loss > 0 ? loss : 0;
    }
}
