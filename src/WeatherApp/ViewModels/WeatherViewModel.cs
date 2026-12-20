using System.Collections.ObjectModel;
using System.Windows.Input;
using WeatherApp.Core.Interfaces;
using WeatherApp.Interfaces;
using WeatherApp.Core.Models;
using WeatherApp.Models;
using WeatherApp.Core.Helpers;

namespace WeatherApp.ViewModels
{
    public class WeatherViewModel : BaseViewModel
    {
        private readonly IWeatherService _weatherService;
        private readonly IDialogService _dialogService;
        private readonly ICityStorageService _cityStorageService;
        private readonly IGeocodingService _geoCodingService;

        private CancellationTokenSource? _refreshCancellation;
        private Task? _refreshTask;
        private bool _citiesLoaded;

        private readonly SemaphoreSlim _lifecycleLock = new(1,1);
        private readonly SemaphoreSlim _updateLock = new(1,1);

        private string _cityQuery = string.Empty;
        public string CityQuery
        {
            get => _cityQuery;
            set
            {
                value ??= string.Empty;

                if (_cityQuery == value) return;

                SetProperty(ref _cityQuery, value);

                SelectedCity = null;

                _ = SearchCitiesAsync(value);
            }
        }

        public ObservableCollection<CityWeatherItem> Cities { get; } = new();

        private CancellationTokenSource? _citySearchCancellation;
        public ObservableCollection<CityLocation> CitySuggestions { get; } = new();
        private bool _hasCitySeggestions;
        public bool HasCitySuggestions
        {
            get => _hasCitySeggestions;
            set => SetProperty(ref _hasCitySeggestions, value);
        }

        private bool _isAddingCity;

        private CityLocation? _selectedCity;

        public CityLocation? SelectedCity
        {
            get => _selectedCity;
            private set
            {
                SetProperty(ref _selectedCity, value);
                AddCityCommand.ChangeCanExecute();
            }
        }

        private bool _isSearchingCities;

        public bool IsSearchingCities
        {
            get => _isSearchingCities;
            private set => SetProperty(ref _isSearchingCities, value);
        }

        private string _citySearchMessage = string.Empty;

        public string CitySearchMessage
        {
            get => _citySearchMessage;
            private set => SetProperty(ref _citySearchMessage, value);
        }

        public Command AddCityCommand { get; }

        public ICommand RemoveCityCommand { get; }

        public ICommand SelectCityCommand { get; }

        public WeatherViewModel(IWeatherService weatherService, IDialogService dialogService, ICityStorageService cityStorageService, IGeocodingService geoCodingService)
        {
            this._weatherService = weatherService;
            this._dialogService = dialogService;
            this._cityStorageService = cityStorageService;
            this._geoCodingService = geoCodingService;

            AddCityCommand = new Command(async () => await AddCityAsync(), () => _citiesLoaded && !_isAddingCity && SelectedCity is not null);
            RemoveCityCommand = new Command<CityWeatherItem>(async (cityName) => await RemoveCityAsync(cityName));
            SelectCityCommand = new Command<CityLocation>(SelectCity);
        }

        private void LoadSavedCities()
        {
            IsBusy = true;
            IsContentVisible = false;

            try
            {
                foreach (SavedCity savedCity in _cityStorageService.LoadCities())
                {
                    string cityName = savedCity.Location?.Name ?? CityNameNormalizer.Normalize(savedCity.CityName);

                    if (string.IsNullOrWhiteSpace(cityName)) continue;

                    if (savedCity.Location is { } location)
                    {
                        if (Cities.Any(c => c.Location?.Id == location.Id)) continue;
                    }
                    else
                    {
                        if (Cities.Any(c => c.Location is null && c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase))) continue;
                    }

                    Cities.Add(new CityWeatherItem
                    {
                        CityName = cityName,
                        Location = savedCity.Location,
                        Description = "Aguardando atualização...",
                        IconFileName = string.Empty
                    });
                }

                _citiesLoaded = true;
                AddCityCommand.ChangeCanExecute();
            }
            finally
            {
                IsBusy = false;
                IsContentVisible = true;
            }
        }

