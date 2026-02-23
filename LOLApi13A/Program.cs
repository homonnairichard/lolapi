using LOLApi13A.Modells;
using System.Text.Json;

namespace LOLApi13A
{
    public static class Program
    {
        private static string version = "1.0";

        public static List<Champion> champions { get; private set; } = new();

        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public static async Task LoadChampions(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return;

            try
            {
                await LoadVersion();

                string url =
                    $"https://ddragon.leagueoflegends.com/cdn/{version}/data/{language}/champion.json";

                var responseAPI = await client.GetStringAsync(url);

                var response = JsonSerializer.Deserialize<ChampionData>(responseAPI);

                if (response?.Data != null)
                {
                    champions = response.Data.Values.ToList();
                }
                else
                {
                    champions = new List<Champion>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba: {ex.Message}");
                champions = new List<Champion>();
            }
        }

        private static async Task LoadVersion()
        {
            try
            {
                string url = "https://ddragon.leagueoflegends.com/api/versions.json";

                var responseAPI = await client.GetStringAsync(url);

                var response = JsonSerializer.Deserialize<string[]>(responseAPI);

                if (response != null && response.Length > 0)
                {
                    version = response[0];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Verzió lekérési hiba: {ex.Message}");
            }
        }
    }
}