using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AplicativoMAUI.ViewModel
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool _Carregando { get; set; }

        public bool Carregando
        {
            get { return _Carregando; }
            set
            {
                if (_Carregando != value)
                {
                    _Carregando = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _ConteudoVisivel { get; set; }

        public bool ConteudoVisivel
        {
            get { return _ConteudoVisivel; }
            set
            {
                if (_ConteudoVisivel != value)
                {
                    _ConteudoVisivel = value;
                    OnPropertyChanged();
                }
            }
        }

        public BaseViewModel()
        {
            this._ConteudoVisivel = true;
            this._Carregando = false;
        }
    }
}
