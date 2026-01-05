using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;

namespace Application.Service
{
     public interface IBankService
    {
        Task<ApiResponse<BankDTO>> AddBank(BankDTO dto);
        Task<ApiResponse<List<BankDTO>>> GetAllBanks();
        Task<ApiResponse<BankDTO>> GetBankIdByNameAsync(string bankName);
        Task<ApiResponse<BankDTO>> UpdateBankAsync(BankDTO dto);
        Task<ApiResponse<bool>> DeleteBankAsync(Guid bankId);
    }
}
