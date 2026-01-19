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
    public abstract class SmartDevice : IDevice
    {
        public string DeviceName { get; set; }
        public bool IsOn { get; set; }

        public event Action<string, string> OnStatusChange;

        public SmartDevice(string name) => DeviceName = name;

    
        protected async Task UpdateProperty<T>(T value, string propName, Action<T> setter)
        {
        
            await Task.Delay(200);

            
            setter(value);

            
            OnStatusChange?.Invoke(DeviceName, $"{propName} updated to-{value}");
        }

        public virtual async Task TurnOn()
        {
            if (!IsOn)
            {
                await Task.Delay(200); 
                IsOn = true;
                OnStatusChange?.Invoke(DeviceName, "turned on");
            }
        }

        
        public virtual async Task TurnOff()
        {
            if (IsOn)
            {
                await Task.Delay(200);
                IsOn = false;
                OnStatusChange?.Invoke(DeviceName, "turned off");
            }
        }
    }
}
