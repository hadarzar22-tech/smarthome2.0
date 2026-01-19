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
    public class WeatherData
    {
        public string City { get; set; } 
        public double Temp { get; set; } 
        public string Condition { get; set; }  
        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
        public override string ToString()
        {
            return $"{City}: {Temp:F1}°C ({Condition})";
        }
    }
}
