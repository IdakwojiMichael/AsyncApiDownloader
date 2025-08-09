using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AsyncApiDownloader
{
    public static class ApiClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task<string> GetRandomJokeAsync()
        {
            var response = await httpClient.GetStringAsync("https://official-joke-api.appspot.com/random_joke");
            using JsonDocument doc = JsonDocument.Parse(response);
            string setup = doc.RootElement.GetProperty("setup").GetString();
            string punchline = doc.RootElement.GetProperty("punchline").GetString();
            return $"{setup} {punchline}";
        }

        public static async Task<string> GetRandomAdviceAsync()
        {
            var response = await httpClient.GetStringAsync("https://api.adviceslip.com/advice");
            using JsonDocument doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("slip").GetProperty("advice").GetString();
        }

        public static async Task<string> GetRandomFactAsync()
        {
            var response = await httpClient.GetStringAsync("https://uselessfacts.jsph.pl/random.json?language=en");
            using JsonDocument doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("text").GetString();
        }
    }
}
