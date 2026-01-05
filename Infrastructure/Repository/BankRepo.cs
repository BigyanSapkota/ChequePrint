using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Application.Repository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Repository
{
    public class BankRepo : IBankRepo
    {
        private readonly ApplicationDbContext _context;
        public BankRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<Bank>> AddBankAsync(Bank bank)
        {
            _context.Banks.Add(bank);
            await _context.SaveChangesAsync();
            return new ApiResponse<Bank>
            {
                Data = bank,
                Message = "New Bank Added Successfully !",
                Success = true
            };
        }

        public async Task<ApiResponse<bool>> DeleteBankAsync(Bank entity)
        {
            entity.IsActive = false;
            _context.Banks.Update(entity);
            await _context.SaveChangesAsync();
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Bank deleted successfully."
            };
        }



        public async Task<ApiResponse<List<Bank>>> GetAllBanksAsync()
        {
            var data = await _context.Banks.Where(x=> x.IsActive == true).ToListAsync();
            return new ApiResponse<List<Bank>>
            {
                Data = data,
                Message = "Banks Retrieved Successfully !",
                Success = true
            };


        }

        public async Task<ApiResponse<Bank>> GetBankByIdAsync(Guid id)
        {
            var data = await _context.Banks.Where(x => x.Id == id && x.IsActive == true).FirstOrDefaultAsync();
            return new ApiResponse<Bank>
            {
                Data = data,
                Message = data != null ? "Bank Found !" : "Bank Not Found !",
                Success = data != null
            };
        }

        public async Task<ApiResponse<Bank>> GetBankIdByNameAsync(string bankName)
        {
           var data = await _context.Banks
                .Where(b => b.BankName == bankName && b.IsActive == true)
                .FirstOrDefaultAsync();
            return new ApiResponse<Bank>
            {
                Data = data,
                Message = data != null ? "Bank Found !" : "Bank Not Found !",
                Success = data != null
            };

        }

        public async Task<ApiResponse<Bank>> GetBankNameByIdAsync(Guid id)
        {
           var data = await _context.Banks.Where(b => b.Id == id && b.IsActive == true).FirstOrDefaultAsync();
            return new ApiResponse<Bank>
            {
                Data = data,
                Message = data != null ? "Bank Found !" : "Bank Not Found !",
                Success = data != null
            };
        }

        public async Task<ApiResponse<Bank>> UpdateBankAsync(Bank bank)
        {
             _context.Banks.Update(bank);
            await _context.SaveChangesAsync();
            return new ApiResponse<Bank>
            {
                Data = bank,
                Success = true,
                Message = "Bank Data Updated"
            };
        }



    }
}
