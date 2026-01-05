using Application.DTO;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace CheckPrint.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PayeeController : Controller
    {
        private readonly IPayeeService _payeeService;

        public PayeeController(IPayeeService payeeService)
        {
            _payeeService = payeeService;
        }


        [HttpPost("Add_Payee")]
        public async Task<IActionResult> AddPayee([FromBody] PayeeDTO dto)
        {
            var result = await _payeeService.AddPayee(dto);
            return Ok(new ApiResponse<PayeeDTO>
            {
                Data = result.Data,
                Message = result.Message,
                Success = result.Success
            });
        }

        [HttpGet("GetAllPayee")]
        public async Task<IActionResult> GetAllPayee()
        {
            var result = await _payeeService.GetAllPayees();

            return Ok(new ApiResponse<List<PayeeDTO>>
            {
                Data = result.Data,
                Success = result.Success,
                Message = result.Message
            });
        }



        [HttpGet("GetPayeeById/{id}")]
        public async Task<IActionResult> GetPayeeById(Guid id)
        {
            var result = await _payeeService.GetPayeeById(id);
            return Ok(new ApiResponse<PayeeDTO>
            {
                Data = result.Data,
                Success = result.Success,
                Message = result.Message
            });
        }


        [HttpPut("SoftDeletePayee/{id}")]
        public async Task<IActionResult> DeletePayee(Guid id)
        {
            var result = await _payeeService.DeletePayee(id);
            return Ok(new
            {
                Success = result.Success,
                Message = result.Message
            });
        }



        [HttpPut("UpdatePayee/{id}")]
        public async Task<IActionResult> UpdatePayee(PayeeDTO dto)
        {
            var result = await _payeeService.UpdatePayee(dto);
            return Ok(new ApiResponse<PayeeDTO>
            {
                Data = result.Data,
                Message = result.Message,
                Success = result.Success
            });

        }





        }
}
