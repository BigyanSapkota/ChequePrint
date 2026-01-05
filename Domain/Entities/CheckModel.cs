using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
     public class CheckModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Date { get; set; }
        public string? PayeeName { get; set; }
        public Guid? BankId { get; set; }
        public decimal Amount { get;set; }
        public string? Memo { get; set; }
        public bool IsActive { get; set; } = true;

        public Bank? Bank { get; set; }


    }
}
