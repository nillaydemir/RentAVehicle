using Microsoft.EntityFrameworkCore;
using RentAVehicle.Models;

namespace RentAVehicle.Data
{
    public class RentAVehicleDbContext : DbContext
    {
        public RentAVehicleDbContext(DbContextOptions<RentAVehicleDbContext> options) : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Motorcycle> Motorcycles { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- VEHICLE Miras Yapısı (TPH) ---
            modelBuilder.Entity<Car>().HasBaseType<Vehicle>();
            modelBuilder.Entity<Motorcycle>().HasBaseType<Vehicle>();
            modelBuilder.Entity<Truck>().HasBaseType<Vehicle>();

            // PlateNumber benzersiz olsun
            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.PlateNumber)
                .IsUnique();

            // Vehicle DailyFee precision
            modelBuilder.Entity<Vehicle>()
                .Property(v => v.DailyFee)
                .HasPrecision(18, 2);

            // --- RENTAL İlişkileri ---
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.Rentals)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Rental TotalFee precision
            modelBuilder.Entity<Rental>()
                .Property(r => r.TotalFee)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
