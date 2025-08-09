using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting API calls...\n");

        var jokeTask = GetJokeAsync();
        var adviceTask = GetAdviceAsync();
        var factTask = GetFactAsync();

        await Task.WhenAll(jokeTask, adviceTask, factTask);

        Console.WriteLine("=== Results ===\n");

        Console.WriteLine($"Random Joke: {jokeTask.Result}\n");
        Console.WriteLine($"Random Advice: {adviceTask.Result}\n");
        Console.WriteLine($"Random Fact: {factTask.Result}\n");

        Console.WriteLine("All API calls completed!");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static async Task<string> GetJokeAsync()
    {
        using var client = new HttpClient();
        var response = await client.GetStringAsync("https://official-joke-api.appspot.com/jokes/random");
        using var jsonDoc = JsonDocument.Parse(response);
        var setup = jsonDoc.RootElement.GetProperty("setup").GetString();
        var punchline = jsonDoc.RootElement.GetProperty("punchline").GetString();
        return $"{setup} {punchline}";
    }

    static async Task<string> GetAdviceAsync()
    {
        using var client = new HttpClient();
        var response = await client.GetStringAsync("https://api.adviceslip.com/advice");
        using var jsonDoc = JsonDocument.Parse(response);
        var advice = jsonDoc.RootElement.GetProperty("slip").GetProperty("advice").GetString();
        return advice;
    }

    static async Task<string> GetFactAsync()
    {
        using var client = new HttpClient();
        var response = await client.GetStringAsync("https://uselessfacts.jsph.pl/random.json?language=en");
        using var jsonDoc = JsonDocument.Parse(response);
        var fact = jsonDoc.RootElement.GetProperty("text").GetString();
        return fact;
    }
}