using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CheckPrintMaui.ViewModel
{
     public partial class LoginVM  : ObservableObject
    {
        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string errorMessage;


        public ICommand LoginCommand { get; }

        private readonly AuthenticateService _authenticateService;
        public LoginVM(AuthenticateService authenticateService)
        {
            _authenticateService = authenticateService;
            LoginCommand = new Command(async () => await LoginAsync());
        }

        public async Task LoginAsync()
        {
            try
            {
                var request = new LoginRequest
                {
                    Username = Username,
                    Password = Password
                };
                var response = await _authenticateService.LoginAsync(request);
                if (response.Token == null)
                {
                    ErrorMessage = "Invalid Email or Password !";
                    return; 
                }
                
                await Shell.Current.GoToAsync("//MainPage");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Login failed: " + ex.Message;
            }
        }


    }
}
