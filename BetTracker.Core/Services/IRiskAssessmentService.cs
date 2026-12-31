using BetTracker.Core.Models;

namespace BetTracker.Core.Services;

/// <summary>
/// Service for assessing the risk of a bet covered at a second bookmaker.
/// </summary>
public interface IRiskAssessmentService
{
    /// <summary>
    /// Assess the risk level from the share of the staked money lost in the worst case.
    /// </summary>
    /// <param name="totalStaked">Sum of both stakes.</param>
    /// <param name="worstCaseLoss">Amount lost in the worst outcome, 0 if none.</param>
    RiskLevel AssessRisk(decimal totalStaked, decimal worstCaseLoss);
}
