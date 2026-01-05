using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckPrintMaui.Models
{
     public class CheckLayoutModel
    {
        public string LayoutName { get; set; }
    }



    public class CheckLayoutDataModel
    {
        public string BankName { get; set; }
        public string BankCode { get; set; }

   
        public double NameX { get; set; }
        public double NameY { get; set; }
        public int NameFontSize { get; set; }


        public double AmountX { get; set; }
        public double AmountY { get; set; }
        public int AmountFontSize { get; set; }

        public double AmountInWordX { get; set; }
        public double AmountInWordY { get; set; }
        public int AmountInWordFontSize { get; set; }

        public double DateX { get; set; }
        public double DateY { get; set; }
        public int DateFontSize { get; set; }

        public double MemoX { get; set; }
        public double MemoY { get; set; }
        public int MemoFontSize { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }    
        public string Message { get; set; }    
        public T Data { get; set; }         
    }


}
