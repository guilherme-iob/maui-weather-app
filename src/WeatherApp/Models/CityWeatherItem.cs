using System.ComponentModel;
using System.Runtime.CompilerServices;
using WeatherApp.Helpers;

namespace WeatherApp.Models
{
    public class CityWeatherItem : ObservableObject
    {
        public string CityName { get; set; } = string.Empty;

        private string _iconFileName = string.Empty;

        public string IconFileName
        {
            get => _iconFileName;
            set => SetProperty(ref _iconFileName, value);
        }

        private int? _temperature;

        public int? Temperature
        {
            get => _temperature;
            set => SetProperty(ref _temperature, value);
        }

        private string _description = string.Empty;

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }
    }
}
