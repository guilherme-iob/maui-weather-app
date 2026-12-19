using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WeatherApp.Interfaces;

namespace WeatherApp.Services
{
    public class CityStorageService : ICityStorageService
    {
        private const string StorageKey = "saved_cities";
        public IReadOnlyList<string> LoadCities()
        {
            if (!Preferences.Default.ContainsKey(StorageKey))
            {
                return MigrateLegacyCities();
            }

            string json = Preferences.Default.Get(StorageKey, "[]");

            return JsonSerializer.Deserialize<List<string>>(json) ?? new();
        }

        public void SaveCities(IEnumerable<string> cities)
        {
            string json = JsonSerializer.Serialize(cities);
            Preferences.Default.Set(StorageKey, json);
        }

        private IReadOnlyList<string> MigrateLegacyCities()
        {
            List<string> cities = new();
            for(int i = 1; Preferences.Default.ContainsKey($"cidade{i}"); i++)
            {
                string city = Preferences.Default.Get($"cidade{i}", string.Empty);

                if (!string.IsNullOrWhiteSpace(city))
                {
                    cities.Add(city);
                }
            }

            SaveCities(cities);

            for(int i=1;Preferences.Default.ContainsKey($"cidade{i}"); i++)
            {
                Preferences.Default.Remove($"cidade{i}");
            }

            return cities;
        }
    }
}
