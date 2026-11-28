using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Her DbSet veritabanında bir tablo olur
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aynı kullanıcı adıyla veya aynı e-postayla iki kayıt olmasın
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            // Kullanıcı silinmek istenirse cevapları kaybolmasın diye Restrict
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.User)
                .WithMany(u => u.Answers)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        // Kaydetmeden önce Created ve Updated alanlarını otomatik doldurur.
        // Böylece her controller'da elle "Created = DateTime.Now" yazmamız gerekmez.
        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.Created = DateTime.Now;
                    entry.Entity.Updated = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.Updated = DateTime.Now;
                    // Güncellemede oluşturulma tarihi asla değişmesin
                    entry.Property(e => e.Created).IsModified = false;
                }
            }
            return base.SaveChanges();
        }
    }
}
