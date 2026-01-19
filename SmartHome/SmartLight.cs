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
    public class SmartLight : SmartDevice
    {
        public string Color { get; private set; } = "White";
        public int Brightness { get; private set; } = 100;

        public SmartLight(string name, WeatherMonitor monitor) : base(name)
        {
            monitor.OnWeatherChanged += async (data) => await HandleSunlight(data);
        }


        public async Task SetColor(string c)
        {
            await UpdateProperty(c, "Color", v => Color = v);
        }

        public async Task SetBrightness(int b)
        {
            if (b < 0) b = 0;
            if (b > 100) b = 100;

            await UpdateProperty(b, "Brightness", v => Brightness = v);
        }

        private async Task HandleSunlight(WeatherData w)
        {
            DateTime now = DateTime.Now;

            bool isNight = (now > w.Sunset) || (now < w.Sunrise);

            if (isNight && !IsOn)
            {
                Console.WriteLine($"[Auto-Light] {DeviceName}: it is night already (sunset at-{w.Sunset:HH:mm}). turning lights on.");
                await TurnOn();
            }
            else if (!isNight && IsOn)
            {
                Console.WriteLine($"[Auto-Light] {DeviceName}: it is sunrise ({w.Sunrise:HH:mm}). turning lights off.");
                await TurnOff();
            }
        }
    }
}
