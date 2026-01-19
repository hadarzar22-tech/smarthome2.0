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
    public class LightConfigService
    {
        private string _filePath = @"C:\Users\Dekel\source\repos\SmartHome\lights_config.json";

        public async Task SaveLights(List<string> lightNames)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(lightNames, options);
            await Task.Run(() => File.WriteAllText(_filePath, json));
        }

        public List<string> LoadLights()
        {
            if (!File.Exists(_filePath))
            {
                return new List<string> { "Kitchen Light", "Bedroom Light", "Living Room Light" };
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<string>>(json);
        }
    }
}
