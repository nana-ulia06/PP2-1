using REPO;
using Microsoft.EntityFrameworkCore;


namespace DAL12_MSSQLX
{
    public class MSSQLContext : DbContext
    {
        public MSSQLContext() : base()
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
