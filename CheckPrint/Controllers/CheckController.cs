using System.Threading.Tasks;
using Application.DTO;
using Application.Service;
using Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Mvc;

namespace CheckPrint.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CheckController : ControllerBase
    {

        private readonly ICheckService _checkService;
        public CheckController(ICheckService checkService)
        {
            _checkService = checkService;
        }


        [HttpPost("AddCheck")]
        public async Task<IActionResult> AddCheck([FromBody] CheckDTO dto)
        {
           
            var addedCheck = await _checkService.AddCheck(dto);
            if (!addedCheck.Success)
            {
                return BadRequest(addedCheck.Message);
            }
            return Ok(addedCheck);
        }


        [HttpGet("GetAllChecks")]
        public async Task<IActionResult> GetAllChecks()
        {
            var data = await _checkService.GetAllChecks();
            return Ok(data);
        }



        [HttpGet("GetCheckById/{id}")]
        public async Task<IActionResult> GetCheckById(Guid id)
        {
            var data = await _checkService.GetCheckById(id);
            return Ok(data);
        }


        [HttpPut("SoftDeleteCheck/{id}")]
        public async Task<IActionResult> DeleteCheck(Guid id)
        {
            var data = await _checkService.DeleteCheck(id);
            return Ok(new
                {
                   Success = data.Success,
                   Message = data.Message
            });
        }


        [HttpPut("UpdateCheck/{id}")]
        public async Task<IActionResult> UpdateCheck(CheckDTO dto)
        {
            var data = await _checkService.UpdateCheck(dto);
            return Ok(data);
        }



        //[HttpPost("BulkUpload")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> BulkUploadAsync([FromForm] IFormFile file)
        //{
        //    var result = await _checkService.BulkUploadAsync(file);
        //    return Ok(new { UploadedRecords = result });

        //}


        //[HttpPost("ExcelUpload")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> UploadExcelFile([FromForm] UploadFileModel model)
        //{
        //      await _checkService.UploadExcelAsync(model.file);
        //    return Ok(new { Message = "Excel file processed successfully." });

        //}



        [HttpPost("ExcelUpload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadExcelFile([FromForm] UploadFileModel dto)
        {
            await _checkService.UploadExcelAsync(dto.file);
            return Ok("Excel uploaded successfully");
        }




    }
}
