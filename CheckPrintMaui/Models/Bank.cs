using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace CheckPrintMaui.Models
{
     public class Bank
    {
    }


    public class CheckData
    {
        public int LayoutId { get; set; } 
        public string PayToName { get; set; }
        public string AmountInWord { get; set; }
        public double AmountInNumber { get; set; }
        public string Date { get; set; }

    }


    public class CheckField
    {
        public int LayoutId { get; set; }
        public string FieldName { get; set; } // e.g., "PayToName", "AmountInWord", "AmountInNumber", "Date"
        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public double FontSize { get; set; } = 12;
        public string FontName { get; set; } = "Arial";
    }


    public class CheckLayout
    {
        public int BankId { get; set; }
    }



}
