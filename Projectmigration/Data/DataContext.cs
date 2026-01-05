using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projectmigration.Data.Entities;

namespace Projectmigration.Data
{
     public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
       
        
        public DbSet<Bank> Banks { get; set; }
        public DbSet<CheckLayout> CheckLayouts { get; set; }
        public DbSet<CheckData> CheckDatas { get; set; }
        public DbSet<CheckField> CheckFields { get; set; }

    }
}
