using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Models;

namespace WeatherApp.Interfaces
{
    public interface ICityStorageService
    {
        IReadOnlyList<SavedCity> LoadCities();
        void SaveCities(IEnumerable<SavedCity> cities);
    }
}
