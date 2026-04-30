using Newtonsoft.Json;

namespace Statlocker.Schema
{
    public class StatlockerStatus
    {
        [JsonProperty("deadlockApi")]
        public DeadlockApi DeadlockApi { get; set; }

        [JsonProperty("statlockerCapacity")]
        public string StatlockerCapacity { get; set; }

        [JsonProperty("customMessage")]
        public string CustomMessage { get; set; }

        [JsonProperty("dotColor")]
        public string DotColor { get; set; }
    }

    public class DeadlockApi
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }
}
