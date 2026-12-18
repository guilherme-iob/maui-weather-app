using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WeatherApp.Models
{
    public class ClimaCidade : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string cidade { get; set; }

        private string Imagem { get; set; }

        public string imagem
        {
            get { return Imagem; }
            set
            {
                if (Imagem != value)
                {
                    Imagem = value;
                    OnPropertyChanged();
                }
            }
        }

        private int Temperatura { get; set; }

        public int temperatura
        {
            get { return Temperatura; }
            set
            {
                if (Temperatura != value)
                {
                    Temperatura = value;
                    OnPropertyChanged();
                }
            }
        }

        private string Descricao { get; set; }

        public string descricao
        {
            get { return Descricao; }
            set
            {
                if (Descricao != value)
                {
                    Descricao = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
