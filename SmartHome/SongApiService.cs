using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.IO;

namespace SmartHome
{
    public class SongApiService : IMusicService
    {
        private static readonly HttpClient _http = new HttpClient();

        public async Task PlaySong(string songName)
        {
            Console.WriteLine($"[Music] looking for '{songName}' in iTunes...");

            try
            {
                string term = Uri.EscapeDataString(songName);
                string url = $"https://itunes.apple.com/search?term={term}&media=music&limit=1";
                var response = await _http.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    int count = doc.RootElement.GetProperty("resultCount").GetInt32();

                    if (count > 0)
                    {
                        var track = doc.RootElement.GetProperty("results")[0];

                        string artist = track.GetProperty("artistName").GetString();
                        string title = track.GetProperty("trackName").GetString();

                        Console.WriteLine($"[Music Player]  now playing: '{title}' of the artist {artist} ");
                    }
                    else
                    {
                        Console.WriteLine($"[Music] song not found with the name '{songName}'.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Music Error] Error conecting to-iTunes: {ex.Message}");
            }
        }
    }
}
