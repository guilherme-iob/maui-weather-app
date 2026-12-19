using System.ComponentModel;
using System.Runtime.CompilerServices;
using WeatherApp.Helpers;

namespace WeatherApp.ViewModel
{
    public class BaseViewModel : ObservableObject
    {
        private bool _carregando;
        private bool _conteudoVisivel = true;

        public bool Carregando
        {
            get => _carregando;
            set => SetProperty(ref _carregando, value);
        }

        public bool ConteudoVisivel
        {
            get => _conteudoVisivel;
            set => SetProperty(ref _conteudoVisivel, value);
        }
    }
}
