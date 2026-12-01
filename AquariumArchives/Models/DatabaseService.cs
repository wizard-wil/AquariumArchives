using MongoDB.Driver;
using AquariumArchives.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Bson;

namespace AquariumArchives.Models
{
    public class DatabaseService
    {
        private readonly IMongoCollection<Fish> _fish;
        private readonly IMongoCollection<User> _users;
        private static readonly Collation _ignoreCase = new Collation("en", strength: CollationStrength.Secondary);

        public static readonly Dictionary<string, int> StartingFish = new()
        {
            ["North America"] = 2,
            ["South America"] = 3,
            ["Europe"] = 4,
            ["Asia"] = 5,
            ["Africa"] = 6,
            ["Oceania"] = 7,
            ["Antarctica"] = 8
        };
        public const int FactRewardFishId = 9;
        public const int ExtraClaimCost = 5;
        public const int SpinTokenCost = 3;
        public static bool IsRandomPoolFish(int id) => !StartingFish.ContainsValue(id) && id != FactRewardFishId;

        public DatabaseService()
        {
            string ConnectionString = "mongodb+srv://hurleya2_db_user:mEbFJiSNBekOISwa@cluster0.wttphvy.mongodb.net/";
            var client = new MongoClient(ConnectionString);
            var db = client.GetDatabase("AquariumArchivesDB");
            _fish = db.GetCollection<Fish>("Fish");
            _users = db.GetCollection<User>("Users");

            // Usernames must be unique (case-insensitive).
            _users.Indexes.CreateOne(new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.username),
                    new CreateIndexOptions { Unique = true, Collation = _ignoreCase }));

            var imageDir = Path.Combine(AppContext.BaseDirectory, "SeedImages");

