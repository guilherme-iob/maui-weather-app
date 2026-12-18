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

            this.Carregando = true;
            this.ConteudoVisivel = false;
            CarregarDadosSalvos();

            AtualizarDadosCommand = new Command(async () => await AtualizarDados());
            AdicionarCidadeCommand = new Command(async () => await AdicionarCidade());
            AtualizarCidadeCommand = new Command<ClimaCidade>(async (cidade) => await AtualizarDadosCidade(cidade));
            RemoverCidadeCommand = new Command<ClimaCidade>(async (cidade) => await RemoverCidade(cidade));

            Thread threadAtualizarDadosLista = new Thread(() => AtualizarDadosListaCidades());
            threadAtualizarDadosLista.Start();
        }

        public async void CarregarDadosSalvos()
        {
            try
            {
                for (int cont = 1; Preferences.ContainsKey($"cidade{cont}"); cont++)
                {
                    try
                    {
                        string cidade = Preferences.Get($"cidade{cont}", "");
                        await AdicionarCidadeAsync(cidade);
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

        private async Task<bool> AdicionarCidadeAsync(string? cidade)
        {
            cidade = NormalizarNomeCidade(cidade);

            if (string.IsNullOrWhiteSpace(cidade))
                throw new ArgumentException("Informe o nome da cidade.");

            if (ListaCidades.Any(obj => NormalizarNomeCidade(obj.cidade)
                .Equals(cidade, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            WeatherData weather = await weatherService.GetWeatherAsync(cidade);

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

                    while (Preferences.ContainsKey($"cidade{index}"))
                        index++;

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

        private async Task AtualizarDadosCidade(ClimaCidade climaCidade)
        {
            WeatherData weather = await weatherService.GetWeatherAsync(climaCidade.cidade);
            AplicarDadosClima(climaCidade, weather);
        }

        private async void AtualizarDadosListaCidades()
        {

            try
            {
                while (true)
                {
                    if (ListaCidades.Count > 0)
                    {
                        foreach (ClimaCidade climaCidade in ListaCidades)
                        {

                            await AtualizarDadosCidade(climaCidade);
                        }
                    }

                    Thread.Sleep(60000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERRO WHILE: " + ex.ToString());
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
    }
}
