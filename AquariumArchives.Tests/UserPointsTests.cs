using AquariumArchives.Models;

namespace AquariumArchives.Tests;

public class UserPointsTests
{
    [Fact]
    public void NewUser_WithOneStartingFish_HasOnePoint()
    {
        var newUser = new User { FishCollection = new List<int> { 2 }, PointsSpent = 0 };

        Assert.Equal(1, newUser.Points);
    }

    [Fact]
    public void Points_AreFishCollectedMinusPointsSpent()
    {
        var userWithTenFish = new User
        {
            FishCollection = Enumerable.Range(1, 10).ToList(),
            PointsSpent = 3
        };

        Assert.Equal(7, userWithTenFish.Points);
    }

    [Fact]
    public void BuyingSpinToken_WithExactlyEnoughPoints_LeavesZero()
    {
        var userWithThreeFish = new User
        {
            FishCollection = new List<int> { 2, 10, 11 },
            PointsSpent = DatabaseService.SpinTokenCost
        };

        Assert.Equal(0, userWithThreeFish.Points);
    }

    [Fact]
    public void NewUser_StartsWithNoTokensAndNothingSpent()
    {
        var newUser = new User();

        Assert.Equal(0, newUser.SpinTokens);
        Assert.Equal(0, newUser.PointsSpent);
        Assert.False(newUser.ExtraClaimToken);
        Assert.Empty(newUser.FishCollection);
    }
}