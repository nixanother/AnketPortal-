using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Models
{
    // IdentityDbContext: kullanıcı ve rol tablolarını (AspNetUsers, AspNetRoles,
    // AspNetUserRoles ...) bizim yerimize oluşturur.
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Her DbSet veritabanında bir tablo olur
        // (Users tablosu artık yok, onun yerine Identity'nin AspNetUsers tablosu var)
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Answer> Answers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarının ayarları için base mutlaka çağrılmalı
            base.OnModelCreating(modelBuilder);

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
