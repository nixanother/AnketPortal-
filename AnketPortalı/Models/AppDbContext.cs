using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aynı kullanıcı adıyla iki yönetici olmasın
            modelBuilder.Entity<AdminUser>()
                .HasIndex(u => u.UserName)
                .IsUnique();
        }
    }
}
