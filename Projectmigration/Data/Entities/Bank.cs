using SQLite;

namespace Projectmigration.Data.Entities
{
    public class Bank
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } // Bank name
        public string Code { get; set; } 
    }



}
