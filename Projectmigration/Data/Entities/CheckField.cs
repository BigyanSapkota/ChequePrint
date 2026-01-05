using Microsoft.EntityFrameworkCore;
using SQLite;
using PrimaryKeyAttribute = SQLite.PrimaryKeyAttribute;

namespace Projectmigration.Data.Entities
{
    public class CheckField
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int LayoutId { get; set; } 
        public string FieldName { get; set; } // e.g., "PayToName", "AmountInWord", "AmountInNumber", "Date"
        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public double FontSize { get; set; } = 12;
        public string FontName { get; set; } = "Arial";
    }



}
