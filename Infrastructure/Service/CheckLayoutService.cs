using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Application.Repository;
using Application.Service;
using Domain.Entities;

namespace Infrastructure.Service
{
     public class CheckLayoutService : ICheckLayoutService
    {
        private readonly ICheckLayoutRepo _checkLayoutRepo;
        public CheckLayoutService(ICheckLayoutRepo checkLayoutRepo)
        {
            _checkLayoutRepo = checkLayoutRepo;
        }

        public Task<IEnumerable<CheckLayoutDataDTO>> GetAllLayoutsAsync()
        {
            throw new NotImplementedException();

        }

        public async Task<ApiResponse<CheckLayoutDataDTO>> GetByBankNameAsync(string bankName)
        {
            var data = await _checkLayoutRepo.GetByNameAsync(bankName);
            if (data.Data != null)
            {
                return new ApiResponse<CheckLayoutDataDTO>
                {
                    Success = true,
                    Message = "Layouts",
                    Data = new CheckLayoutDataDTO
                    {
                        BankName = data.Data.BankName,
                        NameX = data.Data.NameX,
                        NameY = data.Data.NameY,
                        NameFontSize = data.Data.NameFontSize,
                        AmountX = data.Data.AmountX,
                        AmountY = data.Data.AmountY,
                        AmountFontSize = data.Data.AmountFontSize,
                        AmountInWordX = data.Data.AmountInWordX,
                        AmountInWordY = data.Data.AmountInWordY,
                        AmountInWordFontSize = data.Data.AmountFontSize,
                        DateX = data.Data.DateX,
                        DateY = data.Data.DateY,
                        DateFontSize = data.Data.DateFontSize,
                        MemoX = data.Data.MemoX,
                        MemoY = data.Data.MemoY,
                        MemoFontSize = data.Data.MemoFontSize,
                        CreatedAt = data.Data.CreatedAt
                    }
                };
            }

            return new ApiResponse<CheckLayoutDataDTO>
            { 
              Success = true,
              Message = "Layouts",
              Data = new CheckLayoutDataDTO
              {
                  BankName = bankName,
                  NameX = 0.15,
                  NameY = 0.20,
                  NameFontSize = 12,
                  AmountX = 0.70,
                  AmountY = 0.33,
                  AmountFontSize = 12,
                  AmountInWordX = 0.40,
                  AmountInWordY = 0.48,
                  AmountInWordFontSize = 12,
                  DateX = 0.70,
                  DateY = 0.15,
                  DateFontSize = 12,
                  MemoX = 0.25,
                  MemoY = 0.65,
                  MemoFontSize = 12,
              }
            };

        }


        public Task<ApiResponse<CheckLayoutDataDTO?>> GetLayoutByBankCodeAsync(string bankCode)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse<CheckLayoutDataDTO>> SaveLayoutAsync(CheckLayoutDataDTO dto)
        {
            ApiResponse<CheckLayoutDataModel>  savedData;
            var existingBank = await _checkLayoutRepo.GetByNameAsync(dto.BankName);
            if (existingBank.Data == null)
            {
                var data = new CheckLayoutDataModel
                {
                    BankName = dto.BankName,
                    NameX = dto.NameX,
                    NameY = dto.NameY,
                    NameFontSize = dto.NameFontSize,
                    AmountX = dto.AmountX,
                    AmountY = dto.AmountY,
                    AmountFontSize = dto.AmountFontSize,
                    AmountInWordX = dto.AmountInWordX,
                    AmountInWordY = dto.AmountInWordY,
                    AmountInWordFontSize = dto.AmountFontSize,
                    DateX = dto.DateX,
                    DateY = dto.DateY,
                    DateFontSize = dto.DateFontSize,
                    MemoX = dto.MemoX,
                    MemoY = dto.MemoY,
                    MemoFontSize = dto.MemoFontSize
                };

                 savedData = await _checkLayoutRepo.AddAsync(data);
            }
            else
            {
                //existingBank.BankName = dto.BankName;
                existingBank.Data.NameX = dto.NameX;
                existingBank.Data.NameY = dto.NameY;
                existingBank.Data.NameFontSize = dto.NameFontSize;
                existingBank.Data.AmountX = dto.AmountX;
                existingBank.Data.AmountY = dto.AmountY;
                existingBank.Data.AmountFontSize = dto.AmountFontSize;
                existingBank.Data.AmountInWordX = dto.AmountInWordX;
                existingBank.Data.AmountInWordY = dto.AmountInWordY;
                existingBank.Data.AmountInWordFontSize = dto.AmountInWordFontSize;
                existingBank.Data.DateX = dto.DateX;
                existingBank.Data.DateY = dto.DateY;
                existingBank.Data.DateFontSize = dto.DateFontSize;
                existingBank.Data.MemoX = dto.MemoX;
                existingBank.Data.MemoY = dto.MemoY;
                existingBank.Data.MemoFontSize = dto.MemoFontSize;

                savedData = await _checkLayoutRepo.UpdateLayoutAsync(existingBank.Data);
            }

            return new ApiResponse<CheckLayoutDataDTO>
            {
                Success = true,
                Message = "Layout Saved Successfully !",
                Data = new CheckLayoutDataDTO
                {
                    BankName = savedData.Data.BankName,
                    NameX = savedData.Data.NameX,
                    NameY = savedData.Data.NameY,
                    NameFontSize = savedData.Data.NameFontSize,
                    AmountX = savedData.Data.AmountX,
                    AmountY = savedData.Data.AmountY,
                    AmountFontSize = savedData.Data.AmountFontSize,
                    AmountInWordX = savedData.Data.AmountInWordX,
                    AmountInWordY = savedData.Data.AmountInWordY,
                    AmountInWordFontSize = savedData.Data.AmountFontSize,
                    DateX = savedData.Data.DateX,
                    DateY = savedData.Data.DateY,
                    DateFontSize = savedData.Data.DateFontSize,
                    MemoX = savedData.Data.MemoX,
                    MemoY = savedData.Data.MemoY,
                    MemoFontSize = savedData.Data.MemoFontSize,
                    CreatedAt = savedData.Data.CreatedAt
                }
            };
        }

    }
}
