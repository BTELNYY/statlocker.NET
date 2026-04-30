using Newtonsoft.Json;

namespace Statlocker.Schema
{
    public class DiscordWidget
    {
        [JsonProperty("serverName")]
        public string ServerName { get; set; }

        [JsonProperty("onlineCount")]
        public int OnlineCount { get; set; }

        [JsonProperty("inviteUrl")]
        public string InviteUrl { get; set; }
    }
}
