namespace CheckPrintMaui.Pages;

public partial class LogoutPage : ContentPage
{
	public LogoutPage()
	{
		InitializeComponent();
	}


    private void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Remove("auth_token");

        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync("//MainPage");
  
    }



}