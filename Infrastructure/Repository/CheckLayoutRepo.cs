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

namespace Infrastructure.Repository
{
     public class CheckLayoutRepo : ICheckLayoutRepo
    {
        private readonly ApplicationDbContext _context;
        public CheckLayoutRepo(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ApiResponse<CheckLayoutDataModel>> AddAsync(CheckLayoutDataModel entity)
        {
            _context.CheckLayoutData.Add(entity);
           await _context.SaveChangesAsync();
           return new ApiResponse<CheckLayoutDataModel>
           {
               Data =  entity,
               Message = "New Check Layout Added Successfully !",
               Success = true
           };
        }

        public async Task<IEnumerable<CheckLayoutDataModel>> GetAllAsync()
        {
           return await _context.CheckLayoutData.Where(x=>x.IsActive == true).ToListAsync();
        }

        public Task<ApiResponse<CheckLayoutDataModel?>> GetByBankCodeAsync(string bankCode)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse<CheckLayoutDataModel>> GetByNameAsync(string bankName)
        {
           var data = await _context.CheckLayoutData.Where(x => x.BankName == bankName && x.IsActive == true).FirstOrDefaultAsync();
              return new ApiResponse<CheckLayoutDataModel>
              {
                Data = data,
                Message = data != null ? "Layout Found !" : "Layout Not Found !",
                Success = data != null
              };

        }

        public async Task<ApiResponse<CheckLayoutDataModel>> UpdateLayoutAsync(CheckLayoutDataModel entity)
        {
            _context.CheckLayoutData.Update(entity);
            await _context.SaveChangesAsync();
            return new ApiResponse<CheckLayoutDataModel>
            {
                Data = entity,
                Message = "Check Layout Updated Successfully !",
                Success = true
            };
        }
    }
}
