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
     public class PayeeRepo : IPayeeRepo
    {
        private readonly ApplicationDbContext _context;
        public PayeeRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<PayeeModel>> AddPayee(PayeeModel payee)
        {
            _context.Payees.Add(payee);
            await _context.SaveChangesAsync();
            return new ApiResponse<PayeeModel>
            {
                Data = payee,
                Success = true,
                Message = "Payee added successfully."
            };
        }

        public async Task<ApiResponse<bool>> DeletePayee(PayeeModel entity)
        {
            entity.IsActive = false;
            _context.Payees.Update(entity);
            await _context.SaveChangesAsync();
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Check deleted successfully."
            };
        }

        public async Task<List<PayeeModel>> GetAllPayees()
        {
            return await _context.Payees.Where(x=>x.IsActive == true).Include(x => x.Bank).ToListAsync();
        }


        public async Task<ApiResponse<PayeeModel>> GetPayeeById(Guid id)
        {
            var data = await _context.Payees.Where(y => y.Id == id && y.IsActive == true).Include(b => b.Bank).FirstOrDefaultAsync();
            return new ApiResponse<PayeeModel>
            {
                Data = data,
                Success = true,
                Message = "Check Data Retrived"
            };
        }

        public async Task<ApiResponse<PayeeModel>> UpdatePayee(PayeeModel payee)
        {
            _context.Payees.Update(payee);
            await _context.SaveChangesAsync();
            return new ApiResponse<PayeeModel>
            {
                Data = payee,
                Success = true,
                Message = "Check Updated"
            };
        }
    }
}
