using System.ComponentModel;
using System.Runtime.CompilerServices;
using WeatherApp.Core.Models;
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

        public CityLocation? Location { get; init; }

        public string LocationDetails => 
            Location is null ? 
            string.Empty : 
            string.Join(", ", new[] { Location.Region, Location.Country }.Where(s => !string.IsNullOrWhiteSpace(s)));

        public bool HasLocationDetails => !string.IsNullOrWhiteSpace(LocationDetails);

        private DateTimeOffset? _localTime;

        public DateTimeOffset? LocalTime
        {
            get => _localTime;
            set => SetProperty(ref _localTime, value);
        }
    }
}
