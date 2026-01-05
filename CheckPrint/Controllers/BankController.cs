using Application.DTO;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace CheckPrint.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BankController : Controller
    {
        private readonly IBankService _bankService;
        public BankController(IBankService bankService)
        {
            _bankService = bankService;
        }


        [HttpPost("Add_Bank")]
        public async Task<IActionResult> AddBank([FromBody] BankDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid bank data.");
            }
            var savedBank = await _bankService.AddBank(dto);
            if (savedBank.Success)
            {
                return Ok(new ApiResponse<BankDTO>
                {
                    Data = savedBank.Data,
                    Message = savedBank.Message,
                    Success = savedBank.Success
                });
            }
            return BadRequest(savedBank.Message);
        }



        [HttpGet("Get_All_Banks")]
        public async Task<IActionResult> GetAllBanks()
        {
          var banks = await _bankService.GetAllBanks();
            if (banks.Success)
            {
                return Ok(new ApiResponse<List<BankDTO>>
                {
                    Data = banks.Data,
                    Message = banks.Message,
                    Success = banks.Success
                });
            }
            return BadRequest(banks.Message);

        }


        [HttpGet("Get_Bank_Id_By_Name")]
        public async Task<IActionResult> GetBankIdByNameAsync([FromQuery] string bankName)
        {
            var bank = await _bankService.GetBankIdByNameAsync(bankName);
            if (bank != null)
            {
                return Ok(new { Id = bank.Data.Id });
            }
            return NotFound("Bank not found.");
        }




        [HttpPut("UpdateBank/{id}")]
        public async Task<IActionResult> UpdateBank( BankDTO dto)
        {
            var updatedBank = await _bankService.UpdateBankAsync(dto);
            if (updatedBank.Success)
            {
                return Ok(new ApiResponse<BankDTO>
                {
                    Data = updatedBank.Data,
                    Message = updatedBank.Message,
                    Success = updatedBank.Success
                });
            }
            return BadRequest(updatedBank.Message);
        }


        [HttpDelete("SoftDeleteBank/{id}")]
        public async Task<IActionResult> DeleteBank(Guid id)
        {
            var deletedBank = await _bankService.DeleteBankAsync(id);
            if (deletedBank.Success)
            {
                return Ok(new ApiResponse<bool>
                {
                    Data = true,
                    Message = deletedBank.Message,
                    Success = deletedBank.Success
                });
            }
            return BadRequest(deletedBank.Message);


        }




    }
}
