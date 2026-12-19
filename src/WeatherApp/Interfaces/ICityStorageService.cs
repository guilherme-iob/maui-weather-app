using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Interfaces
{
    public interface ICityStorageService
    {
        IReadOnlyList<string> LoadCities();
        void SaveCities(IEnumerable<string> cities);
    }
}
