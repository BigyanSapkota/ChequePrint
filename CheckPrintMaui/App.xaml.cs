using CheckPrintMaui.Pages;

namespace CheckPrintMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
            if (IsUserLoggedIn())
            {
                Shell.Current.GoToAsync("//MainTabs");
            }
            else
            {
                Shell.Current.GoToAsync("//Login");
            }
        }


        private bool IsUserLoggedIn()
        {
            return !string.IsNullOrEmpty(
                Preferences.Get("token", string.Empty)
            );
        }


    }
}
