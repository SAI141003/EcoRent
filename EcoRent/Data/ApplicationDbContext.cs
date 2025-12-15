using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EcoRent.Models;

namespace EcoRent.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Extra> Extras { get; set; }
        public DbSet<BookingExtra> BookingExtras { get; set; }
        public DbSet<UserPoints> UserPoints { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<UserBadge> UserBadges { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.ApprovedByAdmin)
                .WithMany()
                .HasForeignKey(b => b.ApprovedByAdminId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingExtra>()
                .HasOne(be => be.Booking)
                .WithMany(b => b.BookingExtras)
                .HasForeignKey(be => be.BookingID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingExtra>()
                .HasOne(be => be.Extra)
                .WithMany(e => e.BookingExtras)
                .HasForeignKey(be => be.ExtraID)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { VehicleID = 1, Name = "Tesla Model 3", Make = "Tesla", Model = "Model 3", Year = 2023, FuelType = "Electric", DailyRate = 120m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,01,10,0,0), UpdatedAt = new DateTime(2025,11,01,10,0,0) },
                new Vehicle { VehicleID = 2, Name = "Toyota Prius", Make = "Toyota", Model = "Prius", Year = 2022, FuelType = "Hybrid", DailyRate = 90m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,01,10,0,0), UpdatedAt = new DateTime(2025,11,01,10,0,0) },
                new Vehicle { VehicleID = 3, Name = "Nissan Leaf", Make = "Nissan", Model = "Leaf", Year = 2021, FuelType = "Electric", DailyRate = 65m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,02,11,0,0), UpdatedAt = new DateTime(2025,11,02,11,0,0) },
                new Vehicle { VehicleID = 4, Name = "BMW i3", Make = "BMW", Model = "i3", Year = 2020, FuelType = "Electric", DailyRate = 95m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,02,11,0,0), UpdatedAt = new DateTime(2025,11,02,11,0,0) },
                new Vehicle { VehicleID = 5, Name = "Hyundai Kona Electric", Make = "Hyundai", Model = "Kona", Year = 2022, FuelType = "Electric", DailyRate = 80m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,03,12,0,0), UpdatedAt = new DateTime(2025,11,03,12,0,0) },
                new Vehicle { VehicleID = 6, Name = "Chevrolet Bolt", Make = "Chevrolet", Model = "Bolt", Year = 2021, FuelType = "Electric", DailyRate = 70m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,03,12,0,0), UpdatedAt = new DateTime(2025,11,03,12,0,0) },
                new Vehicle { VehicleID = 7, Name = "Ford Mustang Mach-E", Make = "Ford", Model = "Mach-E", Year = 2023, FuelType = "Electric", DailyRate = 140m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,04,13,0,0), UpdatedAt = new DateTime(2025,11,04,13,0,0) },
                new Vehicle { VehicleID = 8, Name = "Kia Niro EV", Make = "Kia", Model = "Niro", Year = 2022, FuelType = "Electric", DailyRate = 75m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,04,13,0,0), UpdatedAt = new DateTime(2025,11,04,13,0,0) },
                new Vehicle { VehicleID = 9, Name = "Audi e-tron", Make = "Audi", Model = "e-tron", Year = 2022, FuelType = "Electric", DailyRate = 150m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,05,14,0,0), UpdatedAt = new DateTime(2025,11,05,14,0,0) },
                new Vehicle { VehicleID = 10, Name = "Volkswagen ID.4", Make = "Volkswagen", Model = "ID.4", Year = 2023, FuelType = "Electric", DailyRate = 85m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,05,14,0,0), UpdatedAt = new DateTime(2025,11,05,14,0,0) },
                new Vehicle { VehicleID = 11, Name = "Porsche Taycan", Make = "Porsche", Model = "Taycan", Year = 2023, FuelType = "Electric", DailyRate = 250m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,06,15,0,0), UpdatedAt = new DateTime(2025,11,06,15,0,0) },
                new Vehicle { VehicleID = 12, Name = "Rivian R1T", Make = "Rivian", Model = "R1T", Year = 2023, FuelType = "Electric", DailyRate = 220m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,06,15,0,0), UpdatedAt = new DateTime(2025,11,06,15,0,0) },
                new Vehicle { VehicleID = 13, Name = "Tesla Model Y", Make = "Tesla", Model = "Model Y", Year = 2023, FuelType = "Electric", DailyRate = 130m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,07,16,0,0), UpdatedAt = new DateTime(2025,11,07,16,0,0) },
                new Vehicle { VehicleID = 14, Name = "Honda Clarity", Make = "Honda", Model = "Clarity", Year = 2022, FuelType = "Hybrid", DailyRate = 85m, EcoRating = "A", Status = "Available", CreatedAt = new DateTime(2025,11,07,16,0,0), UpdatedAt = new DateTime(2025,11,07,16,0,0) },
                new Vehicle { VehicleID = 15, Name = "Polestar 2", Make = "Polestar", Model = "2", Year = 2023, FuelType = "Electric", DailyRate = 110m, EcoRating = "A+", Status = "Available", CreatedAt = new DateTime(2025,11,08,17,0,0), UpdatedAt = new DateTime(2025,11,08,17,0,0) }
            );

            modelBuilder.Entity<Badge>().HasData(
                new Badge { Id = 1, Name = "First Rental", Description = "Book your first eco-friendly vehicle", PointsRequired = 10 },
                new Badge { Id = 2, Name = "Eco Warrior", Description = "Complete 5 rentals", PointsRequired = 50 },
                new Badge { Id = 3, Name = "Planet Protector", Description = "Save 100kg of CO2", PointsRequired = 100 }
            );

            // Seed some extras
            modelBuilder.Entity<Extra>().HasData(
                new Extra { ExtraID = 1, Name = "GPS Navigation", PricePerDay = 5.00m, Description = "Advanced GPS system with real-time traffic", IsActive = true, CreatedAt = new DateTime(2025,11,01,10,0,0) },
                new Extra { ExtraID = 2, Name = "Child Seat", PricePerDay = 10.00m, Description = "Safety-approved child seat for ages 1-7", IsActive = true, CreatedAt = new DateTime(2025,11,01,10,0,0) },
                new Extra { ExtraID = 3, Name = "Additional Driver", PricePerDay = 15.00m, Description = "Add an additional authorized driver", IsActive = true, CreatedAt = new DateTime(2025,11,01,10,0,0) },
                new Extra { ExtraID = 4, Name = "Roadside Assistance", PricePerDay = 8.00m, Description = "24/7 roadside assistance coverage", IsActive = true, CreatedAt = new DateTime(2025,11,01,10,0,0) },
                new Extra { ExtraID = 5, Name = "Portable Charger", PricePerDay = 12.00m, Description = "High-speed portable EV charger", IsActive = true, CreatedAt = new DateTime(2025,11,01,10,0,0) }
            );
        }
    }
}
