using WeatherApp.Services;
using WeatherApp.ViewModel;

namespace WeatherApp.Views;

public partial class ViewClima : ContentPage
{
    private readonly ClimaViewModel viewModel;

    public ViewClima()
    {
        InitializeComponent();
        viewModel = new ClimaViewModel(new WeatherService());
        BindingContext = viewModel;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();


    }
}