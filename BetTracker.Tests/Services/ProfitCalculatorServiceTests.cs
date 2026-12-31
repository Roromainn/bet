using BetTracker.Core.Services;

namespace BetTracker.Tests.Services;

public class ProfitCalculatorServiceTests
{
    [Fact]
    public void CalculateNetProfit_ValidInputs_ReturnsCorrectValue()
    {
        // Arrange
        var service = new ProfitCalculatorService();
        decimal backStake = 100m;
        decimal backOdds = 2.5m;
        decimal layStake = 150m;
        decimal layOdds = 1.8m;

        // Act
        var profit = service.CalculateNetProfit(backStake, backOdds, layStake, layOdds);

        // Assert
        // returns: 100 * 2.5 = 250, 150 * 1.8 = 270, total staked = 250
        // worst case = 250 - 250 = 0
        Assert.Equal(0m, profit);
    }

    [Fact]
    public void CalculateNetProfit_ZeroBackStake_LosesTheOtherStake()
    {
        // Arrange
        var service = new ProfitCalculatorService();
        decimal backStake = 0m;
        decimal backOdds = 2.5m;
        decimal layStake = 100m;
        decimal layOdds = 1.5m;

        // Act
        var profit = service.CalculateNetProfit(backStake, backOdds, layStake, layOdds);

        // Assert
        // worst case: the empty bet wins, the 100 staked is lost
        Assert.Equal(-100m, profit);
    }

    [Fact]
    public void CalculateLiability_ValidInputs_ReturnsCorrectValue()
    {
        // Arrange
        var service = new ProfitCalculatorService();
        decimal layStake = 200m;
        decimal layOdds = 2.0m;

        // Act
        var liability = service.CalculateLiability(layStake, layOdds);

        // Assert
        // liability = 200 * (2.0 - 1) = 200
        Assert.Equal(200m, liability);
    }

    [Fact]
    public void CalculateLiability_Odds1_ReturnsZero()
    {
        // Arrange
        var service = new ProfitCalculatorService();
        decimal layStake = 100m;
        decimal layOdds = 1m;

        // Act
        var liability = service.CalculateLiability(layStake, layOdds);

        // Assert
        // liability = 100 * (1 - 1) = 0
        Assert.Equal(0m, liability);
    }
}
