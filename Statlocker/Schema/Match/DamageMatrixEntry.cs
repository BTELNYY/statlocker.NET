using Newtonsoft.Json;

namespace Statlocker.Schema.Match
{
    public class DamageMatrixEntry
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("className")]
        public string ClassName { get; set; }

        [JsonProperty("damage")]
        public uint Damage { get; set; }
    }
}
