using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class AheadLaneRatio
    {
        [JsonProperty("aheadSide")]
        public string AheadSize { get; set; }

        [JsonProperty("ratio")]
        public double Ratio { get; set; }
    }
}
