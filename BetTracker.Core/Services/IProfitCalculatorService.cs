namespace BetTracker.Core.Services;

public interface IProfitCalculatorService
{
    decimal CalculateNetProfit(decimal stake1, decimal odds1, decimal stake2, decimal odds2);
}
