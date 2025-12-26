using GREPO;
using Microsoft.EntityFrameworkCore;

namespace DAL12_MSSQLXG
{
    public class MSSQLXGContext : DbContext
    {
        public MSSQLXGContext() : base()
        {
            Database.EnsureCreated();
        }
        public DbSet<WSref>? WSRefs { get; set; }
        public DbSet<Comment>? Comments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=DUZHIK; Initial Catalog=SSSS; TrustServerCertificate=True; Integrated Security=True;");
        }
    }
}