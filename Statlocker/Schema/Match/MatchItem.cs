using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class MatchItem
    {
        [JsonProperty("game_time_s")]
        public double GameTimeS { get; set; }

        [JsonProperty("item_id")]
        public double ItemId { get; set; }

        [JsonProperty("upgrade_id")]
        public double UpgradeId { get; set; }

        [JsonProperty("sold_time_s")]
        public double SoldTimeS { get; set; }

        [JsonProperty("flags")]
        public double Flags { get; set; }

        [JsonProperty("imbued_ability_id")]
        public double ImbuedAbilityId { get; set; }

        [JsonProperty("upgrade_info")]
        public double UpgradeInfo { get; set; }
    }
}
