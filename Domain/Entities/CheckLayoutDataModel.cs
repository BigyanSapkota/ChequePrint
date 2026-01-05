using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
     public class CheckLayoutDataModel
    {
        [Key]
        public Guid Id { get; set; }  

        public string BankName { get; set; }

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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

    }
}
