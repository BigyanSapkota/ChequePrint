using Application.DTO;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace CheckPrint.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CheckLayoutController : ControllerBase
    {
        private readonly ICheckLayoutService _checkLayoutService;
        public CheckLayoutController(ICheckLayoutService checkLayoutService)
        {
            _checkLayoutService = checkLayoutService;
        }

        [HttpPost("Add_Layout")]
        public async Task<IActionResult> SaveLayout([FromBody] CheckLayoutDataDTO dto)
        {

            var savedLayout = await _checkLayoutService.SaveLayoutAsync(dto);
            return Ok(savedLayout);
        }


        [HttpGet("GetLayoutByBank/{bankName}")]
        public async Task<IActionResult> GetLayout(string bankName)
        {
            var data = await _checkLayoutService.GetByBankNameAsync(bankName);
            return Ok(data);
        }


    }
}
