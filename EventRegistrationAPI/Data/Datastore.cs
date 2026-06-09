using System.Text.Json;
using EventRegistrationAPI.Models;

namespace EventRegistrationAPI.Data
{
    public static class DataStore
    {
        private static string eventFile = "events.json";
        private static string regFile = "registrations.json";

        public static List<Event> Events = Load<Event>(eventFile);
        public static List<Registration> Registrations = Load<Registration>(regFile);

        public static void Save()
        {
            File.WriteAllText(eventFile, JsonSerializer.Serialize(Events));
            File.WriteAllText(regFile, JsonSerializer.Serialize(Registrations));
        }

        private static List<T> Load<T>(string file)
        {
            if (!File.Exists(file)) return new List<T>();
            var data = File.ReadAllText(file);
            return JsonSerializer.Deserialize<List<T>>(data) ?? new List<T>();
        }
    }
}