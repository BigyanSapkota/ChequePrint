using SQLite;

namespace Projectmigration.Data.Entities
{
    public class CheckLayout
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int BankId { get; set; }
    }



}
