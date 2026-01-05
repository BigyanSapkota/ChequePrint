using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;

namespace Application.Service
{
     public interface ICheckLayoutService
    {
       public Task<ApiResponse<CheckLayoutDataDTO>> SaveLayoutAsync(CheckLayoutDataDTO dto);
       public Task<ApiResponse<CheckLayoutDataDTO?>> GetLayoutByBankCodeAsync(string bankCode);
       public Task<IEnumerable<CheckLayoutDataDTO>> GetAllLayoutsAsync();
        public Task<ApiResponse<CheckLayoutDataDTO>> GetByBankNameAsync(string bankName);
    }
}
