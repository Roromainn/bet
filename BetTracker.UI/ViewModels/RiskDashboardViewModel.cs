using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BetTracker.Core.Services;

namespace BetTracker.UI.ViewModels;

/// <summary>
/// ViewModel for the risk of a cash bet covered on the opposite outcome at a second bookmaker.
/// </summary>
public partial class RiskDashboardViewModel : ObservableObject
{
    private readonly IRiskAssessmentService _riskAssessmentService;
    private readonly IProfitCalculatorService _profitCalculatorService;

    // Input properties (observable, user-editable)
    [ObservableProperty]
    private decimal stake1 = 100m;

    [ObservableProperty]
    private decimal odds1 = 3.0m;

    [ObservableProperty]
    private decimal stake2 = 150m;

    [ObservableProperty]
    private decimal odds2 = 1.5m;

    // Output properties (read-only, calculated)
    [ObservableProperty]
    private decimal profitIfBet1Wins = 0m;

    [ObservableProperty]
    private decimal profitIfBet2Wins = 0m;

    [ObservableProperty]
    private decimal netProfit = 0m;

    [ObservableProperty]
    private decimal totalStaked = 0m;

    [ObservableProperty]
    private decimal worstCaseLoss = 0m;

    [ObservableProperty]
    private string riskLevelDisplay = "N/A";

    [ObservableProperty]
    private string? errorMessage;

    /// <summary>
    /// Constructor with dependency injection.
    /// </summary>
    public RiskDashboardViewModel(
        IRiskAssessmentService riskAssessmentService,
        IProfitCalculatorService profitCalculatorService)
    {
        _riskAssessmentService = riskAssessmentService ?? throw new ArgumentNullException(nameof(riskAssessmentService));
        _profitCalculatorService = profitCalculatorService ?? throw new ArgumentNullException(nameof(profitCalculatorService));
    }

    /// <summary>
    /// Computes both outcomes, the worst-case loss and the risk level.
    /// </summary>
    [RelayCommand]
    public void Assess()
    {
        ResetResults();
        ErrorMessage = null;

        if (Stake1 <= 0 || Stake2 <= 0 || Odds1 <= 1 || Odds2 <= 1)
        {
            ErrorMessage = "Stakes must be positive and odds greater than 1";
            return;
        }

        try
        {
            TotalStaked = Stake1 + Stake2;
            ProfitIfBet1Wins = Stake1 * Odds1 - TotalStaked;
            ProfitIfBet2Wins = Stake2 * Odds2 - TotalStaked;
            NetProfit = _profitCalculatorService.CalculateNetProfit(Stake1, Odds1, Stake2, Odds2);
            WorstCaseLoss = Math.Max(0m, -NetProfit);
            RiskLevelDisplay = _riskAssessmentService.AssessRisk(TotalStaked, WorstCaseLoss).ToString();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
    }

    /// <summary>
    /// Clears all values to defaults and resets error message.
    /// </summary>
    [RelayCommand]
    public void Clear()
    {
        Stake1 = 100m;
        Odds1 = 3.0m;
        Stake2 = 150m;
        Odds2 = 1.5m;

        ResetResults();
        ErrorMessage = null;
    }

    private void ResetResults()
    {
        ProfitIfBet1Wins = 0m;
        ProfitIfBet2Wins = 0m;
        NetProfit = 0m;
        TotalStaked = 0m;
        WorstCaseLoss = 0m;
        RiskLevelDisplay = "N/A";
    }
}
