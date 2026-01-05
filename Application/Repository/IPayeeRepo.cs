using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Domain.Entities;

namespace Application.Repository
{
     public interface IPayeeRepo
    {
        Task<ApiResponse<PayeeModel>> AddPayee(PayeeModel payee);
        Task<List<PayeeModel>> GetAllPayees();
        Task<ApiResponse<PayeeModel>> GetPayeeById(Guid id);
        Task<ApiResponse<bool>> DeletePayee(PayeeModel entity);
        Task<ApiResponse<PayeeModel>> UpdatePayee(PayeeModel payee);
    }
}
