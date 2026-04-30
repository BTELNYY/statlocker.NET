using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Statlocker.Schema.Match
{
    public class MatchPlayerMetrics
    {
        [JsonProperty("matchId")]
        public int MatchId { get; set; }

        [JsonProperty("accountId")]
        public int AccountId { get; set; }

        [JsonProperty("kdRatio")]
        public double KdRatio { get; set; }

        [JsonProperty("kdaRatio")]
        public double KdaRatio { get; set; }

        [JsonProperty("damagePerLife")]
        public double DamagePerLife { get; set; }

        [JsonProperty("damageTakenPerLife")]
        public double DamageTakenPerLife { get; set; }

        [JsonProperty("accuracy")]
        public double Accuracy { get; set; }

        [JsonProperty("headshotAccuracy")]
        public double HeadshotAccuracy { get; set; }

        [JsonProperty("otherPlayerHealingPerMinute")]
        public double OtherPlayerHealingPerMinute { get; set; }

        [JsonProperty("otherPlayerTotalHealing")]
        public int OtherPlayerTotalHealing { get; set; }

        [JsonProperty("soulsPerMinute")]
        public double SoulsPerMinute { get; set; }

        [JsonProperty("damagePerMinute")]
        public double DamagePerMinute { get; set; }

        [JsonProperty("playerToCreepDamageRatio")]
        public double PlayerToCreepDamageRatio { get; set; }

        [JsonProperty("killParticipation")]
        public double KillParticipation { get; set; }

        [JsonProperty("kpPerCS")]
        public double KpPerCS { get; set; }

        [JsonProperty("earlyImpactIndex")]
        public double EarlyImpactIndex { get; set; }

        [JsonProperty("carryIndex")]
        public double CarryIndex { get; set; }

        [JsonProperty("damageDealtTakenRatio")]
        public double DamageDealtTakenRatio { get; set; }

        [JsonProperty("damageTakenDealtRatio")]
        public double DamageTakenDealtRatio { get; set; }

        [JsonProperty("totalDamageTaken")]
        public int TotalDamageTaken { get; set; }

        [JsonProperty("totalDamage")]
        public int TotalDamage { get; set; }

        [JsonProperty("totalCS")]
        public int TotalCS { get; set; }

        [JsonProperty("damageTakenPerMinute")]
        public double DamageTakenPerMinute { get; set; }

        [JsonProperty("kaRatio")]
        public double KaRatio { get; set; }

        [JsonProperty("kills")]
        public int Kills { get; set; }

        [JsonProperty("earlyGameKills")]
        public int EarlyGameKills { get; set; }

        [JsonProperty("lastHalfKills")]
        public int LastHalfKills { get; set; }

        [JsonProperty("towerDamagePerMinute")]
        public double TowerDamagePerMinute { get; set; }

        [JsonProperty("towerDamage")]
        public int TowerDamage { get; set; }

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("firstHalfAssists")]
        public int FirstHalfAssists { get; set; }

        [JsonProperty("damagePerSoul")]
        public double DamagePerSoul { get; set; }

        [JsonProperty("damageAbsorbed")]
        public int DamageAbsorbed { get; set; }

        [JsonProperty("damageAbsorbedPerMinute")]
        public double DamageAbsorbedPerMinute { get; set; }

        [JsonProperty("healingPrevented")]
        public int HealingPrevented { get; set; }

        [JsonProperty("laneNumber")]
        public int LaneNumber { get; set; }

        [JsonProperty("selfHealing")]
        public int SelfHealing { get; set; }

        [JsonProperty("ccScore")]
        public int CcScore { get; set; }

        [JsonProperty("prebaseObjectiveDamage")]
        public int PrebaseObjectiveDamage { get; set; }

        [JsonProperty("earlyGameDeaths")]
        public int EarlyGameDeaths { get; set; }

        [JsonProperty("lateGameDeaths")]
        public int LateGameDeaths { get; set; }

        [JsonProperty("teammateBarriersProvided")]
        public int TeammateBarriersProvided { get; set; }

        [JsonProperty("earlyGameAssists")]
        public int EarlyGameAssists { get; set; }

        [JsonProperty("lateGameAssists")]
        public int LateGameAssists { get; set; }

        [JsonProperty("totalHealing")]
        public int TotalHealing { get; set; }

        [JsonProperty("playerLaneSoulLead")]
        public JValue PlayerLaneSoulLead { get; set; }

        [JsonProperty("baseObjectiveDamage")]
        public int BaseObjectiveDamage { get; set; }
    }
}
