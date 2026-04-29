using Statlocker.Schema;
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
        }

        public string Token { get; }

        public HttpClient SharedClient { get; }

        public async Task<StatlockerResponse<AccountResponse>> GetAccountInformationAsync(string accountId)
        {
            var response = await SharedClient.GetAsync($"/api/profile/aggregate-stats/{accountId}");
            return new StatlockerResponse<AccountResponse>(response);
        }
    }
}
