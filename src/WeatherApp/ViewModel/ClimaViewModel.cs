using System.Collections.ObjectModel;
using System.Windows.Input;
using WeatherApp.Interfaces;
using WeatherApp.Models;
using WeatherApp.Helpers;

namespace WeatherApp.ViewModel
{
    public class ClimaViewModel : BaseViewModel
    {
        private readonly IWeatherService weatherService;
        private readonly IDialogService dialogService;
        private readonly ICityStorageService cityStorageService;

        private CancellationTokenSource? _refreshCancellation;
        private Task? _refreshTask;
        private bool _citiesLoaded;

        private readonly SemaphoreSlim _lifecycleLock = new(1,1);
        private readonly SemaphoreSlim _updateLock = new(1,1);

        private string _descricao = string.Empty;
        public string Descricao
        {
            get => _descricao;
            set => SetProperty(ref _descricao, value);
        }

        private string _cidadeEscolhida = string.Empty;
        public string CidadeEscolhida
        {
            get => _cidadeEscolhida;
            set => SetProperty(ref _cidadeEscolhida, value);
        }

        private string _imagemClima = string.Empty;
        public string ImagemClima
        {
            get => _imagemClima;
            set => SetProperty(ref _imagemClima, value);
        }

        public ObservableCollection<ClimaCidade> ListaCidades { get; } = new();

        public ICommand AtualizarDadosCommand { get; }

        public ICommand AdicionarCidadeCommand { get; }

        public ICommand RemoverCidadeCommand { get; }

        public ICommand AtualizarCidadeCommand { get; }

        public ClimaViewModel(IWeatherService weatherService, IDialogService dialogService, ICityStorageService cityStorageService)
        {
            this.weatherService = weatherService;
            this.dialogService = dialogService;
            this.cityStorageService = cityStorageService;

            AtualizarDadosCommand = new Command(async () => await AtualizarDados());
            AdicionarCidadeCommand = new Command(async () => await AdicionarCidade());
            RemoverCidadeCommand = new Command<ClimaCidade>(async (cidade) => await RemoverCidade(cidade));

            AtualizarCidadeCommand = new Command<ClimaCidade>(async cidade =>
            {
                try
                {
                    await AtualizarDadosCidade(cidade);
                }
                catch
                {
                    await dialogService.ShowAlertAsync("Erro", "Não foi possível atualizar a cidade.");
                }
            });
        }

        private void CarregarDadosSalvos()
        {
            Carregando = true;
            ConteudoVisivel = false;

            try
            {
                foreach(string cidade in cityStorageService.LoadCities())
                {
                    string nome = NormalizarNomeCidade(cidade);
                    if(string.IsNullOrWhiteSpace(nome)) continue;

                    if(ListaCidades.Any(c => c.cidade.Equals(nome, StringComparison.OrdinalIgnoreCase))) continue;

                    ListaCidades.Add(new ClimaCidade
                    {
                        cidade = nome,
                        descricao = "Aguardando atualização...",
                        imagem = string.Empty
                    });
                }

                _citiesLoaded = true;
            }
            finally
            {
                Carregando = false;
                ConteudoVisivel = true;
            }
        }

        private async Task AtualizarDados()
        {
            try
            {
                WeatherData weather = await weatherService.GetWeatherAsync(CidadeEscolhida);

                Descricao = weather.Description;
                ImagemClima = WeatherIconMapper.GetImage(weather);
            }
            catch (Exception ex)
            {
                await dialogService.ShowAlertAsync("Erro", $"Falha ao Buscar dados:\n{ex.Message}", "Ok");
            }

        }

