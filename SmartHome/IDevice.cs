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
    public interface IDevice
    {
        bool IsOn { get; set; }
        string DeviceName { get; set; }

        Task TurnOn();
        Task TurnOff();

        event Action<string, string> OnStatusChange;
    }
}
