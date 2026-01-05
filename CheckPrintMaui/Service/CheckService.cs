using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Models;

namespace CheckPrintMaui.Service
{
     public class CheckService
    {
        private readonly ApiService _apiService;

        public CheckService(ApiService apiService)
        {
            _apiService = apiService;
        }


        public async Task<ApiResponse<CheckModel>> SaveCheck(CheckModel model)
        {
            return await _apiService.PostAsync<CheckModel, ApiResponse<CheckModel>>("Check/AddCheck", model);
        }


        public async Task<ApiResponse<List<CheckModel>>> GetAllChecks()
        {
            return await _apiService.GetAsync<ApiResponse<List<CheckModel>>>("Check/GetAllChecks");
        }


        public async Task<bool> ImportChecksFromFile(FileResult file)
        {
            return await _apiService.UploadFileAsync("Check/ExcelUpload", file);
        }
        



        //public async Task<ApiResponse<bool>> DeleteCheck(Guid id)
        //{
        //    return await _apiService.PutAsync<ApiResponse<bool>>("Check/DeleteCheck/{id}");
        //}


        public async Task<ApiResponse<bool>> SoftDeleteCheck(Guid id)
        {
            return await _apiService.PutAsync<object, ApiResponse<bool>>($"Check/SoftDeleteCheck/{id}", null);
        }



    }
}
