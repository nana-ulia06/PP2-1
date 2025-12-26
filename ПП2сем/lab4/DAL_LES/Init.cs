using Microsoft.EntityFrameworkCore;
namespace DAL_LES
{ 
    public class DAL_LES_DbContext : DbContext
    {
        public DbSet<Celebrity> Celebrities { get; set; }
        public DbSet<Lifeevent> Lifeevents { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=DUZHIK; Initial Catalog=LAB_4; TrustServerCertificate=True; Integrated Security=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Celebrity>()
                .HasMany(c => c.Lifeevents)
                .WithOne(e => e.Celebrity)
                .HasForeignKey(e => e.CelebrityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}