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
    public class WeatherApiService : IWeatherService
    {
        private static readonly HttpClient _http = new HttpClient();

        private const string API_KEY = "982063c703ea7b5f9522bd8a0b250d45";

        public async Task<WeatherData> GetCurrentWeather(string city)
        {
            try
            {
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={API_KEY}&units=metric";

                var response = await _http.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    string cityName = doc.RootElement.GetProperty("name").GetString();
                    double temp = doc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();
                    string condition = doc.RootElement.GetProperty("weather")[0].GetProperty("main").GetString();

                    long sunriseUnix = doc.RootElement.GetProperty("sys").GetProperty("sunrise").GetInt64();
                    long sunsetUnix = doc.RootElement.GetProperty("sys").GetProperty("sunset").GetInt64();

                    DateTime sunriseTime = UnixToDateTime(sunriseUnix);
                    DateTime sunsetTime = UnixToDateTime(sunsetUnix);

                    return new WeatherData
                    {
                        City = cityName,
                        Temp = temp,
                        Condition = condition,
                        Sunrise = sunriseTime,
                        Sunset = sunsetTime
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API Error] {ex.Message}");
                return new WeatherData
                {
                    City = "Error",
                    Temp = 0,
                    Condition = "Error",
                    Sunrise = DateTime.Now,
                    Sunset = DateTime.Now
                };
            }
        }

        private DateTime UnixToDateTime(long unixTimeStamp)
        {
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }
    }
}
