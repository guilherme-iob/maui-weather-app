using WeatherApp.Services;
using WeatherApp.ViewModels;

namespace WeatherApp.Views;

public partial class WeatherPage : ContentPage
{
    public WeatherPage(WeatherViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void OnCitySuggestionTapped(object? sender, TappedEventArgs e)
    {
        await CitySearchBar.HideSoftInputAsync(CancellationToken.None);
        CitySearchBar.Unfocus();
    }
}