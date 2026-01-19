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
    class Program
    {
        static async Task Main(string[] args)
        {
            SmartHomeHandler Handle = new SmartHomeHandler();
            await Handle.Run();
        }
    }
}
