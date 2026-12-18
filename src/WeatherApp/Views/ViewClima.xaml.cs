using WeatherApp.Services;
using WeatherApp.ViewModel;

namespace WeatherApp.Views;

public partial class ViewClima : ContentPage
{
    private readonly ClimaViewModel viewModel;

    public ViewClima(ClimaViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();


    }
}