using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;

namespace Application.Service
{
     public interface IAuthService
    {
        Task<(string Token, DateTime Expiration)> LoginAsync(loginDto dto);
    }
}
