using System.Collections.ObjectModel;
using System.Windows.Input;
using WeatherApp.Interfaces;
using WeatherApp.Models;
using WeatherApp.Helpers;

namespace WeatherApp.ViewModels
{
    public class WeatherViewModel : BaseViewModel
    {
        private readonly IWeatherService _weatherService;
        private readonly IDialogService _dialogService;
        private readonly ICityStorageService _cityStorageService;

        private CancellationTokenSource? _refreshCancellation;
        private Task? _refreshTask;
        private bool _citiesLoaded;

        private readonly SemaphoreSlim _lifecycleLock = new(1,1);
        private readonly SemaphoreSlim _updateLock = new(1,1);

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private string _cityQuery = string.Empty;
        public string CityQuery
        {
            get => _cityQuery;
            set => SetProperty(ref _cityQuery, value);
        }

        private string _weatherIconFileName = string.Empty;
        public string WeatherIconFileName
        {
            get => _weatherIconFileName;
            set => SetProperty(ref _weatherIconFileName, value);
        }

        public ObservableCollection<CityWeatherItem> Cities { get; } = new();

        public ICommand RefreshWeatherCommand { get; }

        public ICommand AddCityCommand { get; }

        public ICommand RemoveCityCommand { get; }

        public ICommand RefreshCityCommand { get; }

        public WeatherViewModel(IWeatherService weatherService, IDialogService dialogService, ICityStorageService cityStorageService)
        {
            this._weatherService = weatherService;
            this._dialogService = dialogService;
            this._cityStorageService = cityStorageService;

            RefreshWeatherCommand = new Command(async () => await RefreshWeatherAsync());
            AddCityCommand = new Command(async () => await AddCityAsync());
            RemoveCityCommand = new Command<CityWeatherItem>(async (cityName) => await RemoveCityAsync(cityName));

            RefreshCityCommand = new Command<CityWeatherItem>(async cityName =>
            {
                try
                {
                    await RefreshCityAsync(cityName);
                }
                catch
                {
                    await dialogService.ShowAlertAsync("Erro", "Não foi possível atualizar a cidade.");
                }
            });
        }

        private void LoadSavedCities()
        {
            IsBusy = true;
            IsContentVisible = false;

            try
            {
                foreach(string cityName in _cityStorageService.LoadCities())
                {
                    string normalizedName = NormalizeCityName(cityName);
                    if(string.IsNullOrWhiteSpace(normalizedName)) continue;

                    if(Cities.Any(c => c.CityName.Equals(normalizedName, StringComparison.OrdinalIgnoreCase))) continue;

                    Cities.Add(new CityWeatherItem
                    {
                        CityName = normalizedName,
                        Description = "Aguardando atualização...",
                        IconFileName = string.Empty
                    });
                }

                _citiesLoaded = true;
            }
            finally
            {
                IsBusy = false;
                IsContentVisible = true;
            }
        }

        private async Task RefreshWeatherAsync()
        {
            try
            {
                WeatherData weather = await _weatherService.GetWeatherAsync(CityQuery);

                Description = weather.Description;
                WeatherIconFileName = WeatherIconMapper.GetImage(weather);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Falha ao Buscar dados:\n{ex.Message}", "Ok");
            }

        }

        private async Task AddCityAsync()
        {
            string cityName = NormalizeCityName(CityQuery);

            try
            {
                if (!_citiesLoaded) throw new InvalidOperationException();
                if (string.IsNullOrWhiteSpace(cityName)) return;

                if (Cities.Any(c => c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase))) return;

                WeatherData weather = await _weatherService.GetWeatherAsync(cityName);

                if (Cities.Any(c => c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase))) return;

                CityWeatherItem cityWeather = new()
                {
                    CityName = cityName
                };

                ApplyWeatherData(cityWeather, weather);
                _cityStorageService.SaveCities(Cities.Select(c => c.CityName).Append(cityName));
                Cities.Add(cityWeather);

            }
            catch (Exception)
            {
                await _dialogService.ShowAlertAsync("Erro", "Não foi possível adicionar a cidade.");
            }
            finally
            {
                CityQuery = string.Empty;
            }
        }

        private async Task RemoveCityAsync(CityWeatherItem cityWeather)
        {
            if (!_citiesLoaded || cityWeather is null || !Cities.Contains(cityWeather)) return;

            try
            {
                _cityStorageService.SaveCities(Cities.Where(c => c != cityWeather).Select(c => c.CityName));
                Cities.Remove(cityWeather);
            }
            catch (Exception)
            {
                await _dialogService.ShowAlertAsync("Erro", "Não foi possível remover a cidade.");
            }
            
        }

        private async Task RefreshCityAsync(CityWeatherItem? cityWeather, CancellationToken cancellationToken = default)
        {
            if (cityWeather is null) return;

            await _updateLock.WaitAsync(cancellationToken);

            try
            {
                if (!Cities.Contains(cityWeather)) return;

                WeatherData weather = await _weatherService.GetWeatherAsync(cityWeather.CityName, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                if (Cities.Contains(cityWeather))
                {
                    ApplyWeatherData(cityWeather, weather);
                    System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss}] {cityWeather.CityName} atualizada: {weather.Temperature} °C");
                }
                    
            }
            finally
            {
                _updateLock.Release();
            }
        }

        private async Task RefreshAllCitiesAsync(CancellationToken cancellationToken)
        {
            foreach (CityWeatherItem cityName in Cities.ToArray())
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await RefreshCityAsync(cityName, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    if (cityName.Temperature is null) cityName.Description = "Dados indisponíveis";

                    System.Diagnostics.Debug.WriteLine($"Falha ao atualizar dados da cidade {cityName.CityName}.");
                }
            }
        }

        private async Task RunPeriodicUpdatesAsync(CancellationToken cancellationToken)
        {

            try
            {
                if (!_citiesLoaded)
                {
                    LoadSavedCities();
                }

                await RefreshAllCitiesAsync(cancellationToken);

                using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

                while(await timer.WaitForNextTickAsync(cancellationToken))
                {
                    await RefreshAllCitiesAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Atualização cancelada, não é necessário fazer nada.
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Falha ao atualizar dados:\n{ex.Message}", "Ok");
            }

        }

        private static string NormalizeCityName(string? cityName)
        {
            return string.Join(" ", (cityName ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        private static void ApplyWeatherData(CityWeatherItem cityName, WeatherData weather)
        {
            cityName.IconFileName = WeatherIconMapper.GetImage(weather);
            cityName.Temperature = Convert.ToInt32(weather.Temperature);
            cityName.Description = char.ToUpper(weather.Description[0]) + weather.Description[1..];
        }

        public async Task StartUpdatesAsync()
        {
            await _lifecycleLock.WaitAsync();

            try
            {
                if (_refreshTask is { IsCompleted: false }) return;

                _refreshCancellation?.Dispose();
                _refreshCancellation = new CancellationTokenSource();

                _refreshTask = RunPeriodicUpdatesAsync(_refreshCancellation.Token);
            }
            finally
            {
                _lifecycleLock.Release();
            }
        }

        public async Task StopUpdatesAsync()
        {
            await _lifecycleLock.WaitAsync();

            try
            {
                if (_refreshCancellation is null) return;

                _refreshCancellation.Cancel();

                if (_refreshTask is not null) await _refreshTask;

                _refreshCancellation.Dispose();
                _refreshCancellation = null;
                _refreshTask = null;
            }
            finally
            {
                _lifecycleLock.Release();
            }
        }
    }
}
