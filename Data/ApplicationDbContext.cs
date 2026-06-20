using Silent_Voice.Models;
using Microsoft.EntityFrameworkCore;

namespace Silent_Voice.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<SignTxt> SignTexts { get; set; }
        public DbSet<VoiceTxt> VoiceTexts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── AppUser ──
            modelBuilder.Entity<AppUser>()
                .HasKey(u => u.UserID);

            modelBuilder.Entity<AppUser>()
                .Property(u => u.UserID)
                .ValueGeneratedOnAdd();

            // Email must be unique
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ConPassword should not be stored in DB
            modelBuilder.Entity<AppUser>()
                .Ignore(u => u.ConPassword);

            // OTP properties: max length 6, non-Unicode
            modelBuilder.Entity<AppUser>()
                .Property(u => u.PasswordResetOtp)
                .HasMaxLength(6)
                .IsUnicode(false);

            modelBuilder.Entity<AppUser>()
                .Property(u => u.EmailConfirmationOtp)
                .HasMaxLength(6)
                .IsUnicode(false);

            // ── SignTxt ──
            modelBuilder.Entity<SignTxt>()
                .HasKey(s => s.SignID);

            modelBuilder.Entity<SignTxt>()
                .HasOne(s => s.User)
                .WithMany(u => u.SignTexts)
                .HasForeignKey(s => s.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // ── VoiceTxt ──
            modelBuilder.Entity<VoiceTxt>()
                .HasKey(v => v.VoiceID);

            modelBuilder.Entity<VoiceTxt>()
                .HasOne(v => v.User)
                .WithMany(u => u.VoiceTexts)
                .HasForeignKey(v => v.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<AppUser>()
                .Property(u => u.EmailConfirmationOtpLastSent)
                .HasColumnType("datetime2");

            modelBuilder.Entity<AppUser>()
                .Property(u => u.EmailConfirmationOtpAttempts);

            modelBuilder.Entity<AppUser>()
                .Property(u => u.PasswordResetOtpLastSent)
                .HasColumnType("datetime2");

            modelBuilder.Entity<AppUser>()
                .Property(u => u.PasswordResetOtpAttempts);
        }
    }
}
