using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Models;

namespace CheckPrintMaui.Service
{
     public class AuthenticateService
    {
        private readonly ApiService _apiService;

        public AuthenticateService(ApiService apiService)
        {
            _apiService = apiService;
        }


        public async Task<LoginResponse> LoginAsync (LoginRequest request)
        {
            var response = await _apiService.PostAsync<LoginRequest,LoginResponse>("Auth/Login", request);

            Preferences.Set("auth_token", response.Token);
            Preferences.Set("token_expiration", response.Expiration.ToString());
            return response;
        }



    }
}
