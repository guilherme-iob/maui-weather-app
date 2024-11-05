using AplicativoMAUI.Models;
using AplicativoMAUI.ViewModel;

namespace AplicativoMAUI.Views;

public partial class ViewClima : ContentPage
{
    private readonly ClimaViewModel viewModel;

    public ViewClima()
	{
		InitializeComponent();
        viewModel = new ClimaViewModel();
        BindingContext = viewModel;
        
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        
    }
}