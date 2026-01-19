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
    public class SmartBoiler : SmartDevice
    {
        public int TargetTemp { get; private set; } = 60;

        public TimeSpan StartTime { get; private set; } = new TimeSpan(18, 0, 0);
        public TimeSpan EndTime { get; private set; } = new TimeSpan(19, 0, 0);

        public SmartBoiler(string name, SystemClock clock) : base(name)
        {
            clock.OnTimeTick += CheckTime;
        }


        public async Task SetTemp(int t)
        {
            await UpdateProperty(t, "Water Temp", v => TargetTemp = v);
        }

        public void SetSchedule(TimeSpan start, TimeSpan end)
        {
            StartTime = start;
            EndTime = end;
            Console.WriteLine($"[Boiler] Timer update: will turn on at-{start} and off at-{end}");
        }


        private void CheckTime(TimeSpan now)
        {
            bool shouldBeOn = (now >= StartTime) && (now < EndTime);

            if (shouldBeOn && !IsOn)
            {
                Console.WriteLine($"[Auto-Boiler] the time is {now:hh\\:mm}. enters start time -> turning boiler on.");
                _ = TurnOn();
            }
            else if (!shouldBeOn && IsOn)
            {
                Console.WriteLine($"[Auto-Boiler] the time is {now:hh\\:mm}. out of start time -> turning boiler off.");
                _ = TurnOff();
            }
        }
    }
}
