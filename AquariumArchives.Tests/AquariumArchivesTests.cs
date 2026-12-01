using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AquariumArchives;
using AquariumArchives.Models;
using Xunit;

namespace AquariumArchives.Tests
{
    public class AquariumArchivesTests
    {
        // Test 1: User points are calculated correctly.
        [Fact]
        public void UserPoints_EqualsFishCountMinusPointsSpent()
        {
            var user = new User
            {
                FishCollection = new List<int> { 1, 2, 3, 4 },
                PointsSpent = 1
            };

            Assert.Equal(3, user.Points);
        }

        // Test 2: Fish correctly identifies whether it has an image.
        [Fact]
        public void FishHasImg_ReturnsTrueWhenImgContentTypeExists()
        {
            var fish = new Fish
            {
                Name = "Goldfish",
                ImageContentType = "image/jpeg"
            };

            Assert.True(fish.HasImage);
        }

        // Test 3: Each continent gives the correct starting fish.
        [Fact]
        public void StartingFish_CorrectContFish()
        {
            Assert.Equal(2, DatabaseService.StartingFish["North America"]);
            Assert.Equal(3, DatabaseService.StartingFish["South America"]);
            Assert.Equal(4, DatabaseService.StartingFish["Europe"]);
            Assert.Equal(5, DatabaseService.StartingFish["Asia"]);
            Assert.Equal(6, DatabaseService.StartingFish["Africa"]);
            Assert.Equal(7, DatabaseService.StartingFish["Oceania"]);
            Assert.Equal(8, DatabaseService.StartingFish["Antarctica"]);
        }

        // Test 4: Starting fish & facts reward can't appear in random fish pool.
        [Fact]
        public void RandFish_ExcludeStartAndRewardFish()
        {
            foreach (int fishId in DatabaseService.StartingFish.Values)
            {
                Assert.False(DatabaseService.IsRandomPoolFish(fishId));
            }

            Assert.False(DatabaseService.IsRandomPoolFish(DatabaseService.FactRewardFishId));

            Assert.True(DatabaseService.IsRandomPoolFish(10));
        }

        // Test 5: Fish info and fish facts are available.
        [Fact]
        public void DampleData_ContainsValidFishInfoAndFacts()
        {
            Assert.NotEmpty(SampleData.list);
            Assert.NotEmpty(SampleData.Facts);

            Assert.Equal(SampleData.list.Count, SampleData.list.Select(fish => fish.Id).Distinct().Count());

            Assert.All(SampleData.list, fish =>
            {
                Assert.True(fish.Id > 0);
                Assert.False(string.IsNullOrWhiteSpace(fish.Name));
                Assert.False(string.IsNullOrWhiteSpace(fish.Description));
            });

            Assert.All(SampleData.Facts, fact =>
            {
                Assert.False(string.IsNullOrWhiteSpace(fact));
            });
        }

        // Test 6: A new user starts with zero points.
        [Fact]
        public void NewUser_ZeroPointStart()
        {
            var user = new User();

            Assert.Equal(0, user.Points);
        }

        // Test 7: A user spends all of their points and has zero remaining.
        [Fact]
        public void UserPoints_AllPointsSpent_ReturnsZero()
        {
            var user = new User
            {
                FishCollection = new List<int> { 1, 2, 3 },
                PointsSpent = 3
            };

            Assert.Equal(0, user.Points);
        }

        // Test 8: A user with no fish can't have collection points.
        [Fact]
        public void UserPoints_EmptyCollection_ReturnsZero()
        {
            var user = new User
            {
                FishCollection = new List<int>(),
                PointsSpent = 0
            };

            Assert.Equal(0, user.Points);
        }

        // Test 9: Fish without an image are correctly identified.
        [Fact]
        public void FishHasImg_ReturnsFalseWhenNoImg()
        {
            var fish = new Fish
            {
                Name = "Goldfish",
                ImageContentType = ""
            };

            Assert.False(fish.HasImage);
        }

        // Test 10: Every starting fish is excluded from the random pool.
        [Fact]
        public void RandFishPool_ExcludeStartFish()
        {
            foreach (var fishId in DatabaseService.StartingFish.Values)
            {
                Assert.False(DatabaseService.IsRandomPoolFish(fishId));
            }
        }

