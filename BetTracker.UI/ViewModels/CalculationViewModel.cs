using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BetTracker.Core.Services;

namespace BetTracker.UI.ViewModels;

/// <summary>
/// ViewModel for bet calculation operations.
/// Provides synchronous calculation methods for free bets, matched bets, and coverage loss.
/// No async operations - all calculations are instant.
/// </summary>
public partial class CalculationViewModel : ObservableObject
{
    private readonly IBetCalculationService _calculationService;

    // Free bet properties
    [ObservableProperty]
    private decimal freeBetAmount = 100m;

    [ObservableProperty]
    private decimal freeBetOdds = 3.0m;

    [ObservableProperty]
    private decimal coverStake = 150m;

    [ObservableProperty]
    private decimal coverOdds = 1.5m;

    [ObservableProperty]
    private decimal freeBetProfit = 0m;

    // Matched Bet Profit properties
    [ObservableProperty]
    private decimal stake1 = 100m;

    [ObservableProperty]
    private decimal odds1 = 2.0m;

    [ObservableProperty]
    private decimal stake2 = 100m;

    [ObservableProperty]
    private decimal odds2 = 2.0m;

    [ObservableProperty]
    private decimal matchedBetProfit = 0m;

    // Coverage Loss properties
    [ObservableProperty]
    private decimal coverageStake1 = 100m;

    [ObservableProperty]
    private decimal coverageOdds1 = 3.0m;

    [ObservableProperty]
    private decimal coverageStake2 = 100m;

    [ObservableProperty]
    private decimal coverageOdds2 = 1.5m;

    [ObservableProperty]
    private decimal coverageLoss = 0m;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? freeBetAmountError;

    [ObservableProperty]
    private string? freeBetOddsError;

    [ObservableProperty]
    private string? coverStakeError;

    [ObservableProperty]
    private string? coverOddsError;

    [ObservableProperty]
    private string? stake1Error;

    [ObservableProperty]
    private string? odds1Error;

    [ObservableProperty]
    private string? stake2Error;

    [ObservableProperty]
    private string? odds2Error;

    [ObservableProperty]
    private string? coverageStake1Error;

    [ObservableProperty]
    private string? coverageOdds1Error;

    [ObservableProperty]
    private string? coverageStake2Error;

    [ObservableProperty]
    private string? coverageOdds2Error;

    /// <summary>
    /// Constructor with dependency injection.
    /// </summary>
    public CalculationViewModel(IBetCalculationService calculationService)
    {
        _calculationService = calculationService ?? throw new ArgumentNullException(nameof(calculationService));
    }

