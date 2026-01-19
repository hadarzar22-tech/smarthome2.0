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
    public class SmartSpeaker : SmartDevice
    {
        private readonly IMusicService _musicService;
        private readonly IContactsService _contactsService;
        private readonly IWeatherService _weatherService;

        public SmartSpeaker(string name, IMusicService music, IContactsService contacts, IWeatherService weather)
            : base(name)
        {
            _musicService = music;
            _contactsService = contacts;
            _weatherService = weather;
        }

        public async Task CallContact(string name)
        {
            string number = await _contactsService.GetPhoneNumber(name);

            Console.WriteLine($"[Speaker]  calling-{name} phone number {number}...");

            await TurnOn();
            await Task.Delay(2000);
            await TurnOff();
        }

        public async Task PlayMusic(string songName)
        {
            await TurnOn();
            await _musicService.PlaySong(songName);
            await TurnOff();
        }

        public async Task<WeatherData> GetWeatherReport(string city)
        {
            return await _weatherService.GetCurrentWeather(city);
        }
        public async Task AddNewContact(string name, string number)
        {
            await _contactsService.AddContact(name, number);
        }
    }
}
