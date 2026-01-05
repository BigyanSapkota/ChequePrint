using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
     public class PayeeModel
    {
        [Key]
        public Guid Id { get; set; }
        public string PayeeName { get; set; }
        public string? Category { get; set; }
        public Guid BankId { get; set; }
        public string BankAccount { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; } = true;

        public Bank Bank { get; set; }
    }

}
