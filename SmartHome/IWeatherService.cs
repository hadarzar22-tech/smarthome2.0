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
    public interface IWeatherService
    {
        Task<WeatherData> GetCurrentWeather(string city);
    }
}
