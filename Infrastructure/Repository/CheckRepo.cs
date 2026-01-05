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
     public class CheckRepo : ICheckRepo
    {
        private readonly ApplicationDbContext _context;
        public CheckRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<CheckModel>> AddCheck(CheckModel data)
        {
            _context.Check.Add(data);
            await _context.SaveChangesAsync();
            return new ApiResponse<CheckModel>
            {
                Data = data,
                Success = true,
                Message = "Check added successfully."
            };
        }

      

        public async Task<ApiResponse<bool>> DeleteCheck(CheckModel entity)
        {                            
            entity.IsActive = false;
            _context.Check.Update(entity);
            await _context.SaveChangesAsync();
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Check deleted successfully."
            };

        }



        public async Task<ApiResponse<List<CheckModel>>> GetAllChecks()
        {
            var data = await _context.Check.Where(a => a.IsActive == true).Include(x => x.Bank ).ToListAsync();
            return new ApiResponse<List<CheckModel>>
            {
                Data = data,
                Success = true,
                Message = "Checks retrieved successfully."
            };
        }

        public async Task<ApiResponse<CheckModel>> GetCheckById(Guid id)
        {
            var data = await _context.Check.Include(x => x.Bank).Where(y => y.Id == id && y.IsActive == true).FirstOrDefaultAsync();
            return new ApiResponse<CheckModel>
            {
                Data = data,
                Success = true,
                Message = "Check Data Retrived"
            };
        }

        public async Task<ApiResponse<CheckModel>> UpdateCheck(CheckModel data)
        {
            _context.Check.Update(data);
            await _context.SaveChangesAsync();
            return new ApiResponse<CheckModel>
            {
                Data = data,
                Success = true,
                Message = "Check Updated"
            };
        }




        //public async Task BulkInsertAsync(List<CheckModel> cheque)
        //{
        //    await _context.Check.AddRangeAsync(cheque);
        //    await _context.SaveChangesAsync();
        //}

        public void SaveCheckExcel(CheckModel check)
        {
            _context.Check.Add(check);
            _context.SaveChanges();
        }
    }
}
