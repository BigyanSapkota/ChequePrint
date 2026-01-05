using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Models;

namespace CheckPrintMaui.Service
{
    public class PayeeService
    {
        private readonly ApiService _apiService;

        public PayeeService(ApiService apiService)
        {
            _apiService = apiService;
        }


        public async Task<ApiResponse<PayeeModel>> AddPayee(PayeeModel model)
        {
            return await _apiService.PostAsync<PayeeModel, ApiResponse<PayeeModel>>("Payee/Add_Payee", model);
        }

        public async Task<ApiResponse<List<PayeeModel>>> GetAllPayee()
        {
            return await _apiService.GetAsync<ApiResponse<List<PayeeModel>>>("Payee/GetAllPayee");
        }


        public async Task<ApiResponse<bool>> SoftDeletePayee(Guid id)
        {
            return await _apiService.PutAsync<object,ApiResponse<bool>>($"Payee/SoftDeletePayee/{id}", null);
        }


    }
}
