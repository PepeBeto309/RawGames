using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RawGames.Model
{
    public class GameResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("results")]
        public int Total { get; set; }
    }

    public class Game
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("background_image")]
        public string BackgroundImage { get; set; } = string.Empty;

        [JsonPropertyName("metacritic")]
        public int Metacritic { get; set; }

    }


    public class GameDetail:Game
    {
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }
}
