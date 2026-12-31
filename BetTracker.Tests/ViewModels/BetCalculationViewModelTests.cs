using System;
using Moq;
using Xunit;
using BetTracker.Core.Services;
using BetTracker.UI.ViewModels;

namespace BetTracker.Tests.ViewModels;

/// <summary>
/// Unit tests for CalculationViewModel using mocked IBetCalculationService.
/// Tests calculation logic and command execution.
/// </summary>
public class BetCalculationViewModelTests
{
    private readonly Mock<IBetCalculationService> _mockCalculationService;
    private readonly CalculationViewModel _viewModel;

    public BetCalculationViewModelTests()
    {
        _mockCalculationService = new Mock<IBetCalculationService>();
        _viewModel = new CalculationViewModel(_mockCalculationService.Object);
    }

    [Fact]
    public void CalculateFreeBetProfit_WithValidInputs_UpdatesFreeBetProfit()
    {
        // Arrange
        _viewModel.FreeBetAmount = 100m;
        _viewModel.FreeBetOdds = 3.0m;
        _viewModel.CoverStake = 150m;
        _viewModel.CoverOdds = 1.5m;

        decimal expectedProfit = 50m;
        _mockCalculationService
            .Setup(s => s.CalculateFreeBetProfit(100m, 3.0m, 150m, 1.5m))
            .Returns(expectedProfit);

        // Act
        _viewModel.CalculateFreeBetProfitCommand.Execute(null);

        // Assert
        Assert.Equal(expectedProfit, _viewModel.FreeBetProfit);
        Assert.Null(_viewModel.ErrorMessage);
        _mockCalculationService.Verify(s => s.CalculateFreeBetProfit(100m, 3.0m, 150m, 1.5m), Times.Once);
    }

    [Fact]
    public void CalculateFreeBetProfit_WithInvalidInputs_SetsErrorMessage()
    {
        // Arrange
        _viewModel.FreeBetOdds = -1m; // Invalid: negative odds

        _mockCalculationService
            .Setup(s => s.CalculateFreeBetProfit(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>()))
            .Throws(new ArgumentException("Odds must be positive"));

        // Act
        _viewModel.CalculateFreeBetProfitCommand.Execute(null);

        // Assert
        Assert.NotNull(_viewModel.ErrorMessage);
        Assert.Contains("positive number", _viewModel.ErrorMessage);
    }

    [Fact]
    public void CalculateMatchedBetProfit_WithValidInputs_UpdatesProfit()
    {
        // Arrange
        _viewModel.Stake1 = 100m;
        _viewModel.Odds1 = 2.0m;
        _viewModel.Stake2 = 100m;
        _viewModel.Odds2 = 2.0m;

        decimal expectedProfit = 0m;
        _mockCalculationService
            .Setup(s => s.CalculateMatchedBetProfit(100m, 2.0m, 100m, 2.0m))
            .Returns(expectedProfit);

        // Act
        _viewModel.CalculateMatchedBetProfitCommand.Execute(null);

        // Assert
        Assert.Equal(expectedProfit, _viewModel.MatchedBetProfit);
        Assert.Null(_viewModel.ErrorMessage);
    }

    [Fact]
    public void CalculateCoverageLoss_WithValidInputs_UpdatesLoss()
    {
        // Arrange
        _viewModel.CoverageStake1 = 100m;
        _viewModel.CoverageOdds1 = 3.0m;
        _viewModel.CoverageStake2 = 100m;
        _viewModel.CoverageOdds2 = 1.5m;

        decimal expectedLoss = 50m;
        _mockCalculationService
            .Setup(s => s.CalculateCoverageLoss(100m, 3.0m, 100m, 1.5m))
            .Returns(expectedLoss);

        // Act
        _viewModel.CalculateCoverageLossCommand.Execute(null);

        // Assert
        Assert.Equal(expectedLoss, _viewModel.CoverageLoss);
        Assert.Null(_viewModel.ErrorMessage);
    }

    [Fact]
    public void ResetForm_ResetsAllProperties()
    {
        // Arrange
        _viewModel.FreeBetAmount = 200m;
        _viewModel.FreeBetProfit = -50m;
        _viewModel.ErrorMessage = "Some error";

        // Act
        _viewModel.ResetFormCommand.Execute(null);

        // Assert
        Assert.Equal(100m, _viewModel.FreeBetAmount);
        Assert.Equal(3.0m, _viewModel.FreeBetOdds);
        Assert.Equal(0m, _viewModel.FreeBetProfit);
        Assert.Null(_viewModel.ErrorMessage);
    }
}
