using AquariumArchives.Models;

namespace AquariumArchives.Tests;

public class FishRulesTests
{
    [Fact]
    public void StartingFish_HasOneEntryForEachOfTheSevenContinents()
    {
        Assert.Equal(7, DatabaseService.StartingFish.Count);
    }

    [Fact]
    public void StartingFish_EveryContinentGetsADifferentFish()
    {
        var startingFishIds = DatabaseService.StartingFish.Values.ToList();
        Assert.Equal(startingFishIds.Count, startingFishIds.Distinct().Count());
    }

    [Theory]
    [InlineData("North America")]
    [InlineData("South America")]
    [InlineData("Europe")]
    [InlineData("Asia")]
    [InlineData("Africa")]
    [InlineData("Oceania")]
    [InlineData("Antarctica")]
    public void StartingFish_ContainsContinent(string continentName)
    {
        Assert.True(DatabaseService.StartingFish.ContainsKey(continentName));
    }

    [Fact]
    public void IsRandomPoolFish_IsFalseForEveryStartingFish()
    {
        foreach (var startingFishId in DatabaseService.StartingFish.Values)
            Assert.False(DatabaseService.IsRandomPoolFish(startingFishId));
    }

    [Fact]
    public void IsRandomPoolFish_IsFalseForTheFactRewardFish()
    {
        Assert.False(DatabaseService.IsRandomPoolFish(DatabaseService.FactRewardFishId));
    }

    [Fact]
    public void IsRandomPoolFish_IsTrueForANormalFish()
    {
        Assert.True(DatabaseService.IsRandomPoolFish(10));
    }

    [Fact]
    public void ShopPrices_ArePositive()
    {
        Assert.True(DatabaseService.ExtraClaimCost > 0);
        Assert.True(DatabaseService.SpinTokenCost > 0);
    }
}