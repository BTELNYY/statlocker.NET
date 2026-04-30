using Statlocker;
using Statlocker.Schema.Account;
using Statlocker.Schema.Match;

namespace ConsoleTest
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            string token = File.ReadAllText("secret.key");
            Client client = new(token);
            HttpResponseMessage result = await client.SharedClient.GetAsync("/api/match/79343649");
            Console.WriteLine(result.StatusCode);
            Console.WriteLine(await result.Content.ReadAsStringAsync());
            Console.WriteLine(result.Headers);
            StatlockerResponse<AccountResponse> accResult = await client.GetAccountInformationAsync("414244803");
            Console.WriteLine(accResult);
            StatlockerResponse<MatchResponse> matchResult = await client.GetMatchAsync("79343649");
            Console.WriteLine(matchResult);
            HttpResponseMessage lobbyResult = await client.CreateDraftLobbyAsync();
            Console.WriteLine(await lobbyResult.Content.ReadAsStringAsync());
        }
    }
}
