using BetTracker.Core.Models;
using BetTracker.Core.Services;

namespace BetTracker.Tests.Services;

public class RiskAssessmentServiceTests
{
    [Theory]
    [InlineData(0, RiskLevel.Low)]
    [InlineData(5, RiskLevel.Low)]
    [InlineData(10, RiskLevel.Medium)]
    [InlineData(20, RiskLevel.High)]
    [InlineData(21, RiskLevel.Critical)]
    public void AssessRisk_UsesShareOfStakeLost(int loss, RiskLevel expected)
    {
        var service = new RiskAssessmentService();

        Assert.Equal(expected, service.AssessRisk(100m, loss));
    }

    [Fact]
    public void AssessRisk_NothingStaked_Throws()
    {
        var service = new RiskAssessmentService();

        Assert.Throws<ArgumentException>(() => service.AssessRisk(0m, 0m));
    }
}
