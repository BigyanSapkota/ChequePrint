using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Domain.Entities;

namespace Application.Repository
{
    public interface IBankRepo
    {
        Task<ApiResponse<Bank>> AddBankAsync(Bank bank);
        Task<ApiResponse<List<Bank>>> GetAllBanksAsync();
        Task<ApiResponse<Bank>> GetBankByIdAsync(Guid id);
        Task<ApiResponse<Bank>> GetBankIdByNameAsync(string bankName);
        Task<ApiResponse<Bank>> GetBankNameByIdAsync(Guid id);
        Task<ApiResponse<Bank>> UpdateBankAsync(Bank bank);
        Task<ApiResponse<bool>> DeleteBankAsync(Bank entity);
    }
}
