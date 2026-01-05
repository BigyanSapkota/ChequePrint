


using SQLite;

namespace Projectmigration.Data.Entities
{
    public class CheckData
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public int LayoutId { get; set; } // FK to CheckLayout
        public string PayToName { get; set; }
        public string AmountInWord { get; set; }
        public double AmountInNumber { get; set; }
        public string Date { get; set; } 

    }



}
