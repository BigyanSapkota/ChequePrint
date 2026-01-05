using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;

namespace Application.Service
{
     public interface IPayeeService
    {
        Task<ApiResponse<PayeeDTO>> AddPayee(PayeeDTO dto);
        Task<ApiResponse<List<PayeeDTO>>> GetAllPayees();
        Task<ApiResponse<PayeeDTO>> GetPayeeById(Guid id);
        Task<ApiResponse<bool>> DeletePayee(Guid id);
        Task<ApiResponse<PayeeDTO>> UpdatePayee(PayeeDTO dto);

    }
}
