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
    public class SmartHomeHandler
    {
        private SmartAC _ac;
        private SmartBoiler _boiler;
        private SmartSpeaker _alexa;
        private List<SmartLight> _lights;
        private SystemClock _clock;
        private WeatherMonitor _monitor;
        private LightConfigService _lightConfig;

        public async Task Run()
        {
            InitializeSystem();

            _ = _clock.StartClock();
            _ = _monitor.StartAutoService();

            bool keepRunning = true;
            while (keepRunning)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("       SMART HOME CONTROL        ");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Make a Call");
                Console.WriteLine("2. Play Music");
                Console.WriteLine("3. Tell Weather");
                Console.WriteLine("4. Update AC");
                Console.WriteLine("5. Update Boiler");
                Console.WriteLine("6. Update Light");
                Console.WriteLine("7. Add New Light / Contact");
                Console.WriteLine("8. Exit");
                Console.Write("\nSelect option (1-7): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": await HandleCall(); break;
                    case "2": await HandleMusic(); break;
                    case "3": await HandleWeather(); break;
                    case "4": await HandleAC(); break;
                    case "5": await HandleBoiler(); break;
                    case "6": await HandleLights(); break;
                    case "7": await HandleAddSystem(); break;

                    case "8": keepRunning=await HandleGoodbye(); break;
                }
            }
        }

        private void InitializeSystem()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- Initializing Smart Home System ---");
            Console.ResetColor();

            IWeatherService weatherService = new WeatherApiService();
            IMusicService musicService = new SongApiService();
            IContactsService contactsService = new JsonContactsService();
            _lightConfig = new LightConfigService();

            _clock = new SystemClock();
            _monitor = new WeatherMonitor(weatherService);

            List<string> savedNames = _lightConfig.LoadLights();

            _lights = new List<SmartLight>(); 

            foreach (string name in savedNames)
            {
                SmartLight l = new SmartLight(name, _monitor);
                l.OnStatusChange += (n, msg) => PrintLog(n, msg); 
                _lights.Add(l);
            }

            _ac = new SmartAC("Living Room AC", _monitor);
            _boiler = new SmartBoiler("Water Heater", _clock);
            _alexa = new SmartSpeaker("Alexa", musicService, contactsService, weatherService);

            _ac.OnStatusChange += (n, m) => PrintLog(n, m);
            _boiler.OnStatusChange += (n, m) => PrintLog(n, m);
        }

        private void PrintLog(string name, string msg)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n [LOG] {name}: {msg}");
            Console.ResetColor();
        }


        private async Task HandleCall()
        {
            Console.Write("Enter contact name: ");
            string name = Console.ReadLine();
            await _alexa.CallContact(name);
        }
        private async Task<bool> HandleGoodbye()
        {
            Console.WriteLine("\nGoodBye! See you next time...");

            _monitor.Stop();

            await Task.Delay(2000);

            return false;
        }

        private async Task HandleMusic()
        {
            Console.Write("Enter song name: ");
            string song = Console.ReadLine();
            await _alexa.PlayMusic(song);
        }

        private async Task HandleWeather()
        {
            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.WriteLine("Select Day: 1-Today, 2-Tomorrow, 3-In 2 Days");
            string dayChoice = Console.ReadLine();

            var wData = await _alexa.GetWeatherReport(city);

            string title = dayChoice == "1" ? "Today" : $"Forecast (Day {dayChoice})";

            Console.WriteLine($"\n--- Weather in {wData.City} ({title}) ---");
            Console.WriteLine($"Temp: {wData.Temp}°C | Condition: {wData.Condition}");
        }

        private async Task HandleAC()
        {
            Console.WriteLine("\n--- Update AC ---");
            Console.WriteLine("1. Fan Speed (1-5)\n2. Temperature\n3. Mode (Cool/Heat/Fan)\n4. Turn On/Off");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter Speed: ");
                await _ac.SetFan(int.Parse(Console.ReadLine()));
            }
            else if (sub == "2")
            {
                Console.Write("Enter Temp: ");
                await _ac.SetTemp(int.Parse(Console.ReadLine()));
            }
            else if (sub == "3")
            {
                Console.Write("Mode (0=Cool, 1=Heat, 2=Fan): ");
                await _ac.SetMode((ACMode)int.Parse(Console.ReadLine()));
            }
            else if (sub == "4")
            {
                if (_ac.IsOn) await _ac.TurnOff(); else await _ac.TurnOn();
            }
        }

        private async Task HandleBoiler()
        {
            Console.WriteLine("\n--- Update Boiler ---");
            Console.WriteLine("1. Temp\n2. Set Start Hour\n3. Set End Hour\n4. Turn On/Off");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter Temp: ");
                await _boiler.SetTemp(int.Parse(Console.ReadLine()));
            }
            else if (sub == "2")
            {
                Console.Write("Start Hour (0-23): ");
                _boiler.SetSchedule(new TimeSpan(int.Parse(Console.ReadLine()), 0, 0), _boiler.EndTime);
            }
            else if (sub == "3")
            {
                Console.Write("End Hour (0-23): ");
                _boiler.SetSchedule(_boiler.StartTime, new TimeSpan(int.Parse(Console.ReadLine()), 0, 0));
            }
            else if (sub == "4")
            {
                if (_boiler.IsOn) await _boiler.TurnOff(); else await _boiler.TurnOn();
            }
        }

        private async Task HandleLights()
        {
            Console.WriteLine("\n--- Select Light ---");
            for (int i = 0; i < _lights.Count; i++) Console.WriteLine($"{i + 1}. {_lights[i].DeviceName}");
            Console.WriteLine($"{_lights.Count + 1}. All Lights");

            int idx = int.Parse(Console.ReadLine()) - 1;
            bool isAll = idx == _lights.Count;

            Console.WriteLine("1-Brightness, 2-Color, 3-On/Off");
            string action = Console.ReadLine();

            var targets = isAll ? _lights : new List<SmartLight> { _lights[idx] };

            foreach (var light in targets)
            {
                if (action == "1")
                {
                    Console.Write($"Brightness for {light.DeviceName}: ");
                    await light.SetBrightness(int.Parse(Console.ReadLine()));
                }
                else if (action == "2")
                {
                    Console.Write("Color: ");
                    await light.SetColor(Console.ReadLine());
                }
                else if (action == "3")
                {
                    if (light.IsOn) await light.TurnOff(); else await light.TurnOn();
                }
            }
        }
        private async Task HandleAddSystem()
        {
            Console.WriteLine("\n--- Add to System ---");
            Console.WriteLine("1. Add New Contact");
            Console.WriteLine("2. Add New Light");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();
                Console.Write("Enter Number: ");
                await _alexa.AddNewContact(name, Console.ReadLine());
            }
            else if (sub == "2")
            {
                Console.Write("Enter New Light Name: ");
                string lightName = Console.ReadLine();

                SmartLight newLight = new SmartLight(lightName, _monitor);
                newLight.OnStatusChange += (n, msg) => PrintLog(n, msg);
                _lights.Add(newLight);

                List<string> namesToSave = new List<string>();
                foreach (var light in _lights)
                {
                    namesToSave.Add(light.DeviceName);
                }

                await _lightConfig.SaveLights(namesToSave);

                Console.WriteLine($"[System] '{lightName}' added and saved to disk!");
            }
        }
    }
}
