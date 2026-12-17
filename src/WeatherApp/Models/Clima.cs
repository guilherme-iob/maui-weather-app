using AplicativoMAUI.Models.OpenWeatherAPI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Configuration;

namespace AplicativoMAUI.Models
{
    public class Clima
    {
        private static readonly HttpClient clientHTTP = new HttpClient();

        public async Task<OpenWeatherAPIResponse> obterDados(string nomeCidade)
        {
            string apiKey = await ApiConfiguration.GetOpenWeatherApiKeyAsync();
            try
            {
                if(nomeCidade != null)
                {
                    if (!nomeCidade.Equals(""))
                    {
                        //var (latitude, longitude) = await obterCoordenadasDaCidade(nomeCidade);
                        //App.Current.MainPage.DisplayAlert("a", $"https://api.openweathermap.org/data/2.5/weather?q={nomeCidade}&appid={apiKey}&units=metric&lang=pt", "ok");
                        string respostaString = await RealizarRequisicao($"https://api.openweathermap.org/data/2.5/weather?q={nomeCidade}&appid={apiKey}&units=metric&lang=pt");
                        //App.Current.MainPage.DisplayAlert("a",respostaString, "ok");


                        OpenWeatherAPIResponse response = JsonSerializer.Deserialize<OpenWeatherAPIResponse>(respostaString);

                        return response;
                    }
                    else
                    {
                        throw new Exception("Nome de Cidade Inválido");
                    }
                }
                else
                {
                    throw new Exception("Nome de Cidade Inválido");
                }
                
                
            }
            catch(Exception ex)
            {
                throw new Exception("Falha ao buscar dados da cidade desejada.");
            }
        }

        private async Task<string> RealizarRequisicao(string url)
        {
            try
            {
                HttpResponseMessage respostaMensagem = await clientHTTP.GetAsync(url);
                respostaMensagem.EnsureSuccessStatusCode();

                string respostaBody = await respostaMensagem.Content.ReadAsStringAsync();
                return respostaBody;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        //private async Task<(double latitude, double longitude)> obterCoordenadasDaCidade(string cidade)
        //{
        //    string url = $"https://api.openweathermap.org/geo/1.0/direct?q={cidade}&limit=1&appid={apiKey}";

        //    HttpResponseMessage response = await clientHTTP.GetAsync(url);
        //    response.EnsureSuccessStatusCode();
        //    string responseBody = await response.Content.ReadAsStringAsync();

        //    var resultado = JsonSerializer.Deserialize<List<Cidade>>(responseBody);

        //    return (resultado[0].latitude, resultado[0].longitude);
        //}
    }
}
