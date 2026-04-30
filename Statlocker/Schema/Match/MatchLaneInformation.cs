using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class MatchLaneInformation
    {
        [JsonProperty("amberPlayerLaneStats")]
        public PlayerLaneStats[] AmberPlayerLaneStats { get; set; }

        [JsonProperty("sapphirePlayerLaneStats")]
        public PlayerLaneStats[] SapphirePlayerLaneStats { get; set; }

        [JsonProperty("laneNumber")]
        public byte LaneNumber { get; set; }

        [JsonProperty("matchId")]
        public string MatchId { get; set; }

        [JsonProperty("amberhandRankBadge")]
        public int AmberhandRankBadge { get; set; }

        [JsonProperty("matchResult")]
        public int MatchResult { get; set; }

        [JsonProperty("amberNetworth")]
        public int AmberNetworth { get; set; }

        [JsonProperty("sapphireNetworth")]
        public int SapphireNetworth { get; set; }

        [JsonProperty("amberKills")]
        public uint AmberKills { get; set; }

        [JsonProperty("sapphireKills")]
        public uint SapphireKills { get; set; }

        [JsonProperty("amberTowerDamage")]
        public uint AmberTowerDamage { get; set; }

        [JsonProperty("sapphireTowerDamage")]
        public uint SapphireTowerDamage { get; set; }

        [JsonProperty("laneWinner")]
        public string LaneWinner { get; set; }

        [JsonProperty("aheadLaneNetworthRatio")]
        public AheadLaneRatio AheadLaneNetworthRatio { get; set; }

        [JsonProperty("amberCreepsKilled")]
        public uint AmberCreepsKilled { get; set; }

        [JsonProperty("sapphireCreepsKilled")]
        public uint SapphireCreepsKilled { get; set; }

        [JsonProperty("amberDenies")]
        public uint AmberDenies { get; set; }

        [JsonProperty("sapphireDenies")]
        public uint SapphireDenies { get; set; }

        [JsonProperty("amberDamage")]
        public uint AmberDamage { get; set; }

        [JsonProperty("sapphireDamage")]
        public uint SapphireDamage { get; set; }

        [JsonProperty("amberDamageTaken")]
        public uint AmberDamageTaken { get; set; }

        [JsonProperty("sapphireDamageTaken")]
        public uint SapphireDamageTaken { get; set; }
    }
}
