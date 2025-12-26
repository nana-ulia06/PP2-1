/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;*/
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DAL
{
    public class Context : DbContext
    {
        public Context() : base()
        {
            Database.EnsureCreated();
        }
        public DbSet<WSRef>? WSRefs { get; set; }
        public DbSet<Comment>? Comments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=DUZHIK; Initial Catalog=SSSS; TrustServerCertificate=True; Integrated Security=True;");
        }
    }
}
