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
    public class SystemClock
    {
        public event Action<TimeSpan> OnTimeTick;
        private bool _running = false;

        public async Task StartClock()
        {
            _running = true;
            Console.WriteLine("[System] System clock turned on...");

            TimeSpan currentTime = new TimeSpan(17, 0, 0);

            while (_running)
            {
                currentTime = currentTime.Add(TimeSpan.FromMinutes(15));

                if (currentTime.TotalHours >= 24) currentTime = TimeSpan.Zero;

                OnTimeTick?.Invoke(currentTime);

                await Task.Delay(10000);
            }
        }
    }
}
