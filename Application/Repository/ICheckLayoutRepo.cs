using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Domain.Entities;

namespace Application.Repository
{
     public interface ICheckLayoutRepo
    {
       public Task<ApiResponse<CheckLayoutDataModel>> AddAsync(CheckLayoutDataModel entity);
       public Task<ApiResponse<CheckLayoutDataModel?>> GetByBankCodeAsync(string bankCode);
       public Task<IEnumerable<CheckLayoutDataModel>> GetAllAsync();
       public Task<ApiResponse<CheckLayoutDataModel>> UpdateLayoutAsync(CheckLayoutDataModel entity);
       public Task<ApiResponse<CheckLayoutDataModel>> GetByNameAsync(string bankName);
    }
}