        // Test 11: Regular fish can appear in the random pool.
        [Fact]
        public void RandFishPool_RegFishAllowed()
        {
            Assert.True(DatabaseService.IsRandomPoolFish(1));
            Assert.True(DatabaseService.IsRandomPoolFish(10));
            Assert.True(DatabaseService.IsRandomPoolFish(15));
        }

        // Test 12: Starting fish assignments contain seven continents.
        [Fact]
        public void StartingFish_SevenContinents()
        {
            Assert.Equal(7, DatabaseService.StartingFish.Count);
        }

        // Test 13: Fish IDs are positive and unique.
        [Fact]
        public void SampleData_PosAndUniqueFishIds()
        {
            var fishIds = SampleData.list.Select(fish => fish.Id).ToList();

            Assert.All(fishIds, id => Assert.True(id > 0));

            Assert.Equal(fishIds.Count, fishIds.Distinct().Count());
        }

        // Test 14: Fish image filenames are available.
        [Fact]
        public void SampleData_FishImgNameAvail()
        {
            Assert.All(SampleData.list, fish =>
            {
                Assert.False(string.IsNullOrWhiteSpace(fish.ImageFile));
            });
        }

        // Test 15: Fish facts don't have empty entries.
        [Fact]
        public void SampleData_FactsArentEmpty()
        {
            Assert.All(SampleData.Facts, fact =>
            {
                Assert.False(string.IsNullOrWhiteSpace(fact));
            });
        }

        // Test 16: Shop purchase costs are correctly configured.
        [Fact]
        public void Shop_CorrectPurchaseCosts()
        {
            Assert.Equal(5, DatabaseService.ExtraClaimCost);
            Assert.Equal(3, DatabaseService.SpinTokenCost);
        }

        // Test 17: A new user starts without extra claim tokens.
        [Fact]
        public void NewUser_StartNoExtraClaimToken()
        {
            var user = new User();

            Assert.False(user.ExtraClaimToken);
        }

        // Test 18: A new user starts without spin tokens.
        [Fact]
        public void NewUser_StartNoSpinTokens()
        {
            var user = new User();

            Assert.Equal(0, user.SpinTokens);
        }

        // Test 19: A new user starts without having spent any points yet.
        [Fact]
        public void NewUser_StartNoPointsSpent()
        {
            var user = new User();

            Assert.Equal(0, user.PointsSpent);
        }

        // Test 20: A new user starts with an empty fish collection.
        [Fact]
        public void NewUser_StartEmptyCollection()
        {
            var user = new User();

            Assert.NotNull(user.FishCollection);
            Assert.Empty(user.FishCollection);
        }

        // Test 21: A user can have multiple different fish.
        [Fact]
        public void UserCollection_ContainMultipleFish()
        {
            var user = new User
            {
                FishCollection = new List<int> { 1, 2, 3, 4, 5 }
            };

            Assert.Equal(5, user.FishCollection.Count);
        }

        // Test 22: Spending points lowers available points.
        [Fact]
        public void UserPoints_SpendPointsLowerBalance()
        {
            var user = new User
            {
                FishCollection = new List<int> { 1, 2, 3, 4, 5 },
                PointsSpent = 2
            };

            Assert.Equal(3, user.Points);
        }

        // Test 23: Every fish has a description.
        [Fact]
        public void SampleData_EveryFishHasDesc()
        {
            Assert.All(SampleData.list, fish =>
            {
                Assert.False(string.IsNullOrWhiteSpace(fish.Description));
            });
        }

        // Test 24: Every fish has a name.
        [Fact]
        public void SampleData_EveryFishHasName()
        {
            Assert.All(SampleData.list, fish =>
            {
                Assert.False(string.IsNullOrWhiteSpace(fish.Name));
            });
        }

        // Test 25: Purchase costs are positive.
        [Fact]
        public void Shop_PositivePrices()
        {
            Assert.True(DatabaseService.ExtraClaimCost > 0);
            Assert.True(DatabaseService.SpinTokenCost > 0);
        }
    }
}
