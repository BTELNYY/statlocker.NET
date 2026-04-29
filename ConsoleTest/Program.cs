using Statlocker;

namespace ConsoleTest
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            string token = File.ReadAllText("secret.key");
            Client client = new(token);
            HttpResponseMessage result = await client.SharedClient.GetAsync("/api/profile/aggregate-stats/414244803");
            Console.WriteLine(result.StatusCode);
            Console.WriteLine(await result.Content.ReadAsStringAsync());
            Console.WriteLine(result.Headers);
            var accResult = await client.GetAccountInformationAsync("414244803");
            Console.WriteLine(accResult);
        }
    }
}
