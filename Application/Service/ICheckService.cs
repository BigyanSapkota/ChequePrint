using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Microsoft.AspNetCore.Http;

namespace Application.Service
{
     public interface ICheckService
    {
        public Task<ApiResponse<CheckDTO>> AddCheck(CheckDTO dto);
        public Task<ApiResponse<List<CheckDTO>>> GetAllChecks();
        public Task<ApiResponse<CheckDTO>> GetCheckById(Guid id);
        public Task<ApiResponse<bool>> DeleteCheck(Guid id);
        public Task<ApiResponse<CheckDTO>> UpdateCheck(CheckDTO dto);
        //public Task<int> BulkUploadAsync(IFormFile file);
        public Task UploadExcelAsync(IFormFile file);
    }
}
