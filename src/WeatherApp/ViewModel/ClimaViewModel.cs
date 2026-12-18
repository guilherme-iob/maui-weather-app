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

        public ClimaViewModel(IWeatherService weatherService, IDialogService dialogService)
        {
            this.weatherService = weatherService;
            this.dialogService = dialogService;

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

        private async Task CarregarDadosSalvosAsync(CancellationToken cancellationToken)
        {
            Carregando = true;
            ConteudoVisivel = false;

            try
            {
                for (int cont = 1; Preferences.ContainsKey($"cidade{cont}"); cont++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        string cidade = Preferences.Get($"cidade{cont}", "");
                        await AdicionarCidadeAsync(cidade, cancellationToken);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch
                    {
                        Console.WriteLine($"Falha ao carregar cidade {cont}.");
                    }
                }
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

        private async Task<bool> AdicionarCidadeAsync(string? cidade, CancellationToken cancellationToken = default)
        {
            cidade = NormalizarNomeCidade(cidade);

            if (string.IsNullOrWhiteSpace(cidade)) throw new ArgumentException("Informe o nome da cidade.");

            if (ListaCidades.Any(obj => NormalizarNomeCidade(obj.cidade).Equals(cidade, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            WeatherData weather = await weatherService.GetWeatherAsync(cidade, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            ClimaCidade climaCidade = new()
            {
                cidade = cidade
            };

            AplicarDadosClima(climaCidade, weather);
            ListaCidades.Add(climaCidade);

            return true;
        }

        private async Task AdicionarCidade()
        {
            string cidade = NormalizarNomeCidade(CidadeEscolhida);

            try
            {
                if (await AdicionarCidadeAsync(cidade))
                {
                    int index = 1;
                    while (Preferences.ContainsKey($"cidade{index}")) index++;
                    Preferences.Set($"cidade{index}", cidade);
                }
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

            ListaCidades.Remove(climaCidade);

            Preferences.Clear();
            if (ListaCidades.Count > 0)
            {
                int cont = 1;
                foreach (ClimaCidade cidade in ListaCidades)
                {
                    Preferences.Set($"cidade{cont}", NormalizarNomeCidade(cidade.cidade));
                    cont++;
                }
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

        private async Task AtualizarDadosListaCidadesAsync(CancellationToken cancellationToken)
        {

            try
            {
                if (!_citiesLoaded)
                {
                    await CarregarDadosSalvosAsync(cancellationToken);
                    _citiesLoaded = true;
                }

                using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

                while(await timer.WaitForNextTickAsync(cancellationToken))
                {
                    foreach(ClimaCidade cidade in ListaCidades.ToArray())
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        try
                        {
                            await AtualizarDadosCidade(cidade, cancellationToken);
                        }
                        catch(OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                        {
                            throw;
                        }
                        catch
                        {
                            Console.WriteLine($"Falha ao atualizar dados da cidade {cidade.cidade}.");
                        }
                    }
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
