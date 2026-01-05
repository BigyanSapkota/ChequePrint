using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Domain.Entities;

namespace Application.Repository
{
     public interface ICheckRepo
    {
        public Task<ApiResponse<CheckModel>> AddCheck(CheckModel data);
        public Task<ApiResponse<List<CheckModel>>> GetAllChecks();
        public Task<ApiResponse<CheckModel>> GetCheckById(Guid id);
        public Task<ApiResponse<bool>> DeleteCheck(CheckModel entity);
        public Task<ApiResponse<CheckModel>> UpdateCheck(CheckModel data);
        //public Task BulkInsertAsync(List<CheckModel> cheque);
        public void SaveCheckExcel(CheckModel check);
    }
}
