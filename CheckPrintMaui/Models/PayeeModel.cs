using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls.Internals;

namespace CheckPrintMaui.Models
{
     public class PayeeModel
    {
      public Guid Id { get; set; }
      public string PayeeName { get; set; }
      public string Category { get; set; }
      public string BankName { get; set; }
      public string BankAccount { get; set; }
      public string Address { get; set; }

    }
}
