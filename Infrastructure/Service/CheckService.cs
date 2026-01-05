using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Application.Repository;
using Application.Service;
using Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;


namespace Infrastructure.Service
{
     public class CheckService : ICheckService
    {
        private readonly ICheckRepo _checkRepo;
        private readonly IBankRepo _bankRepo;

        public CheckService(ICheckRepo checkRepo,IBankRepo bankRepo)
        {
            _checkRepo = checkRepo;
            _bankRepo = bankRepo;
        }

        public async Task<ApiResponse<CheckDTO>> AddCheck(CheckDTO dto)
        {
            if (dto.Id == null || dto.Id == Guid.Empty)
            {

                var bank = await _bankRepo.GetBankIdByNameAsync(dto.BankName);
                if (bank == null)
                {
                    return new ApiResponse<CheckDTO>
                    {
                        Data = null,
                        Success = false,
                        Message = $"Bank with name '{dto.BankName}' not found."
                    };
                }

                var data = new CheckModel
                {
                    Id = Guid.NewGuid(),
                    Date = dto.Date,
                    PayeeName = dto.PayeeName,
                    BankId = bank.Data.Id,
                    Amount = dto.Amount,
                    Memo = dto.Memo
                };
                var result = await _checkRepo.AddCheck(data);
                var resultName = await _bankRepo.GetBankNameByIdAsync(result.Data.BankId ?? Guid.Empty);
                return new ApiResponse<CheckDTO>
                {
                    Data = new CheckDTO
                    {
                        Id = result.Data.Id,
                        Date = result.Data.Date,
                        PayeeName = result.Data.PayeeName,
                        BankName = resultName.Data.BankName,
                        Amount = result.Data.Amount,
                        Memo = result.Data.Memo
                    },
                    Success = result.Success,
                    Message = result.Message
                };
            }
            else
            {
                return await UpdateCheck(dto);
            }
        }



