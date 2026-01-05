using CheckPrintMaui.Models;

namespace CheckPrintMaui.Service
{
    public class CheckLayoutService
    {
        private readonly ApiService _apiService;

        public CheckLayoutService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<ApiResponse<CheckLayoutDataModel>> SaveLayout(CheckLayoutDataModel data)
        {
            return await _apiService.PostAsync<CheckLayoutDataModel, ApiResponse<CheckLayoutDataModel>>("CheckLayout/Add_Layout", data);
        }



        public async Task<ApiResponse<BankModel>> AddBank(BankModel data)
        {
            return await _apiService.PostAsync<BankModel, ApiResponse<BankModel>>("Bank/Add_Bank", data);
        }



        public async Task<ApiResponse<List<BankModel>>> GetAllBanks()
        {
            return await _apiService.GetAsync<ApiResponse<List<BankModel>>>("Bank/Get_All_Banks");
        }


        //public async Task<ApiResponse<CheckLayoutDataModel>> GetBankLayoutAsync(string bankName)
        //{
        //    return await _apiService.GetAsync<ApiResponse<CheckLayoutDataModel>>("CheckLayout/GetLayoutByBank");

        //}

        public async Task<ApiResponse<CheckLayoutDataModel>> GetLayout(string bankName)
        {
            return await _apiService.GetAsync<ApiResponse<CheckLayoutDataModel>>($"CheckLayout/GetLayoutByBank/{bankName}");
        }


    }
}
