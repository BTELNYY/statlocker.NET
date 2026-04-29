using Newtonsoft.Json;
using System;

namespace Statlocker.Schema
{
    public class AccountResponse
    {
        [JsonProperty("accountId")]
        public string AccountID { get; set; }

        [JsonProperty("winRate")]
        public double WinRate { get; set; }

        [JsonProperty("totalMatches")]
        public long TotalMatches { get; set; }

        [JsonProperty("averageMatchRankNumber")]
        public long AverageMatchRankNumber { get; set; }

        [JsonProperty("averageMatchMvp")]
        public double AverageMatchMVP { get; set; }

        [JsonProperty("mostCommonMvpRank")]
        public long MostCommonMVPRank { get; set; }

        [JsonProperty("avgMatchDurationMin")]
        public double AverageMatchDurationMinutes { get; set; }

        [JsonProperty("avgKills")]
        public double AverageKills { get; set; }

        [JsonProperty("avgDeaths")]
        public double AverageDeaths { get; set; }

        [JsonProperty("avgAssists")]
        public double AverageAssists { get; set; }

        [JsonProperty("kdRatio")]
        public double KDRatio { get; set; }

        [JsonProperty("kdaRatio")]
        public double KDARatio { get; set; }

        [JsonProperty("accuracyPercentage")]
        public double AccuracyPercentage { get; set; }

        [JsonProperty("headshotAccuracyPercentage")]
        public double HeadshotAccuracyPercentage { get; set; }

        [JsonProperty("killParticipationPercentage")]
        public double killParticipationPercentage { get; set; }

        [JsonProperty("damagePerMinute")]
        public uint DamagePerMinute { get; set; }

        [JsonProperty("damagePerLife")]
        public uint DamagePerLife { get; set; }

        [JsonProperty("damageTakenPerMinute")]
        public uint DamageTakenPerMinute { get; set; }

        [JsonProperty("avgLastHits")]
        public double AverageLastHits { get; set; }

        [JsonProperty("avgDenies")]
        public double AverageDenies { get; set; }

        [JsonProperty("avgNetWorth")]
        public uint AverageNetWorth { get; set; }

        [JsonProperty("soulsPerMinute")]
        public uint SoulsPerMinute { get; set; }

        [JsonProperty("avgTowerDamage")]
        public double AverageTowerDamage { get; set; }

        [JsonProperty("towerDamagePerMinute")]
        public uint TowerDamagePerMinute { get; set; }

        [JsonProperty("playstyleScoresJson")]
        public string PlaystyleScoresJson { get; set; }

        [JsonProperty("rawPlaystyleScoresJson")]
        public string RawPlaystyleScoresJson { get; set; }

        [JsonProperty("mostPlayedHeroesJson")]
        public string MostPlayedHeroesJson { get; set; }

        [JsonProperty("lastUpdated")]
        public DateTime LastUpdated { get; set; }

        [JsonProperty("mostPlayedHeroes")]
        public AccountHeroDetails[] MostPlayedHeroes { get; set; }

        [JsonProperty("playstyleScores")]
        public AccountPlaystyleScores PlaystyleScores { get; set; }

        [JsonProperty("rawPlaystyleScores")]
        public AccountPlaystyleScores RawPlaystyleScores { get; set; }
    }
}