        public async Task<ApiResponse<bool>> DeleteCheck(Guid id)
        {
            var data = await _checkRepo.GetCheckById(id);
            if (!data.Success)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = data.Message
                };
            }
            var checkDelete = await _checkRepo.DeleteCheck(data.Data);
            return new ApiResponse<bool>
            {
                Success = checkDelete.Success,
                Message = checkDelete.Message
            };

        }



        public async Task<ApiResponse<List<CheckDTO>>> GetAllChecks()
        {
            var data = await _checkRepo.GetAllChecks();
            return new ApiResponse<List<CheckDTO>>
            {
                Data = data.Data.Select(c => new CheckDTO
                {
                    Id = c.Id,
                    Date = c.Date,
                    PayeeName = c.PayeeName,
                    BankName = c.Bank?.BankName,
                    Amount = c.Amount,
                    Memo = c.Memo
                }).ToList(),
                Success = data.Success,
                Message = data.Message
            };
        }

        public async Task<ApiResponse<CheckDTO>> GetCheckById(Guid id)
        {
            var data = await _checkRepo.GetCheckById(id);
            var dto = new CheckDTO
            {
                Id = data.Data.BankId,
                Date = data.Data.Date,
                PayeeName = data.Data.PayeeName,
                BankName = data.Data.Bank.BankName,
                Amount = data.Data.Amount,
                Memo = data.Data.Memo
            };
            if(data.Success )
            {
                return new ApiResponse<CheckDTO>
                {
                    Data = dto,
                    Success = true,
                    Message = data.Message
                };
            }
            return new ApiResponse<CheckDTO>
            {
                Success = false,
                Message = data.Message
            };
        }

        public async Task<ApiResponse<CheckDTO>> UpdateCheck(CheckDTO data)
        {
            if (data == null || data.Id == null || data.Id == Guid.Empty)
            {
                return new ApiResponse<CheckDTO>
                {
                    Success = false,
                    Message = "Invalid check data"
                };
            }

            var existingResponse = await _checkRepo.GetCheckById(data.Id.Value);

            if (existingResponse == null || !existingResponse.Success || existingResponse.Data == null)
            {
                return new ApiResponse<CheckDTO>
                {
                    Success = false,
                    Message = "Check not found"
                };
            }

            var existing = existingResponse.Data;

            existing.PayeeName = data.PayeeName;
            existing.Amount = data.Amount;
            existing.Date = data.Date;
            existing.Memo = data.Memo;

            var updateResult = await _checkRepo.UpdateCheck(existing);

            return new ApiResponse<CheckDTO>
            {
                Success = updateResult.Success,
                Message = updateResult.Message ?? "Check updated successfully",
                Data = new CheckDTO
                {
                    Id = existing.Id,
                    Date = existing.Date,
                    PayeeName = existing.PayeeName,
                    BankName = data.BankName, 
                    Amount = existing.Amount,
                    Memo = existing.Memo
                }
            };
        }






        public async Task UploadExcelAsync(IFormFile file)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            if (file == null || file.Length == 0)
                throw new Exception("No file uploaded");

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (extension != ".xls" && extension != ".xlsx" && extension != ".csv")
                throw new Exception("Only Excel (.xls, .xlsx) or CSV (.csv) files are allowed");

            var uploadedFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadedFolder))
                Directory.CreateDirectory(uploadedFolder);

            var filePath = Path.Combine(uploadedFolder, file.FileName);

            // Save file
            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }

            // ---------------- CSV HANDLING ----------------
            if (extension == ".csv")
            {
                await ReadCsvAsync(filePath);
                return;
            }

            // ---------------- EXCEL HANDLING ----------------
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);

            using IExcelDataReader reader =
                extension == ".xls"
                    ? ExcelReaderFactory.CreateBinaryReader(stream)
                    : ExcelReaderFactory.CreateOpenXmlReader(stream);

            bool headerSkipped = false;

            do
            {
                while (reader.Read())
                {
                    if (!headerSkipped)
                    {
                        headerSkipped = true;
                        continue;
                    }

                    if (reader.GetValue(1) == null)
                        continue;

                    var bankName = reader.GetValue(2)?.ToString();
                    if (string.IsNullOrWhiteSpace(bankName))
                        throw new Exception("Bank name is missing");

                    var bankResult = await _bankRepo.GetBankIdByNameAsync(bankName);
                    if (bankResult?.Data == null)
                        throw new Exception($"Bank not found: {bankName}");

                    var rawDate = Convert.ToDateTime(reader.GetValue(0));
                    var dateUtc = DateTime.SpecifyKind(rawDate, DateTimeKind.Utc);
                    var check = new CheckModel
                    {
                        Date = dateUtc,
                        PayeeName = reader.GetValue(1)?.ToString(),
                        BankId = bankResult.Data.Id,
                        Amount = Convert.ToDecimal(reader.GetValue(3)),
                        Memo = reader.FieldCount > 4 ? reader.GetValue(4)?.ToString() : null
                    };

                    _checkRepo.SaveCheckExcel(check);
                }
            }
            while (reader.NextResult());
        }




        private async Task ReadCsvAsync(string filePath)
        {
            using var reader = new StreamReader(filePath);

            bool headerSkipped = false;

            while (!reader.EndOfStream)
            {
                //Date,PayeeName,BankName,Amount,Memo
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (!headerSkipped)
                {
                    headerSkipped = true;
                    continue;
                }

                var columns = line.Split(',');

                var bankName = columns[2];
                var bankResult = await _bankRepo.GetBankIdByNameAsync(bankName);

                if (bankResult?.Data == null)
                    throw new Exception($"Bank not found: {bankName}");

                var rawDate = DateTime.Parse(columns[0]);
                var dateUtc = DateTime.SpecifyKind(rawDate, DateTimeKind.Utc);
                var check = new CheckModel
                {
                    Date = dateUtc,
                    PayeeName = columns[1],
                    BankId = bankResult.Data.Id,
                    Amount = decimal.Parse(columns[3]),
                    Memo = columns.Length > 4 ? columns[4] : null
                };

                _checkRepo.SaveCheckExcel(check);
            }
        }






        //public async Task UploadExcelAsync(IFormFile file)
        //{
        //    System.Text.Encoding.RegisterProvider( System.Text.CodePagesEncodingProvider.Instance);

        //    if (file == null || file.Length == 0)
        //        throw new Exception("No file uploaded");

        //    var uploadedFolder = $"{Directory.GetCurrentDirectory()}\\Uploads";
        //    if (!Directory.Exists(uploadedFolder))
        //    {
        //        Directory.CreateDirectory(uploadedFolder);
        //    }

        //    var filePath = Path.Combine(uploadedFolder, file.FileName);

        //    // Save file
        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //       await file.CopyToAsync(stream);
        //    }

        //    // Read Excel
        //    using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
        //    using (var reader = ExcelReaderFactory.CreateReader(stream))
        //    {
        //        bool headerSkipped = false;

        //        do
        //        {
        //            while (reader.Read())
        //            {
        //                if (!headerSkipped)
        //                {
        //                    headerSkipped = true;
        //                    continue;
        //                }

        //                var check = new CheckModel
        //                {
        //                    Date = reader.GetDateTime(1),
        //                    PayeeName = reader.GetString(2),
        //                    BankId = (await _bankRepo.GetBankIdByNameAsync( reader.GetString(3))).Data.Id,
        //                    Amount = Convert.ToDecimal(reader.GetDouble(4)),
        //                    Memo = reader.GetString(5)
        //                };

        //                 _checkRepo.SaveCheckExcel(check);
        //            }
        //        }
        //        while (reader.NextResult());
        //    }
        //}


    }

}
