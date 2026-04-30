using Newtonsoft.Json;
using Statlocker.Schema;
using Statlocker.Schema.Account;
using Statlocker.Schema.Match;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Statlocker
{
    public class Client
    {
        public Client(string token)
        {
            Token = token;
            SharedClient = new HttpClient();
            SharedClient.BaseAddress = new Uri(Constants.STATLOCKER_API_URL_BASE);
            SharedClient.DefaultRequestHeaders.Add("X-API-Key", token);
            SharedClient.DefaultRequestHeaders.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
            SharedClient.DefaultRequestHeaders.UserAgent.Clear();
            SharedClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(Constants.PRODUCT_NAME, Constants.PRODUCT_VERSION));
        }

        public string Token { get; }

        public HttpClient SharedClient { get; }

        public async Task<StatlockerResponse<AccountResponse>> GetAccountInformationAsync(string accountId)
        {
            HttpResponseMessage response = await SharedClient.GetAsync($"/api/profile/aggregate-stats/{accountId}");
            return new StatlockerResponse<AccountResponse>(response);
        }

        public async Task<StatlockerResponse<MatchResponse>> GetMatchAsync(string matchId)
        {
            HttpResponseMessage response = await SharedClient.GetAsync($"/api/match/{matchId}");
            return new StatlockerResponse<MatchResponse>(response);
        }

        public async Task<StatlockerResponse<DiscordWidget>> GetDiscordWidgetAsync()
        {
            HttpResponseMessage response = await SharedClient.GetAsync("/api/info/discord-widget");
            return new StatlockerResponse<DiscordWidget>(response);
        }

        public async Task<StatlockerResponse<StatlockerStatus>> GetHealthStatusAsync()
        {
            HttpResponseMessage response = await SharedClient.GetAsync("/api/info/health");
            return new StatlockerResponse<StatlockerStatus>(response);
        }

        [Obsolete("This method does not work yet as the deadlocker api is not mature enough to provide actual information")]
        public async Task<HttpResponseMessage> CreateDraftLobbyAsync()
        {
            HttpResponseMessage response = await SharedClient.PostAsync("/api/public-draft/draft", null);
            return response;
        }
    }
}
