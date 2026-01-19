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
    public class JsonContactsService : IContactsService
    {
        private string _filePath = @"C:\Users\Dekel\source\repos\SmartHome\contacts.json";

        public async Task<string> GetPhoneNumber(string contactName)
        {
            Console.WriteLine($"[Contacts] looking for {contactName} in file...");

            return await Task.Run(() =>
            {
                if (!File.Exists(_filePath)) return "file not exist";

                try
                {
                    string jsonContent = File.ReadAllText(_filePath);
                    var contacts = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);


                    foreach (var key in contacts.Keys)
                    {
                        if (key.Equals(contactName, StringComparison.OrdinalIgnoreCase))
                        {
                            return contacts[key];
                        }
                    }

                    return "contact not found";
                }
                catch
                {
                    return "Error reading file (make sure you used {} and ,)";
                }
            });
        }
        public async Task AddContact(string name, string phoneNumber)
        {
            Dictionary<string, string> contacts;

            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                contacts = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            }
            else
            {
                contacts = new Dictionary<string, string>();
            }

            if (contacts.ContainsKey(name))
            {
                contacts[name] = phoneNumber;
            }
            else
            {
                contacts.Add(name, phoneNumber);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string newJson = JsonSerializer.Serialize(contacts, options);

            await Task.Run(() => File.WriteAllText(_filePath, newJson));

            Console.WriteLine($"[System] Contact '{name}' saved to file successfully.");
        }
    }
}
