using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WeatherApp.Interfaces;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class CityStorageService : ICityStorageService
    {
        private const string StorageKey = "saved_cities_v2";
        private const string LegacyStorageKey = "saved_cities";

        public IReadOnlyList<SavedCity> LoadCities()
        {
            if (!Preferences.Default.ContainsKey(StorageKey))
            {
                return MigrateLegacyCities();
            }

            string json = Preferences.Default.Get(StorageKey, "[]");

            return JsonSerializer.Deserialize<List<SavedCity>>(json) ?? new();
        }

        public void SaveCities(IEnumerable<SavedCity> cities)
        {
            string json = JsonSerializer.Serialize(cities);
            Preferences.Default.Set(StorageKey, json);
        }

        private IReadOnlyList<SavedCity> MigrateLegacyCities()
        {
            List<string> cityNames = new();
            if (Preferences.Default.ContainsKey(LegacyStorageKey))
            {
                string json = Preferences.Default.Get(LegacyStorageKey, "[]");

                cityNames = JsonSerializer.Deserialize<List<string>>(json) ?? new();
            }
            else
            {
                for (int i = 1; Preferences.Default.ContainsKey($"cidade{i}"); i++)
                {
                    string city = Preferences.Default.Get($"cidade{i}", string.Empty);

                    if (!string.IsNullOrWhiteSpace(city))
                    {
                        cityNames.Add(city);
                    }
                }
            }

            List<SavedCity> cities = cityNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => new SavedCity(name))
                .ToList();

            SaveCities(cities);

            return cities;
        }
    }
}
