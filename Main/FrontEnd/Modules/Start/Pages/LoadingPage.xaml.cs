using BioApp.Main.FrontEnd.Modules.Autentication.Pages;

namespace BioApp.Main.FrontEnd.Modules.Start.Pages;

public partial class LoadingPage : ContentPage
{
	public LoadingPage()
	{
		InitializeComponent();
	}


    protected async override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        await Shell.Current.GoToAsync($"{nameof(LoginPage)}");
    }
}