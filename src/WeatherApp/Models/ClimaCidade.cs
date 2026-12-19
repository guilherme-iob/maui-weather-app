using System.ComponentModel;
using System.Runtime.CompilerServices;
using WeatherApp.Helpers;

namespace WeatherApp.Models
{
    public class ClimaCidade : ObservableObject
    {
        public string cidade { get; set; } = string.Empty;

        private string _imagem = string.Empty;

        public string imagem
        {
            get => _imagem;
            set => SetProperty(ref _imagem, value);
        }

        private int? _temperatura;

        public int? temperatura
        {
            get => _temperatura;
            set => SetProperty(ref _temperatura, value);
        }

        private string _descricao = string.Empty;

        public string descricao
        {
            get => _descricao;
            set => SetProperty(ref _descricao, value);
        }
    }
}
