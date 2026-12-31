using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BetTracker.Core.Models;
using BetTracker.Core.Services;
using BetTracker.Data.Repositories;

namespace BetTracker.UI.ViewModels;

/// <summary>
/// ViewModel for managing the list of bets.
/// Handles loading, filtering, and deleting bets.
/// </summary>
public partial class BetsViewModel : ObservableObject
{
    private readonly IBetRepository _betRepository;
    private readonly IBetCalculationService _calculationService;
    private readonly IBookmakerRepository _bookmakerRepository;

    [ObservableProperty]
    private ObservableCollection<BookmakerItemViewModel> availableBookmakers = new();

    [ObservableProperty]
    private BookmakerItemViewModel? selectedBookmaker;

    [ObservableProperty]
    private string? bookmakerError;

    /// <summary>
    /// Names of the offer types that can be chosen for a new bet.
    /// </summary>
    public string[] BetTypes { get; } = Enum.GetNames<TypeOffre>();

    [ObservableProperty]
    private ObservableCollection<BetItemViewModel> bets = new();

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool showDeleteConfirm = false;

    [ObservableProperty]
    private string? confirmationMessage;

    [ObservableProperty]
    private BetItemViewModel? selectedBetForDelete;

    [ObservableProperty]
    private decimal newBetOdds = 2.0m;

    [ObservableProperty]
    private decimal newBetStake = 100m;

    [ObservableProperty]
    private string newBetType = string.Empty;

    [ObservableProperty]
    private string? oddsError;

    [ObservableProperty]
    private string? stakeError;

    [ObservableProperty]
    private string? betTypeError;

    /// <summary>
    /// Constructor with dependency injection.
    /// </summary>
    public BetsViewModel(
        IBetRepository betRepository,
        IBetCalculationService calculationService,
        IBookmakerRepository bookmakerRepository)
    {
        _betRepository = betRepository ?? throw new ArgumentNullException(nameof(betRepository));
        _calculationService = calculationService ?? throw new ArgumentNullException(nameof(calculationService));
        _bookmakerRepository = bookmakerRepository ?? throw new ArgumentNullException(nameof(bookmakerRepository));
    }

    /// <summary>
    /// Loads all active bets from the repository.
    /// </summary>
    [RelayCommand]
    public async Task LoadBets()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var activeBets = await _betRepository.GetActiveBetsAsync();
            var betItems = activeBets
                .Select(bet => new BetItemViewModel(bet, _calculationService))
                .ToList();

            Bets = new ObservableCollection<BetItemViewModel>(betItems);

            // All bookmakers, not only active ones: the seeded ones are inactive.
            var selectedId = SelectedBookmaker?.Bookmaker.Id;
            var allBookmakers = await _bookmakerRepository.GetAllAsync();
            AvailableBookmakers = new ObservableCollection<BookmakerItemViewModel>(
                allBookmakers.OrderBy(bm => bm.Nom).Select(bm => new BookmakerItemViewModel(bm)));
            SelectedBookmaker = AvailableBookmakers.FirstOrDefault(bm => bm.Bookmaker.Id == selectedId);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Failed to load bets. Please try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Shows a confirmation dialog before deleting a bet.
    /// </summary>
    [RelayCommand]
    public void ConfirmDelete(BetItemViewModel bet)
    {
        SelectedBetForDelete = bet;
        ConfirmationMessage = $"Delete bet #{bet.Bet.Id}? This cannot be undone.";
        ShowDeleteConfirm = true;
    }

    /// <summary>
    /// Cancels the delete operation and hides the confirmation dialog.
    /// </summary>
    [RelayCommand]
    public void CancelDelete()
    {
        ShowDeleteConfirm = false;
        SelectedBetForDelete = null;
        ConfirmationMessage = null;
    }

    /// <summary>
    /// Executes the delete operation after confirmation.
    /// </summary>
    [RelayCommand]
    public async Task ExecuteDelete()
    {
        try
        {
            if (SelectedBetForDelete is not null)
            {
                IsLoading = true;
                ErrorMessage = null;

                await _betRepository.DeleteAsync(SelectedBetForDelete.Bet.Id);
                await _betRepository.SaveChangesAsync();

                Bets.Remove(SelectedBetForDelete);
                SelectedBetForDelete = null;
            }
            ShowDeleteConfirm = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Failed to delete bet. Please try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Clears the current error message.
    /// </summary>
    [RelayCommand]
    public void ClearError()
    {
        ErrorMessage = null;
    }

    /// <summary>
    /// Clears all filters and reloads all bets.
    /// </summary>
    [RelayCommand]
    public async Task ClearFilters()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Bets.Clear();
            await LoadBets();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Failed to reload bets. Please try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Validates the bet input fields.
    /// </summary>
    private void ValidateFields()
    {
        OddsError = null;
        StakeError = null;
        BetTypeError = null;
        BookmakerError = null;

        if (SelectedBookmaker is null)
        {
            BookmakerError = "Bookmaker is required";
        }

        if (NewBetOdds <= 0)
        {
            OddsError = "Odds must be a positive number";
        }

        if (NewBetStake <= 0)
        {
            StakeError = "Stake must be a positive number";
        }

        if (string.IsNullOrWhiteSpace(NewBetType))
        {
            BetTypeError = "Bet type is required";
        }
        else if (!BetTypes.Contains(NewBetType))
        {
            BetTypeError = "Unknown bet type";
        }
    }

    /// <summary>
    /// Records a new bet in progress for the selected bookmaker.
    /// The stake is stored as the offer amount and the odds as its odds.
    /// </summary>
    [RelayCommand]
    public async Task PlaceBet()
    {
        ErrorMessage = null;
        ValidateFields();

        if (BookmakerError != null || OddsError != null || StakeError != null || BetTypeError != null)
        {
            return;
        }

        try
        {
            IsLoading = true;

            var bookmaker = SelectedBookmaker!.Bookmaker;
            var bet = new Offre
            {
                BookmakerId = bookmaker.Id,
                Type = Enum.Parse<TypeOffre>(NewBetType),
                MontantBonus = NewBetStake,
                CoteMinimum = NewBetOdds,
                Statut = StatutOffre.EnCours
            };

            await _betRepository.AddAsync(bet);
            await _betRepository.SaveChangesAsync();

            // Set after saving so that EF never treats the bookmaker as a new row.
            bet.Bookmaker = bookmaker;
            Bets.Add(new BetItemViewModel(bet, _calculationService));

            NewBetType = string.Empty;
        }
        catch (Exception)
        {
            ErrorMessage = "Failed to place bet. Please try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
