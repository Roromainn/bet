using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Xunit;
using BetTracker.Core.Models;
using BetTracker.Core.Services;
using BetTracker.Data.Repositories;
using BetTracker.UI.ViewModels;

namespace BetTracker.Tests.ViewModels;

/// <summary>
/// Unit tests for BetsViewModel using mocked repositories and services.
/// Tests async operations and error handling.
/// </summary>
public class BetsViewModelTests
{
    private readonly Mock<IBetRepository> _mockBetRepository;
    private readonly Mock<IBetCalculationService> _mockCalculationService;
    private readonly Mock<IBookmakerRepository> _mockBookmakerRepository = new();
    private readonly BetsViewModel _viewModel;

    public BetsViewModelTests()
    {
        _mockBetRepository = new Mock<IBetRepository>();
        _mockCalculationService = new Mock<IBetCalculationService>();
        _viewModel = new BetsViewModel(_mockBetRepository.Object, _mockCalculationService.Object, _mockBookmakerRepository.Object);
    }

    [Fact]
    public async Task LoadBets_WithValidBets_PopulatesCollection()
    {
        // Arrange
        var activeBets = new List<Offre>
        {
            new Offre
            {
                Id = 1,
                Type = TypeOffre.FreeBet,
                Statut = StatutOffre.AFaire,
                BookmakerId = 1,
                Bookmaker = new Bookmaker { Id = 1, Nom = "Betclic", UrlLogo = "", Actif = true, DateActivation = DateTime.Now }
            },
            new Offre
            {
                Id = 2,
                Type = TypeOffre.RemboursementFreeBet,
                Statut = StatutOffre.AFaire,
                BookmakerId = 2,
                Bookmaker = new Bookmaker { Id = 2, Nom = "Winamax", UrlLogo = "", Actif = true, DateActivation = DateTime.Now }
            }
        };

        _mockBetRepository
            .Setup(r => r.GetActiveBetsAsync())
            .ReturnsAsync(activeBets);

        // Act
        await _viewModel.LoadBetsCommand.ExecuteAsync(null);

        // Assert
        Assert.Equal(2, _viewModel.Bets.Count);
        Assert.False(_viewModel.IsLoading);
        Assert.Null(_viewModel.ErrorMessage);
    }

    [Fact]
    public async Task LoadBets_WithException_SetsErrorMessage()
    {
        // Arrange
        _mockBetRepository
            .Setup(r => r.GetActiveBetsAsync())
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
        await _viewModel.LoadBetsCommand.ExecuteAsync(null);

        // Assert
        Assert.NotNull(_viewModel.ErrorMessage);
        Assert.Contains("Failed to load bets", _viewModel.ErrorMessage);
        Assert.False(_viewModel.IsLoading);
    }

    [Fact]
    public async Task DeleteBet_WithValidId_RemovesFromCollection()
    {
        // Arrange
        var bet = new Offre
        {
            Id = 1,
            Type = TypeOffre.FreeBet,
            Statut = StatutOffre.AFaire,
            BookmakerId = 1,
            Bookmaker = new Bookmaker { Id = 1, Nom = "Betclic", UrlLogo = "", Actif = true, DateActivation = DateTime.Now }
        };

        _viewModel.Bets.Add(new BetItemViewModel(bet, _mockCalculationService.Object));

        _mockBetRepository
            .Setup(r => r.DeleteAsync(1))
            .Returns(Task.CompletedTask);

        _mockBetRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        _viewModel.ConfirmDeleteCommand.Execute(_viewModel.Bets[0]);
        await _viewModel.ExecuteDeleteCommand.ExecuteAsync(null);

        // Assert
        Assert.Empty(_viewModel.Bets);
        Assert.Null(_viewModel.ErrorMessage);
    }

    private void FillValidBet()
    {
        _viewModel.SelectedBookmaker = new BookmakerItemViewModel(new Bookmaker { Id = 2, Nom = "Winamax" });
        _viewModel.NewBetOdds = 3.5m;
        _viewModel.NewBetStake = 50m;
        _viewModel.NewBetType = nameof(TypeOffre.FreeBet);
    }

    [Fact]
    public async Task PlaceBet_WithValidInput_SavesAndAddsBet()
    {
        Offre? saved = null;
        _mockBetRepository
            .Setup(r => r.AddAsync(It.IsAny<Offre>()))
            .Callback<Offre>(o => saved = o)
            .Returns(Task.CompletedTask);
        FillValidBet();

        await _viewModel.PlaceBetCommand.ExecuteAsync(null);

        Assert.NotNull(saved);
        Assert.Equal(2, saved.BookmakerId);
        Assert.Equal(TypeOffre.FreeBet, saved.Type);
        Assert.Equal(50m, saved.MontantBonus);
        Assert.Equal(3.5m, saved.CoteMinimum);
        Assert.Equal(StatutOffre.EnCours, saved.Statut);
        _mockBetRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        Assert.Equal("Winamax", Assert.Single(_viewModel.Bets).BookmakerName);
        Assert.Null(_viewModel.ErrorMessage);
    }

    [Fact]
    public async Task PlaceBet_WithoutBookmaker_DoesNotSave()
    {
        FillValidBet();
        _viewModel.SelectedBookmaker = null;

        await _viewModel.PlaceBetCommand.ExecuteAsync(null);

        Assert.NotNull(_viewModel.BookmakerError);
        _mockBetRepository.Verify(r => r.AddAsync(It.IsAny<Offre>()), Times.Never);
    }

    [Fact]
    public async Task PlaceBet_WhenSaveFails_SetsErrorAndKeepsList()
    {
        _mockBetRepository
            .Setup(r => r.SaveChangesAsync())
            .ThrowsAsync(new InvalidOperationException("Database error"));
        FillValidBet();

        await _viewModel.PlaceBetCommand.ExecuteAsync(null);

        Assert.Contains("Failed to place bet", _viewModel.ErrorMessage);
        Assert.Empty(_viewModel.Bets);
        Assert.False(_viewModel.IsLoading);
    }

    [Fact]
    public void ClearError_ClearsErrorMessage()
    {
        // Arrange
        _viewModel.ErrorMessage = "Some error message";

        // Act
        _viewModel.ClearErrorCommand.Execute(null);

        // Assert
        Assert.Null(_viewModel.ErrorMessage);
    }
}
