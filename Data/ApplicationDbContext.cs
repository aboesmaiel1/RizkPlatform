using Microsoft.EntityFrameworkCore;
using RizkPlatform.Models;

namespace RizkPlatform.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Wallet> Wallets { get; set; } = null!;
    public DbSet<ProviderProfile> ProviderProfiles { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<ServiceRequest> ServiceRequests { get; set; } = null!;
    public DbSet<Proposal> Proposals { get; set; } = null!;
    public DbSet<Visit> Visits { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<Strike> Strikes { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<TransactionLog> TransactionLogs { get; set; } = null!;
    public DbSet<RechargeRequest> RechargeRequests { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. User Entity Configurations
        modelBuilder.Entity<User>(entity =>
        {
            // Phone number must be unique
            entity.HasIndex(u => u.Phone)
                  .IsUnique();

            // Role Enum mapped to string in database
            entity.Property(u => u.Role)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });

        // 2. Wallet Entity Configurations (1:1 with User)
        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasIndex(w => w.UserId)
                  .IsUnique();

            entity.HasOne(w => w.User)
                  .WithOne(u => u.Wallet)
                  .HasForeignKey<Wallet>(w => w.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(w => w.AvailableBalance)
                  .HasPrecision(18, 2);

            entity.Property(w => w.FrozenBalance)
                  .HasPrecision(18, 2);
        });

        // 3. ProviderProfile Entity Configurations (1:1 with User)
        modelBuilder.Entity<ProviderProfile>(entity =>
        {
            entity.HasIndex(p => p.UserId)
                  .IsUnique();

            entity.HasOne(p => p.User)
                  .WithOne(u => u.ProviderProfile)
                  .HasForeignKey<ProviderProfile>(p => p.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Category)
                  .WithMany(c => c.ProviderProfiles)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 4. ServiceRequest Entity Configurations
        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.Property(sr => sr.Status)
                  .HasConversion<string>()
                  .HasMaxLength(30);

            entity.HasOne(sr => sr.Customer)
                  .WithMany(u => u.ServiceRequests)
                  .HasForeignKey(sr => sr.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sr => sr.Category)
                  .WithMany(c => c.ServiceRequests)
                  .HasForeignKey(sr => sr.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 5. Proposal Entity Configurations
        modelBuilder.Entity<Proposal>(entity =>
        {
            entity.Property(p => p.VisitFee)
                  .HasPrecision(18, 2);

            entity.Property(p => p.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(p => p.Provider)
                  .WithMany(u => u.Proposals)
                  .HasForeignKey(p => p.ProviderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.ServiceRequest)
                  .WithMany(sr => sr.Proposals)
                  .HasForeignKey(p => p.ServiceRequestId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. Visit Entity Configurations (1:1 with Proposal)
        modelBuilder.Entity<Visit>(entity =>
        {
            // Relationship with Proposal (1:1)
            entity.HasIndex(v => v.ProposalId)
                  .IsUnique();

            entity.HasOne(v => v.Proposal)
                  .WithOne(p => p.Visit)
                  .HasForeignKey<Visit>(v => v.ProposalId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relationship with ServiceRequest (1:N)
            entity.HasOne(v => v.ServiceRequest)
                  .WithMany(sr => sr.Visits)
                  .HasForeignKey(v => v.ServiceRequestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(v => v.Status)
                  .HasConversion<string>()
                  .HasMaxLength(30);

            entity.Property(v => v.FinalQuote)
                  .HasPrecision(18, 2);
        });

        // 7. Review Entity Configurations (1:1 with Visit)
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasIndex(r => r.VisitId)
                  .IsUnique();

            entity.HasOne(r => r.Visit)
                  .WithOne(v => v.Review)
                  .HasForeignKey<Review>(r => r.VisitId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 8. Strike Entity Configurations
        modelBuilder.Entity<Strike>(entity =>
        {
            entity.HasOne(s => s.Provider)
                  .WithMany(u => u.Strikes)
                  .HasForeignKey(s => s.ProviderId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 9. Notification Entity Configurations
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 10. AuditLog Entity Configurations
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasOne(a => a.Admin)
                  .WithMany(u => u.AdminAuditLogs)
                  .HasForeignKey(a => a.AdminId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.TargetUser)
                  .WithMany(u => u.TargetUserAuditLogs)
                  .HasForeignKey(a => a.TargetUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 11. TransactionLog Entity Configurations
        modelBuilder.Entity<TransactionLog>(entity =>
        {
            entity.Property(t => t.Amount)
                  .HasPrecision(18, 2);

            entity.HasOne(t => t.Wallet)
                  .WithMany(w => w.TransactionLogs)
                  .HasForeignKey(t => t.WalletId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 12. RechargeRequest Entity Configurations
        modelBuilder.Entity<RechargeRequest>(entity =>
        {
            entity.Property(r => r.Amount)
                  .HasPrecision(18, 2);

            entity.Property(r => r.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(r => r.Wallet)
                  .WithMany()
                  .HasForeignKey(r => r.WalletId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ================= SEED DATA CONFIGURATIONS =================
        
        // Seeding Core Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Plumbing", Description = "Leak repairs, pipe installations, and bathroom fixtures." },
            new Category { Id = 2, Name = "Electrical Work", Description = "Wiring, outlet repairs, lighting installations, and safety diagnostics." },
            new Category { Id = 3, Name = "Carpentry & Furniture", Description = "Furniture assembly, cabinet installation, and custom woodwork." }
        );

        // Seeding Users (3 Customers, 3 Providers)
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Sarah Connor", Phone = "1111111111", Password = "customer123", Role = UserRole.Customer, Location = "Los Angeles", Latitude = 34.0522, Longitude = -118.2437, CreatedAt = DateTime.Parse("2026-01-01") },
            new User { Id = 2, FullName = "John Connor", Phone = "2222222222", Password = "customer123", Role = UserRole.Customer, Location = "San Francisco", Latitude = 37.7749, Longitude = -122.4194, CreatedAt = DateTime.Parse("2026-01-01") },
            new User { Id = 3, FullName = "Thomas Anderson", Phone = "3333333333", Password = "customer123", Role = UserRole.Customer, Location = "New York", Latitude = 40.7128, Longitude = -74.0060, CreatedAt = DateTime.Parse("2026-01-01") },
            new User { Id = 4, FullName = "Mario Bros", Phone = "4444444444", Password = "provider123", Role = UserRole.Provider, Location = "Brooklyn", Latitude = 40.6782, Longitude = -73.9442, IsVerified = true, CreatedAt = DateTime.Parse("2026-01-01") },
            new User { Id = 5, FullName = "Nikola Tesla", Phone = "5555555555", Password = "provider123", Role = UserRole.Provider, Location = "Manhattan", Latitude = 40.7831, Longitude = -73.9712, IsVerified = true, CreatedAt = DateTime.Parse("2026-01-01") },
            new User { Id = 6, FullName = "Bob Builder", Phone = "6666666666", Password = "provider123", Role = UserRole.Provider, Location = "Queens", Latitude = 40.7282, Longitude = -73.7949, IsVerified = false, CreatedAt = DateTime.Parse("2026-01-01") }
        );

        // Seeding Wallets
        modelBuilder.Entity<Wallet>().HasData(
            new Wallet { Id = 1, UserId = 1, AvailableBalance = 500.00m, FrozenBalance = 0.00m },
            new Wallet { Id = 2, UserId = 2, AvailableBalance = 150.00m, FrozenBalance = 0.00m },
            new Wallet { Id = 3, UserId = 3, AvailableBalance = 50.00m, FrozenBalance = 0.00m },
            new Wallet { Id = 4, UserId = 4, AvailableBalance = 200.00m, FrozenBalance = 0.00m },
            new Wallet { Id = 5, UserId = 5, AvailableBalance = 10.00m, FrozenBalance = 0.00m },
            new Wallet { Id = 6, UserId = 6, AvailableBalance = 0.00m, FrozenBalance = 0.00m }
        );

        // Seeding ProviderProfiles
        modelBuilder.Entity<ProviderProfile>().HasData(
            new ProviderProfile { Id = 1, UserId = 4, CategoryId = 1, Bio = "Expert plumber with 10 years experience", YearsOfExperience = 10, CriminalRecord = "/uploads/providers/mock_clean.pdf", NationalIdCardImage = "/uploads/providers/mock_id.jpg" },
            new ProviderProfile { Id = 2, UserId = 5, CategoryId = 2, Bio = "Master electrician, high voltage specialist", YearsOfExperience = 15, CriminalRecord = "/uploads/providers/mock_clean.pdf", NationalIdCardImage = "/uploads/providers/mock_id.jpg" },
            new ProviderProfile { Id = 3, UserId = 6, CategoryId = 3, Bio = "Professional carpentry and cleaning services", YearsOfExperience = 5, CriminalRecord = "/uploads/providers/mock_clean.pdf", NationalIdCardImage = "/uploads/providers/mock_id.jpg" }
        );

        // Seeding ServiceRequests
        modelBuilder.Entity<ServiceRequest>().HasData(
            new ServiceRequest { Id = 1, Title = "Urgent leak repair", Description = "Water is leaking from the sink in the master bathroom.", Status = ServiceRequestStatus.Open_For_Bidding, Location = "San Francisco", CustomerId = 2, CategoryId = 1, Latitude = 37.7749, Longitude = -122.4194 },
            new ServiceRequest { Id = 2, Title = "Short circuit repair", Description = "Kitchen outlets sparked and are not working.", Status = ServiceRequestStatus.Provider_Assigned, Location = "Brooklyn", CustomerId = 1, CategoryId = 2, Latitude = 40.6782, Longitude = -73.9442 },
            new ServiceRequest { Id = 3, Title = "Drywall installation", Description = "Need help replacing drywall damaged by moisture.", Status = ServiceRequestStatus.Open_For_Bidding, Location = "New York", CustomerId = 3, CategoryId = 3, Latitude = 40.7128, Longitude = -74.0060 }
        );

        // Seeding TransactionLogs
        modelBuilder.Entity<TransactionLog>().HasData(
            new TransactionLog { Id = 1, Amount = 100.00m, Type = "Recharge", WalletId = 1, CreatedAt = DateTime.Parse("2026-01-01") },
            new TransactionLog { Id = 2, Amount = 50.00m, Type = "Recharge", WalletId = 2, CreatedAt = DateTime.Parse("2026-01-01") },
            new TransactionLog { Id = 3, Amount = 200.00m, Type = "Recharge", WalletId = 4, CreatedAt = DateTime.Parse("2026-01-01") }
        );
    }
}
