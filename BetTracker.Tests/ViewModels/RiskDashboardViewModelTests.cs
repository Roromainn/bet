using System;
using Moq;
using Xunit;
using BetTracker.Core.Models;
using BetTracker.Core.Services;
using BetTracker.UI.ViewModels;

namespace BetTracker.Tests.ViewModels;

/// <summary>
/// Unit tests for RiskDashboardViewModel using mocked services.
/// Tests risk assessment calculations, outcomes, worst-case loss and risk level.
/// </summary>
public class RiskDashboardViewModelTests
{
    private readonly Mock<IRiskAssessmentService> _mockRiskService;
    private readonly Mock<IProfitCalculatorService> _mockProfitService;
    private readonly RiskDashboardViewModel _viewModel;

    public RiskDashboardViewModelTests()
    {
        _mockRiskService = new Mock<IRiskAssessmentService>();
        _mockProfitService = new Mock<IProfitCalculatorService>();
        _viewModel = new RiskDashboardViewModel(_mockRiskService.Object, _mockProfitService.Object);
    }

    [Fact]
    public void Constructor_NullRiskService_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new RiskDashboardViewModel(null!, _mockProfitService.Object));
    }

    [Fact]
    public void Constructor_NullProfitService_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new RiskDashboardViewModel(_mockRiskService.Object, null!));
    }

    [Fact]
    public void Assess_WithRealServices_ShowsBothOutcomesAndRisk()
    {
        var viewModel = new RiskDashboardViewModel(new RiskAssessmentService(), new ProfitCalculatorService());

        viewModel.AssessCommand.Execute(null); // defaults: 100 at 3.0, 150 at 1.5

        Assert.Equal(50m, viewModel.ProfitIfBet1Wins);
        Assert.Equal(-25m, viewModel.ProfitIfBet2Wins);
        Assert.Equal(-25m, viewModel.NetProfit);
        Assert.Equal(250m, viewModel.TotalStaked);
        Assert.Equal(25m, viewModel.WorstCaseLoss);
        Assert.Equal("Medium", viewModel.RiskLevelDisplay);
    }

    [Fact]
    public void Assess_WithInvalidInput_ShowsErrorAndClearsResults()
    {
        var viewModel = new RiskDashboardViewModel(new RiskAssessmentService(), new ProfitCalculatorService());
        viewModel.AssessCommand.Execute(null);
        viewModel.Stake2 = 0m;

        viewModel.AssessCommand.Execute(null);

        Assert.NotNull(viewModel.ErrorMessage);
        Assert.Equal("N/A", viewModel.RiskLevelDisplay);
        Assert.Equal(0m, viewModel.WorstCaseLoss);
    }
}
