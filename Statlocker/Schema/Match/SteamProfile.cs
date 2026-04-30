using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Statlocker.Schema.Match
{
    public class SteamProfile
    {
        [JsonProperty("accountId")]
        public int AccountId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("avatarUrl")]
        public string AvatarUrl { get; set; }

        [JsonProperty("performanceRankMessage")]
        public string PerformanceRankMessage { get; set; }

        [JsonProperty("lastUpdated")]
        public DateTime LastUpdated { get; set; }

        [JsonProperty("calibrationMatches")]
        public int CalibrationMatches { get; set; }

        [JsonProperty("twitchUsername")]
        public string TwitchUsername { get; set; }

        [JsonProperty("youtubeChannelUrl")]
        public string YoutubeChannelUrl { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("calibrationMatchId")]
        public int? CalibrationMatchId { get; set; }

        [JsonProperty("calibrationResetMatchId")]
        public int? CalibrationResetMatchId { get; set; }

        [JsonProperty("fontId")]
        public string FontId { get; set; }

        [JsonProperty("glowStyleId")]
        public string GlowStyleId { get; set; }

        [JsonProperty("glowColorId")]
        public string GlowColorId { get; set; }

        [JsonProperty("outlineId")]
        public string OutlineId { get; set; }

        [JsonProperty("animationId")]
        public string AnimationId { get; set; }

        [JsonProperty("avatarShapeId")]
        public string AvatarShapeId { get; set; }

        [JsonProperty("avatarEffectId")]
        public string AvatarEffectId { get; set; }

        [JsonProperty("avatarEffectColorId")]
        public string AvatarEffectColorId { get; set; }

        [JsonProperty("titleId")]
        public string TitleId { get; set; }

        [JsonProperty("updatedWithinLast1Minutes")]
        public bool UpdatedWithinLast1Minutes { get; set; }

        [JsonProperty("localisedLastUpdated")]
        public DateTime LocalisedLastUpdated { get; set; }

        [JsonProperty("ppScore")]
        public int? PpScore { get; set; }

        [JsonProperty("selectedWidgets")]
        public JObject SelectedWidgets { get; set; }

        [JsonProperty("estimatedRankNumber")]
        public int? EstimatedRankNumber { get; set; }
    }
}
