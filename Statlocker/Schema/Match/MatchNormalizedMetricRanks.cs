using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class MatchNormalizedMetricRanks
    {
        [JsonProperty("otherPlayerTotalHealing")]
        public double OtherPlayerTotalHealing { get; set; }

        [JsonProperty("earlyImpactIndex")]
        public double EarlyImpactIndex { get; set; }

        [JsonProperty("totalCS")]
        public double TotalCS { get; set; }

        [JsonProperty("damageAbsorbed")]
        public double DamageAbsorbed { get; set; }

        [JsonProperty("healingPrevented")]
        public double HealingPrevented { get; set; }

        [JsonProperty("ccScore")]
        public double CcScore { get; set; }

        [JsonProperty("carryIndex")]
        public double CarryIndex { get; set; }

        [JsonProperty("prebaseObjectiveDamage")]
        public double PrebaseObjectiveDamage { get; set; }

        [JsonProperty("baseObjectiveDamage")]
        public double BaseObjectiveDamage { get; set; }

        [JsonProperty("teammateBarriersProvided")]
        public double TeammateBarriersProvided { get; set; }

        [JsonProperty("earlyGameAssists")]
        public double EarlyGameAssists { get; set; }

        [JsonProperty("lateGameAssists")]
        public double LateGameAssists { get; set; }

        [JsonProperty("deathScore")]
        public double DeathScore { get; set; }

        [JsonProperty("killScore")]
        public double KillScore { get; set; }

        [JsonProperty("soulsPerMinute")]
        public double SoulsPerMinute { get; set; }
    }
}
