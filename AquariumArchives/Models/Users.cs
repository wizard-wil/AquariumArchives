using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace AquariumArchives.Models
{
    public class User
    {
        [BsonId]
        public int Id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string Continent { get; set; } = "";
        public List<int> FishCollection { get; set; } = new();
        public string DailyDate { get; set; } = "";
        public int DailyFishId { get; set; }
        public int FactIndex { get; set; }
        public int PointsSpent { get; set; }
        public int SpinTokens { get; set; }
        public bool ExtraClaimToken { get; set; }
        public int DailyClaimCount { get; set; }
        [BsonIgnore]
        public int Points => FishCollection.Count - PointsSpent;
        public List<string> ClaimDates { get; set; } = new();
    }
}