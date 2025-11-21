using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RawGames.Model;

namespace RawGames.Services
{
    internal class RawApiService
    {
        private readonly HttpClient _httpClient;
        private const string Base64Url = "https://api.rawg.io/api"; //posible diagonal al final del path

        private const string ApiKey = "YOUR_API"; // Reemplaza con tu clave de API real

        private readonly JsonSerializerOptions _jsonOptios;

        public RawApiService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            _jsonOptios = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<GameResponse?> GetGamesAsync()
        {
            try
            {
                var url = $"{Base64Url}/games?key={ApiKey}";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<GameResponse>(json, _jsonOptios);
                }
                else
                {
                    Console.WriteLine($"Error en GameResponse: {response.StatusCode}");
                    return null;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching games: {ex.Message}");
                return null;
            }
        }
    }
}
