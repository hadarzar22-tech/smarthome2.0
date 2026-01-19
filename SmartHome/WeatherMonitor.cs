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
    public class WeatherMonitor
    {
        public event Action<WeatherData> OnWeatherChanged;

        private IWeatherService _service;
        private bool _isRunning = false;

        private string _homeCity = "Tel Aviv";

        public WeatherMonitor(IWeatherService service)
        {
            _service = service;
        }

        public async Task StartAutoService()
        {
            _isRunning = true;
            Console.WriteLine($"[System] Weather Monitor started for {_homeCity}...");

            while (_isRunning)
            {
                WeatherData data = await _service.GetCurrentWeather(_homeCity);

                if (OnWeatherChanged != null && data.Temp != 0)
                {
                    OnWeatherChanged.Invoke(data);
                }

                await Task.Delay(20000);
            }
        }

        public void Stop()
        {
            _isRunning = false;
            Console.WriteLine("[System] Weather Monitor stopped.");
        }
    }
}