        private async Task AdicionarCidade()
        {
            string cidade = NormalizarNomeCidade(CidadeEscolhida);

            try
            {
                if (!_citiesLoaded) throw new InvalidOperationException();
                if (string.IsNullOrWhiteSpace(cidade)) return;

                if (ListaCidades.Any(c => c.cidade.Equals(cidade, StringComparison.OrdinalIgnoreCase))) return;

                WeatherData weather = await weatherService.GetWeatherAsync(cidade);

                if (ListaCidades.Any(c => c.cidade.Equals(cidade, StringComparison.OrdinalIgnoreCase))) return;

                ClimaCidade climaCidade = new()
                {
                    cidade = cidade
                };

                AplicarDadosClima(climaCidade, weather);
                cityStorageService.SaveCities(ListaCidades.Select(c => c.cidade).Append(cidade));
                ListaCidades.Add(climaCidade);

            }
            catch (Exception)
            {
                await dialogService.ShowAlertAsync("Erro", "Não foi possível adicionar a cidade.");
            }
            finally
            {
                CidadeEscolhida = string.Empty;
            }
        }

        private async Task RemoverCidade(ClimaCidade climaCidade)
        {
            if (!_citiesLoaded || climaCidade is null || !ListaCidades.Contains(climaCidade)) return;

            try
            {
                cityStorageService.SaveCities(ListaCidades.Where(c => c != climaCidade).Select(c => c.cidade));
                ListaCidades.Remove(climaCidade);
            }
            catch (Exception)
            {
                await dialogService.ShowAlertAsync("Erro", "Não foi possível remover a cidade.");
            }
            
        }

        private async Task AtualizarDadosCidade(ClimaCidade? climaCidade, CancellationToken cancellationToken = default)
        {
            if (climaCidade is null) return;

            await _updateLock.WaitAsync(cancellationToken);

            try
            {
                if (!ListaCidades.Contains(climaCidade)) return;

                WeatherData weather = await weatherService.GetWeatherAsync(climaCidade.cidade, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                if (ListaCidades.Contains(climaCidade))
                {
                    AplicarDadosClima(climaCidade, weather);
                    System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss}] {climaCidade.cidade} atualizada: {weather.Temperature} °C");
                }
                    
            }
            finally
            {
                _updateLock.Release();
            }
        }

        private async Task AtualizarTodasCidadesAsync(CancellationToken cancellationToken)
        {
            foreach (ClimaCidade cidade in ListaCidades.ToArray())
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await AtualizarDadosCidade(cidade, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    if (cidade.temperatura is null) cidade.descricao = "Dados indisponíveis";

                    System.Diagnostics.Debug.WriteLine($"Falha ao atualizar dados da cidade {cidade.cidade}.");
                }
            }
        }

        private async Task AtualizarDadosListaCidadesAsync(CancellationToken cancellationToken)
        {

            try
            {
                if (!_citiesLoaded)
                {
                    CarregarDadosSalvos();
                }

                await AtualizarTodasCidadesAsync(cancellationToken);

                using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

                while(await timer.WaitForNextTickAsync(cancellationToken))
                {
                    await AtualizarTodasCidadesAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Atualização cancelada, não é necessário fazer nada.
            }
            catch (Exception ex)
            {
                await dialogService.ShowAlertAsync("Erro", $"Falha ao atualizar dados:\n{ex.Message}", "Ok");
            }

        }

        private static string NormalizarNomeCidade(string? cidade)
        {
            return string.Join(" ", (cidade ?? string.Empty)
                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        private static void AplicarDadosClima(ClimaCidade cidade, WeatherData weather)
        {
            cidade.imagem = WeatherIconMapper.GetImage(weather);
            cidade.temperatura = Convert.ToInt32(weather.Temperature);
            cidade.descricao = char.ToUpper(weather.Description[0]) + weather.Description[1..];
        }

        public async Task StartUpdatesAsync()
        {
            await _lifecycleLock.WaitAsync();

            try
            {
                if (_refreshTask is { IsCompleted: false }) return;

                _refreshCancellation?.Dispose();
                _refreshCancellation = new CancellationTokenSource();

                _refreshTask = AtualizarDadosListaCidadesAsync(_refreshCancellation.Token);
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
