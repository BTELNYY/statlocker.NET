using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Statlocker.Schema.Match
{
    public class MatchPlayer
    {
        [JsonProperty("match_id")]
        public int MatchId { get; set; }

        [JsonProperty("account_id")]
        public int AccountId { get; set; }

        [JsonProperty("player_slot")]
        public int PlayerSlot { get; set; }

        [JsonProperty("team")]
        public string Team { get; set; }

        [JsonProperty("metrics")]
        public MatchMetrics Metrics { get; set; }

        [JsonProperty("hero_id")]
        public int HeroId { get; set; }

        [JsonProperty("kills")]
        public int Kills { get; set; }

        [JsonProperty("deaths")]
        public int Deaths { get; set; }

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("player_damage")]
        public int PlayerDamage { get; set; }

        [JsonProperty("total_souls")]
        public int TotalSouls { get; set; }

        [JsonProperty("items")]
        public MatchItem[] Items { get; set; }

        [JsonProperty("normalizedMetricRanks")]
        public MatchNormalizedMetricRanks NormalizedMetricRanks { get; set; }

        [JsonProperty("categoryScores")]
        public PlaystyleScores CategoryScores { get; set; }

        [JsonProperty("teamCategoryScores")]
        public PlaystyleScores TeamCategoryScores { get; set; }

        [JsonProperty("metricRanks")]
        public MatchMetricRanks MetricRanks { get; set; }

        [JsonProperty("overallNormalizedRank")]
        public double OverallNormalizedRank { get; set; }

        [JsonProperty("globalRank")]
        public int GlobalRank { get; set; }

        [JsonProperty("playerWon")]
        public bool PlayerWon { get; set; }

        [JsonProperty("partySize")]
        public int PartySize { get; set; }

        [JsonProperty("powerSpikesRatings")]
        public double[] PowerSpikesRatings { get; set; }

        [JsonProperty("mvpScore")]
        public double MvpScore { get; set; }

        [JsonProperty("teamMvpScore")]
        public double TeamMvpScore { get; set; }

        [JsonProperty("teamMvpPlacement")]
        public int TeamMvpPlacement { get; set; }

        [JsonProperty("partyNumber")]
        public int? PartyNumber { get; set; }

        [JsonProperty("bulletKills")]
        public int? BulletKills { get; set; }

        [JsonProperty("meleeKills")]
        public int? MeleeKills { get; set; }

        [JsonProperty("abilityKills")]
        public int? AbilityKills { get; set; }

        [JsonProperty("headshotKills")]
        public int? HeadshotKills { get; set; }

        [JsonProperty("closeupKills")]
        public int? CloseupKills { get; set; }

        [JsonProperty("longDistanceKills")]
        public int? LongDistanceKills { get; set; }

        [JsonProperty("sinnersSacrificeJackpot")]
        public JValue SinnersSacrificeJackpot { get; set; }

        [JsonProperty("returnedIdol")]
        public JValue ReturnedIdol { get; set; }

        [JsonProperty("pickupsCollectedPowerup")]
        public int? PickupsCollectedPowerup { get; set; }

        [JsonProperty("bulletDamage")]
        public int? BulletDamage { get; set; }

        [JsonProperty("meleeDamage")]
        public int? MeleeDamage { get; set; }

        [JsonProperty("abilityDamage")]
        public int? AbilityDamage { get; set; }

        [JsonProperty("headshotDamage")]
        public int? HeadshotDamage { get; set; }

        [JsonProperty("closeupDamage")]
        public int? CloseupDamage { get; set; }

        [JsonProperty("longDistanceDamage")]
        public int? LongDistanceDamage { get; set; }

        [JsonProperty("killScore")]
        public double? KillScore { get; set; }

        [JsonProperty("deathScore")]
        public double? DeathScore { get; set; }

        [JsonProperty("farmSouls")]
        public int? FarmSouls { get; set; }

        [JsonProperty("farmDependency")]
        public double? FarmDependency { get; set; }

        [JsonProperty("farmDependencyEffect")]
        public double? FarmDependencyEffect { get; set; }

        [JsonProperty("creepDamage")]
        public int? CreepDamage { get; set; }

        [JsonProperty("steamProfile")]
        public SteamProfile SteamProfile { get; set; }

        [JsonProperty("awards")]
        public MatchPlayerAward[] Awards { get; set; }

        [JsonProperty("abandonTimeS")]
        public uint? AbandonTimeS { get; set; }

        [JsonProperty("denies")]
        public int? Denies { get; set; }

        [JsonProperty("mvpIntervals")]
        public JValue MvpIntervals { get; set; }

        [JsonProperty("deathDetails")]
        public JObject[] DeathDetails { get; set; }

        [JsonProperty("customUserStats")]
        public JObject[] CustomUserStats { get; set; }

        [JsonProperty("normalized_metric_ranks_json")]
        public string NormalizedMetricRanksJson { get; set; }

        [JsonProperty("mvp_intervals_json")]
        public JObject MvpIntervalsJson { get; set; }
    }
}
