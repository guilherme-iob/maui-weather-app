using WeatherApp.ViewModels;

namespace WeatherApp
{
    public partial class App : Application
    {
        private readonly WeatherViewModel viewModel;
        public App(WeatherViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window window = new(new AppShell());

            window.Activated += async (_, _) => await viewModel.StartUpdatesAsync();
            window.Resumed += async (_, _) => await viewModel.StartUpdatesAsync();

            window.Stopped += async (_, _) => await viewModel.StopUpdatesAsync();
            window.Destroying += async (_, _) => await viewModel.StopUpdatesAsync();

            return window;
        }
    }
}
