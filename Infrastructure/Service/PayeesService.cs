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
     public class PayeesService : IPayeeService
    {
        private readonly IPayeeRepo _payeeRepo;
        private readonly IBankRepo _bankRepo;
        public PayeesService(IPayeeRepo payeeRepo, IBankRepo bankRepo)
        {
            _payeeRepo = payeeRepo;
            _bankRepo = bankRepo;
        }

        public async Task<ApiResponse<PayeeDTO>> AddPayee(PayeeDTO dto)
        {
            var bank = await _bankRepo.GetBankIdByNameAsync(dto.BankName);
            if (bank == null)
            {
                return new ApiResponse<PayeeDTO>
                {
                    Data = null,
                    Success = false,
                    Message = "Bank not found."
                };
            }
            var entity = new PayeeModel
            {
                Id = Guid.NewGuid(),
                PayeeName = dto.PayeeName,
                Category = dto.Category,
                BankId = bank.Data.Id,
                BankAccount = dto.BankAccount,
                Address = dto.Address
            };
            var result = await _payeeRepo.AddPayee(entity);
            var bankName = await _bankRepo.GetBankNameByIdAsync(result.Data.BankId);
            return new ApiResponse<PayeeDTO>
            {
                Data = new PayeeDTO
                {
                    Id = result.Data.Id,
                    PayeeName = result.Data.PayeeName,
                    Category = result.Data.Category,
                    BankName = bankName.Data.BankName,
                    BankAccount = result.Data.BankAccount,
                    Address = result.Data.Address
                },
                Message = result.Message,
                Success = result.Success
            };
        }




        public async Task<ApiResponse<bool>> DeletePayee(Guid id)
        {
            var data = await _payeeRepo.GetPayeeById(id);
            if (!data.Success)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = data.Message
                };
            }
            var checkDelete = await _payeeRepo.DeletePayee(data.Data);
            return new ApiResponse<bool>
            {
                Success = checkDelete.Success,
                Message = checkDelete.Message
            };
        }




        public async Task<ApiResponse<List<PayeeDTO>>> GetAllPayees()
        {
            var data = await _payeeRepo.GetAllPayees();

            var dataDto = data.Select(x => new PayeeDTO
            {
                Id = x.Id,
                PayeeName = x.PayeeName,
                Category = x.Category,
                BankName = x.Bank.BankName,
                BankAccount = x.BankAccount,
                Address = x.Address
            }).ToList();


            if (data != null )
            {
                return new ApiResponse<List<PayeeDTO>>
                {
                    Data = dataDto,
                    Success = true,
                    Message = " Data Retrived :"
                };
            }
            return new ApiResponse<List<PayeeDTO>>
            {
                Data = null,
                Message = "Not Found !",
                Success = false
            };
        }

        public async Task<ApiResponse<PayeeDTO>> GetPayeeById(Guid id)
        {
            var data = await _payeeRepo.GetPayeeById(id);
            var dto = new PayeeDTO
            {
             Id = data.Data.Id,
             PayeeName = data.Data.PayeeName,
             Category = data.Data.Category,
             BankName = data.Data.Bank.BankName,
             BankAccount = data.Data.BankAccount,
             Address = data.Data.Address

            };
            if (data.Success)
            {
                return new ApiResponse<PayeeDTO>
                {
                    Data = dto,
                    Success = true,
                    Message = data.Message
                };
            }
            return new ApiResponse<PayeeDTO>
            {
                Success = false,
                Message = data.Message
            };
        }



        public async Task<ApiResponse<PayeeDTO>> UpdatePayee(PayeeDTO dto)
        {
            if (dto == null || dto.Id == Guid.Empty)
            {
                return new ApiResponse<PayeeDTO>
                {
                    Success = false,
                    Message = "Invalid Payee data"
                };
            }

            var existingResponse = await _payeeRepo.GetPayeeById(dto.Id.Value);

            if (existingResponse == null || !existingResponse.Success || existingResponse.Data == null)
            {
                return new ApiResponse<PayeeDTO>
                {
                    Success = false,
                    Message = "Payee not found"
                };
            }

            var existing = existingResponse.Data;

            existing.PayeeName = dto.PayeeName;
            existing.Category = dto.Category;
            existing.BankAccount = dto.BankAccount;
            existing.BankId = (await _bankRepo.GetBankIdByNameAsync(dto.BankName)).Data.Id;
            existing.Address = dto.Address;

            var updateResult = await _payeeRepo.UpdatePayee(existing);

            return new ApiResponse<PayeeDTO>
            {
                Success = updateResult.Success,
                Message = updateResult.Message ?? "Check updated successfully",
                Data = new PayeeDTO
                {
                    Id = existing.Id,
                    PayeeName = existing.PayeeName,
                    Category = existing.Category,
                    BankName = dto.BankName,
                    BankAccount = existing.BankAccount,
                    Address = existing.Address
                }
            };
        }





    }
}
