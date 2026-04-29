using Newtonsoft.Json;

namespace Statlocker.Schema
{
    public class AccountPlaystyleScores
    {
        [JsonProperty("Damage Dealer")]
        public double DamageDealer { get; set; }

        [JsonProperty(nameof(Tank))]
        public double Tank { get; set; }

        [JsonProperty(nameof(Farming))]
        public double Farming { get; set; }

        [JsonProperty(nameof(Support))]
        public double Support { get; set; }

        [JsonProperty("Early Impact")]
        public double EarlyImpact { get; set; }

        [JsonProperty(nameof(Pusher))]
        public double Pusher { get; set; }
    }
}
