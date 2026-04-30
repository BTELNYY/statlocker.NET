using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Statlocker.Schema.Match
{
    public class MatchResponse
    {
        [JsonProperty("matchId")]
        public string MatchID { get; set; }

        [JsonProperty("matchDate")]
        public DateTime MatchDate { get; set; }

        [JsonProperty("matchDurationSeconds")]
        public uint MatchDurationMinutes { get; set; }

        [JsonProperty("amberhandBadgeNumber")]
        public uint AmberhandBadgeNumber { get; set; }

        [JsonProperty("sapphireflameBadgeNumber")]
        public uint SapphireflameBadgeNumber { get; set; }

        [JsonProperty("amberHandWon")]
        public bool AmberHandWon { get; set; }

        [JsonProperty("matchWasAbandoned")]
        public bool MatchWasAbandoned { get; set; }

        [JsonProperty("gameMode")]
        public JValue GameMode { get; set; }

        [JsonProperty("lowPriPool")]
        public JValue LowPriPool { get; set; }

        [JsonProperty("sapphireFlameMeanPPScore")]
        public uint SapphireFlameMeanPPScore { get; set; }

        [JsonProperty("sapphireFlameMeanPPScoreRankNumber")]
        public uint SapphireFlameMeanPPScoreRankNumber { get; set; }

        [JsonProperty("amberHandMeanPPScore")]
        public uint AmberHandMeanPPScore { get; set; }

        [JsonProperty("amberHandMeanPPScoreRankNumber")]
        public uint AmberHandMeanPPScoreRankNumber { get; set; }

        [JsonProperty("laneStats")]
        public MatchLaneInformation[] LaneStats { get; set; }

        [JsonProperty("damageMatrix")]
        public JObject DamageMatrix { get; set; }

        [JsonProperty("streetBrawlResults")]
        public JObject StreetBrawlResults { get; set; }

        [JsonProperty("customUserStatsMapping")]
        public JObject CustomUserStatsMapping { get; set; }

        [JsonProperty("players")]
        public MatchPlayer[] Players { get; set; }

        [JsonProperty("matchDateUnixTime")]
        public long MatchDateUnixTime { get; set; }
    }
}
