using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Application.Repository;
using Application.Service;
using Domain.Entities;
using Infrastructure.Repository;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Service
{
     public class BankService : IBankService
    {
        private readonly IBankRepo _bankRepo;
        public BankService(IBankRepo bankRepo)
        {
            _bankRepo = bankRepo;
        }

        public async Task<ApiResponse<BankDTO>> AddBank(BankDTO dto)
        {
          var bankEntity = new Bank
          {
              BankName = dto.BankName,
              IsActive = true
          };
            var result = await _bankRepo.AddBankAsync(bankEntity);
            var bankDTO = new BankDTO
            {
                Id = result.Data.Id,
                BankName = result.Data.BankName,
                IsActive = result.Data.IsActive
            };
            return new ApiResponse<BankDTO>
            {
                Data = bankDTO,
                Message = result.Message,
                Success = result.Success
            };
        }

        public async Task<ApiResponse<bool>> DeleteBankAsync(Guid bankId)
        {
            var data = await _bankRepo.GetBankByIdAsync(bankId);
            if (!data.Success)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = data.Message
                };
            }
            var checkDelete = await _bankRepo.DeleteBankAsync(data.Data);
            return new ApiResponse<bool>
            {
                Success = checkDelete.Success,
                Message = checkDelete.Message
            };
        }




        public async Task<ApiResponse<List<BankDTO>>> GetAllBanks()
        {
            var data = await _bankRepo.GetAllBanksAsync();
            var bankDTOs = data.Data.Select(b => new BankDTO
            {
                Id = b.Id,
                BankName = b.BankName,
            }).ToList();
           return new ApiResponse<List<BankDTO>>
            {
                Data = bankDTOs,
                Message = data.Message,
                Success = data.Success
            };

        }

        public async Task<ApiResponse<BankDTO>> GetBankIdByNameAsync(string bankName)
        {
            var response = await _bankRepo.GetBankIdByNameAsync(bankName);
            var data = new BankDTO
            {
                Id = response.Data.Id,
                BankName = response.Data.BankName,
            };
           return new ApiResponse<BankDTO>
            {
                Data = data,
                Message = response.Message,
                Success = response.Success
            };
        }


        public async Task<ApiResponse<BankDTO>> UpdateBankAsync(BankDTO dto)
        {
            if (dto == null || !dto.Id.HasValue || dto.Id.Value == Guid.Empty)
            {
                return new ApiResponse<BankDTO>
                {
                    Success = false,
                    Message = "Invalid Bank data"
                };
            }

            var existingResponse = await _bankRepo.GetBankByIdAsync(dto.Id.Value);

            if (existingResponse == null || !existingResponse.Success || existingResponse.Data == null)
            {
                return new ApiResponse<BankDTO>
                {
                    Success = false,
                    Message = "Bank not found"
                };
            }

            var existing = existingResponse.Data;

            existing.BankName = dto.BankName;
            var updateResult = await _bankRepo.UpdateBankAsync(existing);

            return new ApiResponse<BankDTO>
            {
                Success = updateResult.Success,
                Message = updateResult.Message ?? "Check updated successfully",
                Data = new BankDTO
                {
                    Id = existing.Id,
                    BankName = existing.BankName,
                }
            };
        }



    }
}
