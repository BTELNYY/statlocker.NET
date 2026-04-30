using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class PlayerLaneStats
    {
        [JsonProperty("matchId")]
        public string MatchID { get; set; }

        [JsonProperty("accountId")]
        public string AccountID { get; set; }

        [JsonProperty("laneNumber")]
        public byte LaneNumber { get; set; }

        [JsonProperty("team")]
        public byte Team { get; set; }

        [JsonProperty("kills")]
        public uint Kills { get; set; }

        [JsonProperty("deaths")]
        public uint Deaths { get; set; }

        [JsonProperty("assists")]
        public uint Assists { get; set; }

        [JsonProperty("netWorth")]
        public uint Networth { get; set; }

        [JsonProperty("creepKills")]
        public uint CreepKills { get; set; }

        [JsonProperty("denies")]
        public uint Denies { get; set; }

        [JsonProperty("playerDamage")]
        public uint PlayerDamage { get; set; }

        [JsonProperty("damageTaken")]
        public uint DamageTaken { get; set; }

        [JsonProperty("heroBulletsHit")]
        public uint HeroBulletsHit { get; set; }

        [JsonProperty("heroBulletsHitCrit")]
        public uint HeroBulletsHitCrit { get; set; }

        [JsonProperty("heroId")]
        public uint HeroID { get; set; }

        [JsonProperty("towerDamage")]
        public uint TowerDamage { get; set; }

        [JsonProperty("matchResult")]
        public int MatchResult { get; set; }

        [JsonProperty("amberhandBadgeNumber")]
        public uint AmberhandBadgeNumber { get; set; }
    }
}
