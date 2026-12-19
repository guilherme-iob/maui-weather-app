using System.ComponentModel;
using System.Runtime.CompilerServices;
using WeatherApp.Helpers;

namespace WeatherApp.ViewModels
{
    public class BaseViewModel : ObservableObject
    {
        private bool _isBusy;
        private bool _isContentVisible = true;

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public bool IsContentVisible
        {
            get => _isContentVisible;
            set => SetProperty(ref _isContentVisible, value);
        }
    }
}
