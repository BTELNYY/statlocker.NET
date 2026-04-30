using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class MatchPlayerAward
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("level")]
        public string Level { get; set; }

        [JsonProperty("titleThreshold")]
        public double? TitleThreshold { get; set; }

        [JsonProperty("titleMinPercent")]
        public double? TitleMinPercent { get; set; }
    }
}
