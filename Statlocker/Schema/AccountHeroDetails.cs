using Newtonsoft.Json;

namespace Statlocker.Schema
{
    public class AccountHeroDetails
    {
        [JsonProperty("heroId")]
        public int HeroID { get; set; }

        [JsonProperty("matches")]
        public uint Matches { get; set; }

        [JsonProperty("winRate")]
        public double WinRate { get; set; }
    }
}
