using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Statlocker
{
    public class StatlockerResponse<T> where T : class
    {
        public StatlockerResponse(HttpResponseMessage response)
        {
            RawResponse = response;
            Response = JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
            if (int.TryParse(response.Headers.GetValueOfOneOfAsSingle("X-RateLimit-Account-Remaining", "X-RateLimit-Match-Remaining"), out int rateLimit))
            {
                RateLimitRemaining = rateLimit;
            }
            if (int.TryParse(response.Headers.GetValueOfOneOfAsSingle("X-RateLimit-Account-Limit", "X-RateLimit-Match-Limit"), out int rateLimitTotal))
            {
                RateLimitTotal = rateLimitTotal;
            }
            if (long.TryParse(response.Headers.GetValueOfOneOfAsSingle("X-RateLimit-Account-Reset", "X-RateLimit-Match-Reset"), out long reset))
            {
                DateTimeOffset offset = DateTimeOffset.FromUnixTimeSeconds(reset);
                RateLimitResets = offset.LocalDateTime;
            }
        }

        public HttpResponseMessage RawResponse { get; }

        public T Response { get; } = null;

        public int RateLimitRemaining { get; } = -1;

        public int RateLimitTotal { get; } = -1;

        public DateTime RateLimitResets { get; } = DateTime.MaxValue;
    }
}