            foreach (var fish in SampleData.list)
            {
                if (_fish.CountDocuments(f => f.Id == fish.Id) == 0)
                    _fish.InsertOne(fish);

                // Attach the image if this fish doesn't have one yet
                var path = Path.Combine(imageDir, fish.ImageFile);
                var hasImage = _fish.CountDocuments(f => f.Id == fish.Id && f.ImageContentType != "" && f.ImageContentType != null) > 0;
                if (!hasImage && !string.IsNullOrEmpty(fish.ImageFile) && File.Exists(path))
                {
                    var type = Path.GetExtension(path).ToLowerInvariant() switch
                    {
                        ".png" => "image/png",
                        ".webp" => "image/webp",
                        ".gif" => "image/gif",
                        _ => "image/jpeg"
                    };
                    _fish.UpdateOne(f => f.Id == fish.Id,
                        Builders<Fish>.Update
                            .Set(f => f.ImageData, File.ReadAllBytes(path))
                            .Set(f => f.ImageContentType, type));
                }
            }
        }

        public async Task<User?> GetUserByUsernameAsync(string username) =>
        await _users.Find(u => u.username == username, new FindOptions { Collation = _ignoreCase })
                .FirstOrDefaultAsync();

        // Returns the new user, or null if the username is already taken.
        public async Task<User?> TryCreateUserAsync(string username, string email, string password, string continent)
        {
            if (!StartingFish.TryGetValue(continent, out var startingFishId))
                throw new ArgumentException("Invalid continent.", nameof(continent));

            for (var attempt = 0; attempt < 5; attempt++)
            {
                if (await GetUserByUsernameAsync(username) != null) return null;

                var last = await _users.Find(_ => true).SortByDescending(u => u.Id).Limit(1).FirstOrDefaultAsync();
                var user = new User
                {
                    Id = (last?.Id ?? 0) + 1,
                    username = username,
                    email = email,
                    password = password,
                    Continent = continent,
                    FishCollection = new List<int> { startingFishId }
                };

                try
                {
                    await _users.InsertOneAsync(user);
                    return user;
                }
                catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
                {
                    // Username or id was just taken by someone else; re-check and retry.
                }
            }
            throw new InvalidOperationException("Could not create the account. Please try again.");
        }

        public async Task<List<Fish>> GetAllFishAsync() =>
            await _fish.Find(_ => true).Project<Fish>(Builders<Fish>.Projection.Exclude(f => f.ImageData)).SortBy(f => f.Id).ToListAsync();

        public async Task<Fish?> GetFishImageAsync(int id) =>
            await _fish.Find(f => f.Id == id).FirstOrDefaultAsync();

        public async Task AddFishToUserAsync(int userId, int fishId) =>
            await _users.UpdateOneAsync(u => u.Id == userId,
                Builders<User>.Update.AddToSet(u => u.FishCollection, fishId));

        public async Task SetDailyFishAsync(int userId, string date, int fishId, int claimCount) =>
            await _users.UpdateOneAsync(u => u.Id == userId,
                Builders<User>.Update.Set(u => u.DailyDate, date).Set(u => u.DailyFishId, fishId).Set(u => u.DailyClaimCount, claimCount).AddToSet(u => u.ClaimDates, date));

        public async Task SetFactIndexAsync(int userId, int index) =>
            await _users.UpdateOneAsync(u => u.Id == userId,
                Builders<User>.Update.Set(u => u.FactIndex, index));

        public Task<bool> TryBuyExtraClaimAsync(int userId) =>
            TryPurchaseAsync(userId, ExtraClaimCost,
                Builders<User>.Update.Set(u => u.ExtraClaimToken, true),
                    new BsonDocument("ExtraClaimToken", new BsonDocument("$ne", true)));

        public Task<bool> TryBuySpinTokenAsync(int userId) =>
            TryPurchaseAsync(userId, SpinTokenCost,
                Builders<User>.Update.Inc(u => u.SpinTokens, 1));

        public async Task<bool> TryUseSpinTokenAsync(int userId)
        {
            var result = await _users.UpdateOneAsync(
                u => u.Id == userId && u.SpinTokens > 0,
                Builders<User>.Update.Inc(u => u.SpinTokens, -1));
            return result.ModifiedCount == 1;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var deleteResult = await _users.DeleteOneAsync(user => user.Id == userId);
            return deleteResult.DeletedCount == 1;
        }

        // Returns false if the new username is already taken by someone else.
        public async Task<bool> TryUpdateUsernameAsync(int userId, string newUsername)
        {
            try
            {
                var existingUser = await GetUserByUsernameAsync(newUsername);
                if (existingUser != null && existingUser.Id != userId)
                    return false;

                var updateResult = await _users.UpdateOneAsync(user => user.Id == userId,
                    Builders<User>.Update.Set(user => user.username, newUsername));
                return updateResult.MatchedCount == 1;
            }
            catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        public async Task UpdateEmailAsync(int userId, string newEmail) =>
            await _users.UpdateOneAsync(user => user.Id == userId,
                Builders<User>.Update.Set(user => user.email, newEmail));

        public async Task UpdatePasswordAsync(int userId, string newPassword) =>
            await _users.UpdateOneAsync(user => user.Id == userId,
                Builders<User>.Update.Set(user => user.password, newPassword));

        private async Task<bool> TryPurchaseAsync(int userId, int cost, UpdateDefinition<User> grant, BsonDocument? extraFilter = null)
        {
            var filter = new BsonDocument
            {
                { "_id", userId },
                    { "$expr", new BsonDocument("$gte", new BsonArray
                        {
                            new BsonDocument("$subtract", new BsonArray
                            {
                                new BsonDocument("$size", new BsonDocument("$ifNull",
                                    new BsonArray { "$FishCollection", new BsonArray() })),
                                new BsonDocument("$ifNull", new BsonArray { "$PointsSpent", 0 })
                            }),
                            cost
                        })
                    }
            };
            if (extraFilter != null) filter.AddRange(extraFilter);

            var update = Builders<User>.Update.Combine(grant, Builders<User>.Update.Inc(u => u.PointsSpent, cost));

            var result = await _users.UpdateOneAsync(new BsonDocumentFilterDefinition<User>(filter), update);

            return result.ModifiedCount == 1;
        }
    }
}