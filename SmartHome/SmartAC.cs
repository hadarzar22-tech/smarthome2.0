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
    public class SmartAC : SmartDevice
    {
        
        public ACMode Mode { get; private set; } = ACMode.Cool;
        public int Temperature { get; private set; } = 24;
        public int FanSpeed { get; private set; } = 1;

        public SmartAC(string name, WeatherMonitor monitor) : base(name)
        {
            monitor.OnWeatherChanged += async (data) => await HandleAutoWeather(data);
        }

        public async Task SetTemp(int t) => await UpdateProperty(t, "Temperature", v => Temperature = v);
        public async Task SetFan(int f) => await UpdateProperty(f, "Fan Speed", v => FanSpeed = v);
        public async Task SetMode(ACMode m) => await UpdateProperty(m, "Mode", v => Mode = v);

        private async Task HandleAutoWeather(WeatherData w)
        {
            
            if (w.Temp > 28)
            {
                
                if (!IsOn || Mode != ACMode.Cool)
                {
                    Console.WriteLine($"[Auto-AC] it is hot outside ({w.Temp}°C). turning AC on cool.");
                    await SetMode(ACMode.Cool);
                    if (!IsOn) await TurnOn(); 
                }
            }
 
            else if (w.Temp < 18)
            {
                if (!IsOn || Mode != ACMode.Heat)
                {
                    Console.WriteLine($"[Auto-AC] it is cold outside ({w.Temp}°C). turning AC on heat.");
                    await SetMode(ACMode.Heat);
                    if (!IsOn) await TurnOn();
                }
            }
        }
    }
}
