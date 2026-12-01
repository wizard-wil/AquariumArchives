using System;
using System.Collections.Generic;
using System.Linq;

namespace AquariumArchives.Models
{
    public static class AquariumRules
    {
        // Daily Fish Claims
        public static int GetClaimLimit(User user)
        {
            return user.ExtraClaimToken ? 2 : 1;
        }

        public static int GetClaimsToday(User user, string today)
        {
            if (user.DailyDate != today)
                return 0;

            return Math.Max(user.DailyClaimCount, 1);
        }

        public static bool CanClaimFish(User user, string today)
        {
            return GetClaimsToday(user, today) < GetClaimLimit(user);
        }

        public static int GetNextClaimNumber(User user, string today)
        {
            return GetClaimsToday(user, today) + 1;
        }

        // Shop Purchases
        public static bool CanAfford(User user, int cost)
        {
            return cost >= 0 && user.Points >= cost;
        }

        public static bool CanBuyExtraClaim(User user)
        {
            return !user.ExtraClaimToken && CanAfford(user, DatabaseService.ExtraClaimCost);
        }

        public static bool CanBuySpinToken(User user)
        {
            return CanAfford(user, DatabaseService.SpinTokenCost);
        }

        // Fish Fact Rewards
        public static bool TryAwardFactReward(User user)
        {
            int rewardFishId = DatabaseService.FactRewardFishId;

            if (user.FishCollection.Contains(rewardFishId))
                return false;

            user.FishCollection.Add(rewardFishId);

            return true;
        }

        // Random Fish Rewards
        public static List<Fish> GetUnownedFish(IEnumerable<Fish> availableFish, User user)
        {
            return availableFish
                .Where(fish => !user.FishCollection.Contains(fish.Id))
                .ToList();
        }
    }
}
