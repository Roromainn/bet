using BetTracker.Core.Services;
using BetTracker.Core.Models;

namespace BetTracker.Tests.Services;

public class BetCalculationServiceTests
{
    private readonly IBetCalculationService _service;

    public BetCalculationServiceTests()
    {
        _service = new BetCalculationService();
    }

    [Theory]
    [InlineData(150, 50)]   // the free bet side is the worst case: 200 - 150
    [InlineData(100, 50)]   // the cover side is the worst case: 100 * 0.5
    [InlineData(0, 0)]      // no cover: nothing is guaranteed, nothing is lost
    public void CalculateFreeBetProfit_ReturnsWorstOutcome(int coverStake, int expected)
    {
        var profit = _service.CalculateFreeBetProfit(100m, 3.0m, coverStake, 1.5m);

        Assert.Equal(expected, profit);
    }

    [Fact]
    public void CalculateFreeBetProfit_WithNegativeOdds_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.CalculateFreeBetProfit(100m, -2.5m, 150m, 1.8m)
        );
    }

    [Theory]
    [InlineData(TypeOffre.FreeBet, ResultatMatch.Book1Gagne, 50)]
    [InlineData(TypeOffre.FreeBet, ResultatMatch.Book2Gagne, 75)]
    [InlineData(TypeOffre.FreeBet, ResultatMatch.Annule, 0)]
    [InlineData(TypeOffre.RemboursementFreeBet, ResultatMatch.Book1Gagne, 50)]
    [InlineData(TypeOffre.RemboursementFreeBet, ResultatMatch.Book2Gagne, -25)]
    public void CalculateActualEV_FollowsMatchResult(TypeOffre type, ResultatMatch result, int expected)
    {
        var calcul = new Calcul { Offre = new Offre { Type = type } };
        var execution = new Execution
        {
            MiseReelleBook1 = 100m,
            CoteReelleBook1 = 3.0m,
            MiseReelleBook2 = 150m,
            CoteReelleBook2 = 1.5m,
            ResultatMatch = result
        };

        Assert.Equal(expected, _service.CalculateActualEV(calcul, execution));
    }

    [Fact]
    public void CalculateMatchedBetProfit_WithValidInputs_ReturnsCorrectProfit()
    {
        // Arrange
        decimal stake1 = 100m;
        decimal odds1 = 2.0m;
        decimal stake2 = 100m;
        decimal odds2 = 2.0m;

        // Act
        var profit = _service.CalculateMatchedBetProfit(stake1, odds1, stake2, odds2);

        // Assert
        // Min return = 100 * 2.0 = 200
        // Total stakes = 100 + 100 = 200
        // Profit = 200 - 200 = 0
        Assert.Equal(0m, profit);
    }

    [Fact]
    public void CalculateMatchedBetProfit_WithNegativeStake_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _service.CalculateMatchedBetProfit(-100m, 2.0m, 100m, 2.0m)
        );
    }

    [Fact]
    public void CalculateCoverageLoss_WithImbalancedOdds_ReturnsLoss()
    {
        // Arrange
        decimal stake1 = 100m;
        decimal odds1 = 3.0m;
        decimal stake2 = 100m;
        decimal odds2 = 1.5m;

        // Act
        var loss = _service.CalculateCoverageLoss(stake1, odds1, stake2, odds2);

        // Assert
        // Outcome1 = 100 * 3.0 = 300
        // Outcome2 = 100 * 1.5 = 150
        // Min = 150
        // Total stakes = 200
        // Loss = 200 - 150 = 50
        Assert.Equal(50m, loss);
    }

    [Fact]
    public void CalculateCoverageLoss_WithPerfectCoverage_ReturnsZero()
    {
        // Arrange
        decimal stake1 = 100m;
        decimal odds1 = 2.0m;
        decimal stake2 = 100m;
        decimal odds2 = 2.0m;

        // Act
        var loss = _service.CalculateCoverageLoss(stake1, odds1, stake2, odds2);

        // Assert
        Assert.Equal(0m, loss);
    }

    [Fact]
    public void CalculateCoverageLoss_WithNegativeOdds_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _service.CalculateCoverageLoss(100m, -2.0m, 100m, 2.0m)
        );
    }
}
