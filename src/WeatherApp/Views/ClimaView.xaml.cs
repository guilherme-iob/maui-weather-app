using AplicativoMAUI.ViewModel;

namespace AplicativoMAUI.Views;

public partial class ClimaView : ContentPage
{
	public ClimaView()
	{
		InitializeComponent();

		//var climaViewModel = new ClimaViewModel();
		//climaViewModel.InicializarAsync();

		//BindingContext = climaViewModel;


		iniciar();
	}

	private async void iniciar()
	{
        Clima c = new Clima();

		string str = c.
    }

}