    /// <summary>
    /// Calculates the guaranteed profit of a covered free bet.
    /// Formula: min(amount * (odds - 1) - cover, cover * (coverOdds - 1))
    /// </summary>
    [RelayCommand]
    public void CalculateFreeBetProfit()
    {
        try
        {
            ErrorMessage = null;
            ValidateFreeBetFields();

            if (FreeBetAmountError != null || FreeBetOddsError != null || CoverStakeError != null || CoverOddsError != null)
            {
                ErrorMessage = FreeBetAmountError ?? FreeBetOddsError ?? CoverStakeError ?? CoverOddsError;
                return;
            }

            FreeBetProfit = _calculationService.CalculateFreeBetProfit(
                FreeBetAmount,
                FreeBetOdds,
                CoverStake,
                CoverOdds
            );
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = $"Calculation error: {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
    }

    /// <summary>
    /// Calculates the guaranteed profit for matched bets.
    /// </summary>
    [RelayCommand]
    public void CalculateMatchedBetProfit()
    {
        try
        {
            ErrorMessage = null;
            ValidateMatchedBetFields();

            if (Stake1Error != null || Odds1Error != null || Stake2Error != null || Odds2Error != null)
            {
                ErrorMessage = Stake1Error ?? Odds1Error ?? Stake2Error ?? Odds2Error;
                return;
            }

            MatchedBetProfit = _calculationService.CalculateMatchedBetProfit(
                Stake1,
                Odds1,
                Stake2,
                Odds2
            );
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = $"Calculation error: {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
    }

    /// <summary>
    /// Calculates the coverage loss due to imperfect matching.
    /// </summary>
    [RelayCommand]
    public void CalculateCoverageLoss()
    {
        try
        {
            ErrorMessage = null;
            ValidateCoverageFields();

            if (CoverageStake1Error != null || CoverageOdds1Error != null || CoverageStake2Error != null || CoverageOdds2Error != null)
            {
                ErrorMessage = CoverageStake1Error ?? CoverageOdds1Error ?? CoverageStake2Error ?? CoverageOdds2Error;
                return;
            }

            CoverageLoss = _calculationService.CalculateCoverageLoss(
                CoverageStake1,
                CoverageOdds1,
                CoverageStake2,
                CoverageOdds2
            );
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = $"Calculation error: {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
    }

    /// <summary>
    /// Clears all calculations and resets to default values.
    /// </summary>
    [RelayCommand]
    public void ResetForm()
    {
        FreeBetAmount = 100m;
        FreeBetOdds = 3.0m;
        CoverStake = 150m;
        CoverOdds = 1.5m;
        FreeBetProfit = 0m;

        Stake1 = 100m;
        Odds1 = 2.0m;
        Stake2 = 100m;
        Odds2 = 2.0m;
        MatchedBetProfit = 0m;

        CoverageStake1 = 100m;
        CoverageOdds1 = 3.0m;
        CoverageStake2 = 100m;
        CoverageOdds2 = 1.5m;
        CoverageLoss = 0m;

        ErrorMessage = null;
        ClearErrors();
    }

    /// <summary>
    /// Clears all validation error messages.
    /// </summary>
    private void ClearErrors()
    {
        FreeBetAmountError = null;
        FreeBetOddsError = null;
        CoverStakeError = null;
        CoverOddsError = null;
        Stake1Error = null;
        Odds1Error = null;
        Stake2Error = null;
        Odds2Error = null;
        CoverageStake1Error = null;
        CoverageOdds1Error = null;
        CoverageStake2Error = null;
        CoverageOdds2Error = null;
    }

    /// <summary>
    /// Validates free bet calculation fields.
    /// </summary>
    private void ValidateFreeBetFields()
    {
        FreeBetAmountError = null;
        FreeBetOddsError = null;
        CoverStakeError = null;
        CoverOddsError = null;

        if (FreeBetAmount <= 0)
        {
            FreeBetAmountError = "Free bet amount must be a positive number";
        }

        if (FreeBetOdds <= 0)
        {
            FreeBetOddsError = "Free bet odds must be a positive number";
        }

        if (CoverStake <= 0)
        {
            CoverStakeError = "Cover stake must be a positive number";
        }

        if (CoverOdds <= 0)
        {
            CoverOddsError = "Cover odds must be a positive number";
        }
    }

    /// <summary>
    /// Validates matched bet profit calculation fields.
    /// </summary>
    private void ValidateMatchedBetFields()
    {
        Stake1Error = null;
        Odds1Error = null;
        Stake2Error = null;
        Odds2Error = null;

        if (Stake1 <= 0)
        {
            Stake1Error = "Stake 1 must be a positive number";
        }

        if (Odds1 <= 0)
        {
            Odds1Error = "Odds 1 must be a positive number";
        }

        if (Stake2 <= 0)
        {
            Stake2Error = "Stake 2 must be a positive number";
        }

        if (Odds2 <= 0)
        {
            Odds2Error = "Odds 2 must be a positive number";
        }
    }

    /// <summary>
    /// Validates coverage loss calculation fields.
    /// </summary>
    private void ValidateCoverageFields()
    {
        CoverageStake1Error = null;
        CoverageOdds1Error = null;
        CoverageStake2Error = null;
        CoverageOdds2Error = null;

        if (CoverageStake1 <= 0)
        {
            CoverageStake1Error = "Stake 1 must be a positive number";
        }

        if (CoverageOdds1 <= 0)
        {
            CoverageOdds1Error = "Odds 1 must be a positive number";
        }

        if (CoverageStake2 <= 0)
        {
            CoverageStake2Error = "Stake 2 must be a positive number";
        }

        if (CoverageOdds2 <= 0)
        {
            CoverageOdds2Error = "Odds 2 must be a positive number";
        }
    }
}
