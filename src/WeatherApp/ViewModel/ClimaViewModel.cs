using AplicativoMAUI.Models;
using AplicativoMAUI.Models.OpenWeatherAPI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Storage;

namespace AplicativoMAUI.ViewModel
{
    public class ClimaViewModel : BaseViewModel
    {
        private OpenWeatherAPIResponse climaResponse;

        public OpenWeatherAPIResponse ClimaResponse
        {
            get { return climaResponse; }
            set
            {
                if (climaResponse != value)
                {
                    climaResponse = value;
                    OnPropertyChanged();
                }
            }
        }

        private string descricao { get; set; }

        public string Descricao
        {
            get { return descricao; }
            set
            {
                if (descricao != value)
                {
                    descricao = value;
                    OnPropertyChanged();
                }
            }
        }

        private string cidadeEscolhida { get; set; }
        public string CidadeEscolhida
        {
            get { return cidadeEscolhida; }
            set
            {
                if (cidadeEscolhida != value)
                {
                    cidadeEscolhida = value;
                    OnPropertyChanged();
                }
            }
        }

        private string imagemClima { get; set; }

        public string ImagemClima
        {
            get { return imagemClima;}
            set
            {
                if(imagemClima != value)
                {
                    imagemClima = value;
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<ClimaCidade> listaCidades;
        public ObservableCollection<ClimaCidade> ListaCidades
        {
            get { return listaCidades; }
            set
            {
                if (listaCidades != value)
                {
                    listaCidades = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AtualizarDadosCommand { get; }

        public ICommand AdicionarCidadeCommand { get; }

        public ICommand RemoverCidadeCommand { get; set; }

        public ICommand AtualizarCidadeCommand { get; set; }

        public ClimaViewModel()
        {
            ListaCidades = new ObservableCollection<ClimaCidade>();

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
            
            bool parar = false;
            int cont = 1;
            while (!parar)
            {
                if (Preferences.ContainsKey($"cidade{cont}"))
                {
                    
                    try
                    {
                        string valor = Preferences.Get($"cidade{cont}", "");
                        await AdicionarCidade(valor);
                        cont++;
                    }
                    catch(Exception ex)
                    {
                        //await App.Current.MainPage.DisplayAlert("Erro", $"Falha ao Adicionar Cidade: \n{ex.Message}", "Ok");
                        //parar = true;
                    }
                    
                }
                else
                {
                    parar = true;
                }
            }

            this.Carregando = false;
            this.ConteudoVisivel = true;
            
        }


        private async Task AtualizarDados()
        {
            //App.Current.MainPage.DisplayAlert("Cidade Escolhida", $"{CidadeEscolhida}", "ok");
            var clima = new Clima();
            try
            {
                ClimaResponse = await clima.obterDados(CidadeEscolhida);
                Descricao = ClimaResponse.weather[0].description;
                ImagemClima = ClimaCidade.getImagemClima(ClimaResponse.weather[0].description);
            }
            catch(Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Erro", $"Falha ao Buscar dados:\n{ex.Message}", "Ok");
            }

        }

        private async Task AdicionarCidade()
        {
            var clima = new Clima();
            try
            {
                if(!ListaCidades.Any(obj => formatarString(obj.cidade).Equals(formatarString(CidadeEscolhida)) ))
                {
                    ClimaResponse = await clima.obterDados(CidadeEscolhida);
                    ClimaCidade climaCidade = new ClimaCidade();

                    climaCidade.cidade = formatarString(CidadeEscolhida);
                    climaCidade.imagem = ClimaCidade.getImagemClima(ClimaResponse.weather[0].description);
                    climaCidade.temperatura = Convert.ToInt32(ClimaResponse.main.temp);
                    climaCidade.descricao = char.ToUpper(ClimaResponse.weather[0].description[0]) + ClimaResponse.weather[0].description.Substring(1);

                    ListaCidades.Add(climaCidade);
                    Preferences.Set($"cidade{ListaCidades.Count}", formatarString(CidadeEscolhida));
                }

            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Erro", $"Falha ao Adicionar Cidade: \nVerifique se a cidade foi digitada corretamente.\n{ex.Message}", "ok");
            }
            finally
            {
                CidadeEscolhida = "";
            }
        }

        private async Task AdicionarCidade(string cidade)
        {
            var clima = new Clima();
            try
            {
                if (!ListaCidades.Any(obj => obj.cidade.ToLower() == cidade.ToLower()))
                {
                    ClimaResponse = await clima.obterDados(cidade);
                    ClimaCidade climaCidade = new ClimaCidade();

                    climaCidade.cidade = formatarString(cidade);
                    climaCidade.imagem = ClimaCidade.getImagemClima(ClimaResponse.weather[0].description);
                    climaCidade.temperatura = Convert.ToInt32(ClimaResponse.main.temp);
                    climaCidade.descricao = char.ToUpper(ClimaResponse.weather[0].description[0]) + ClimaResponse.weather[0].description.Substring(1);

                    ListaCidades.Add(climaCidade);
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Falha ao Adicionar Cidade");
                //await App.Current.MainPage.DisplayAlert("Erro", $"Falha ao Adicionar Cidade: \nVerifique se a cidade foi digitada corretamente.\n{ex.Message}", "ok");
            }
        }

        private async Task RemoverCidade(ClimaCidade climaCidade)
        {
            
            ListaCidades.Remove(climaCidade);

            Preferences.Clear();
            if(ListaCidades.Count > 0)
            {
                int cont = 1;
                foreach(ClimaCidade cidade in ListaCidades)
                {
                    Preferences.Set($"cidade{cont}", formatarString(cidade.cidade));
                    cont++;
                }
            }
        }

        private async Task AtualizarDadosCidade(ClimaCidade climaCidade)
        {
            //await App.Current.MainPage.DisplayAlert("Atualizar", $"{climaCidade.cidade}", "ok");

            var clima = new Clima();

            ClimaResponse = await clima.obterDados(climaCidade.cidade);
            climaCidade.imagem = ClimaCidade.getImagemClima(ClimaResponse.weather[0].description);
            climaCidade.temperatura = Convert.ToInt32(ClimaResponse.main.temp);
            climaCidade.descricao = char.ToUpper(ClimaResponse.weather[0].description[0]) + ClimaResponse.weather[0].description.Substring(1);

        }

        private async void AtualizarDadosListaCidades()
        {
            var clima = new Clima();
            try
            {
                while (true)
                {
                    if (ListaCidades.Count > 0)
                    {
                        foreach (ClimaCidade climaCidade in ListaCidades)
                        {
                            
                            ClimaResponse = await clima.obterDados(climaCidade.cidade);
                            climaCidade.imagem = ClimaCidade.getImagemClima(ClimaResponse.weather[0].description);
                            climaCidade.temperatura = Convert.ToInt32(ClimaResponse.main.temp);
                            climaCidade.descricao = char.ToUpper(ClimaResponse.weather[0].description[0]) + ClimaResponse.weather[0].description.Substring(1);

                            Console.WriteLine("ClimaResponse: " + $"{climaCidade.cidade} - {ClimaCidade.getImagemClima(ClimaResponse.weather[0].description)} - {ClimaResponse.main.temp}");
                            Console.WriteLine("CIDADE: " + $"{climaCidade.cidade} - {climaCidade.imagem} - {climaCidade.temperatura}");
                        }
                    }

                    Thread.Sleep(60000);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("ERRO WHILE: " + ex.ToString());
            }
            
        }

        private string formatarString(string str)
        {
            string retorno = "";

            string[] palavras = str.Split(" ");

            if (palavras.Length > 0)
            {
                foreach (string palavra in palavras)
                {
                    if (palavra.Length > 0)
                    {
                        string palavraFormatada = char.ToUpper(palavra[0]) + palavra.Substring(1).ToLower();

                        retorno += palavraFormatada + " ";
                    }

                }
            }
            return retorno;

        }
    }
}
