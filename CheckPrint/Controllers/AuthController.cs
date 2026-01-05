using Application.DTO;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace CheckPrint.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
       private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(loginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);

                return Ok(new
                {
                    token = result.Token,
                    expiration = result.Expiration
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message);
            }
        }



    }
}
