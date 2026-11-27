using Microsoft.EntityFrameworkCore;
using PRAINET_vuz.Data.Entities;

namespace PRAINET_vuz.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<Provaider> Providers => Set<Provaider>();
    public DbSet<Model> Models => Set<Model>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<UsageRecord> UsageRecords => Set<UsageRecord>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportMessage> SupportMessages => Set<SupportMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.Property(x => x.Email).IsRequired().HasMaxLength(255);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(255);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "user" },
                new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "helper" },
                new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "admin" });
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("UserRoles");
            e.HasOne(x => x.User).WithMany(u => u.UserRoles)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex("UserId", "RoleId").IsUnique();
        });

        modelBuilder.Entity<UserSettings>(e =>
        {
            e.ToTable("UserSettings");
            e.HasOne(x => x.User).WithOne(u => u.Settings)
                .HasForeignKey<UserSettings>("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OtpCode>(e =>
        {
            e.ToTable("OtpCodes", t => t.HasCheckConstraint("CK_OtpCodes_Dates",
                "\"ExpiresAt\" > \"CreatedAt\""));
            e.Property(x => x.Code).IsRequired().HasMaxLength(10);
            e.HasOne(x => x.User).WithMany(u => u.OtpCodes)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Provaider>(e =>
        {
            e.ToTable("Provaider");
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.ApiBaseUrl).IsRequired().HasMaxLength(500);
            e.Property(x => x.ApiKey).HasMaxLength(500);
        });

        modelBuilder.Entity<Model>(e =>
        {
            e.ToTable("Model", t => t.HasCheckConstraint("CK_Model_Prices",
                "\"InputPrice\" >= 0 AND \"OutputPrice\" >= 0"));
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.InputPrice).HasPrecision(18, 6);
            e.Property(x => x.OutputPrice).HasPrecision(18, 6);
            e.HasOne(x => x.Provaider).WithMany(p => p.Models)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApiKey>(e =>
        {
            e.ToTable("ApiKeys");
            e.Property(x => x.Token).IsRequired().HasMaxLength(255);
            e.HasOne(x => x.User).WithOne(u => u.ApiKey)
                .HasForeignKey<ApiKey>("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Wallet>(e =>
        {
            e.ToTable("Wallets", t => t.HasCheckConstraint("CK_Wallets_Balance",
                "\"Balance\" >= 0"));
            e.Property(x => x.Balance).HasPrecision(18, 6).HasDefaultValue(0m);
            e.HasOne(x => x.User).WithOne(u => u.Wallet)
                .HasForeignKey<Wallet>("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.ToTable("Payments", t => t.HasCheckConstraint("CK_Payments_TotalSum",
                "\"TotalSum\" > 0"));
            e.Property(x => x.TotalSum).HasPrecision(18, 2);
            e.Property(x => x.Currency).IsRequired().HasMaxLength(8);
            e.HasOne(x => x.User).WithMany(u => u.Payments)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UsageRecord>(e =>
        {
            e.ToTable("UsageRecords", t => t.HasCheckConstraint("CK_UsageRecords_Tokens",
                "\"InputTokens\" >= 0 AND \"OutputTokens\" >= 0 AND \"CreditsCharged\" >= 0"));
            e.Property(x => x.CreditsCharged).HasPrecision(18, 6);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.User).WithMany(u => u.UsageRecords)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ApiKey).WithMany()
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Model).WithMany(m => m.UsageRecords)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SupportTicket>(e =>
        {
            e.ToTable("SupportTickets");
            e.Property(x => x.Subject).IsRequired().HasMaxLength(200);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.User).WithMany(u => u.Tickets)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.AssignedHelper).WithMany()
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<SupportMessage>(e =>
        {
            e.ToTable("SupportMessages");
            e.Property(x => x.Body).IsRequired();
            e.HasOne(x => x.Ticket).WithMany(t => t.Messages)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Sender).WithMany(u => u.Messages)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