        private async Task AddCityAsync()
        {
            if (!_citiesLoaded || _isAddingCity || SelectedCity is not { } city) return;

            if (Cities.Any(c => c.Location?.Id == city.Id))
            {
                await _dialogService.ShowAlertAsync("Aviso", "Essa cidade já foi adicionada.");
                return;
            }

            _isAddingCity = true;
            AddCityCommand.ChangeCanExecute();

            try
            {
                WeatherData weather = await _weatherService.GetWeatherAsync(city.Latitude, city.Longitude);

                CityWeatherItem cityWeather = new()
                {
                    CityName = city.Name,
                    Location = city,
                    LocalTime = CityTimeHelper.GetLocalTime(city.TimezoneId, DateTimeOffset.UtcNow)
                };

                ApplyWeatherData(cityWeather, weather);

                _cityStorageService.SaveCities(Cities.Select(c => new SavedCity(c.CityName, c.Location)).Append(new SavedCity(city.Name, city)));

                Cities.Add(cityWeather);

                if (ReferenceEquals(SelectedCity, city))
                {
                    CityQuery = string.Empty;
                }
            }
            catch (Exception)
            {
                await _dialogService.ShowAlertAsync("Erro", "Não foi possível adicionar a cidade.");
            }
            finally
            {
                _isAddingCity = false;
                AddCityCommand.ChangeCanExecute();
            }
        }

        private async Task RemoveCityAsync(CityWeatherItem cityWeather)
        {
            if (!_citiesLoaded || cityWeather is null || !Cities.Contains(cityWeather)) return;

            try
            {
                _cityStorageService.SaveCities(Cities.Where(c => c != cityWeather).Select(c => new SavedCity(c.CityName, c.Location)));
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

                WeatherData weather = cityWeather.Location is { } location
                    ? await _weatherService.GetWeatherAsync(location.Latitude, location.Longitude, cancellationToken)
                    : await _weatherService.GetWeatherAsync(cityWeather.CityName, cancellationToken);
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
                UpdateLocalTimes();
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
            CancelCitySearch();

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

        private async Task SearchCitiesAsync(string query)
        {
            CancelCitySearch();

            if(string.IsNullOrWhiteSpace(query) || query.Trim().Length < 3)
            {
                return;
            }

            using var cancellation = new CancellationTokenSource();
            _citySearchCancellation = cancellation;
            CancellationToken token = cancellation.Token;

            try
            {
                await Task.Delay(200, token);

                IsSearchingCities = true;

                var cities = await _geoCodingService.SearchCitiesAsync(query, token);

                token.ThrowIfCancellationRequested();

                if (!ReferenceEquals(_citySearchCancellation, cancellation)) return;

                foreach (CityLocation city in cities.DistinctBy(c=>c.Id))
                {
                    CitySuggestions.Add(city);
                }

                HasCitySuggestions = CitySuggestions.Count > 0;

                if (!HasCitySuggestions)
                {
                    CitySearchMessage = "Nenhuma cidade encontrada.";
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Pesquisa cancelada devido a uma nova digitação.
            }
            catch (Exception ex)
            {
                if (ReferenceEquals(_citySearchCancellation, cancellation))
                {
                    CitySearchMessage = "Não foi possível pesquisar cidades.";
                }

                System.Diagnostics.Debug.WriteLine($"Falha ao pesquisar cidades: {ex.Message}");
            }
            finally
            {
                if (ReferenceEquals(_citySearchCancellation, cancellation))
                {
                    _citySearchCancellation = null;
                    IsSearchingCities = false;
                }
            }
        }

        private void CancelCitySearch()
        {
            var cancellation = _citySearchCancellation;
            _citySearchCancellation = null;
            cancellation?.Cancel();
            CitySuggestions.Clear();
            HasCitySuggestions = false;
            IsSearchingCities = false;
            CitySearchMessage = string.Empty;
        }

        private void SelectCity(CityLocation? city)
        {
            if (city is null || !CitySuggestions.Contains(city)) return;

            CancelCitySearch();

            string displayName = string.Join(", ", new[] { city.Name, city.Region, city.Country }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            SetProperty(ref _cityQuery, displayName, nameof(CityQuery));

            SelectedCity = city;
        }

        private void UpdateLocalTimes()
        {
            DateTimeOffset utcNow = DateTimeOffset.UtcNow;

            foreach (CityWeatherItem city in Cities)
            {
                city.LocalTime = CityTimeHelper.GetLocalTime(city.Location?.TimezoneId, utcNow);
            }
        }
    }
}
