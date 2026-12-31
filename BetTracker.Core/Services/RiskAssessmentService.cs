using BetTracker.Core.Models;

namespace BetTracker.Core.Services;

/// <summary>
/// Service for assessing the risk of a bet covered at a second bookmaker.
/// </summary>
public class RiskAssessmentService : IRiskAssessmentService
{
    /// <summary>
    /// Assess the risk level from the worst-case loss as a share of the total staked:
    /// - up to 5%: Low
    /// - up to 10%: Medium
    /// - up to 20%: High
    /// - above 20%: Critical
    /// </summary>
    public RiskLevel AssessRisk(decimal totalStaked, decimal worstCaseLoss)
    {
        if (totalStaked <= 0)
        {
            throw new ArgumentException("Total staked must be greater than 0");
        }

        var share = worstCaseLoss / totalStaked;

        if (share <= 0.05m)
        {
            return RiskLevel.Low;
        }

        if (share <= 0.10m)
        {
            return RiskLevel.Medium;
        }

        return share <= 0.20m ? RiskLevel.High : RiskLevel.Critical;
    }
}
