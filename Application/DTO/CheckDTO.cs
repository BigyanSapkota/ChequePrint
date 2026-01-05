using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
     public class CheckDTO
    {
        public Guid? Id { get; set; }
        public DateTime Date { get; set; }
        public string? PayeeName { get; set; }
        public string? BankName { get; set; }
        public decimal Amount { get; set; }
        public string? Memo { get; set; }
    }
}
