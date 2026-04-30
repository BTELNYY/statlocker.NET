using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class MatchTeamCategoryScores
    {
        [JsonProperty("Damage Dealer")]
        public double DamageDealer { get; set; }

        [JsonProperty("Tank")]
        public double Tank { get; set; }

        [JsonProperty("Farming")]
        public double Farming { get; set; }

        [JsonProperty("Support")]
        public double Support { get; set; }

        [JsonProperty("Early Impact")]
        public double EarlyImpact { get; set; }

        [JsonProperty("Pusher")]
        public double Pusher { get; set; }
    }
}
