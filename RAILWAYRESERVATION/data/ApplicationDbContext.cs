using Microsoft.EntityFrameworkCore;
using RailwayReservation.Models;

namespace RailwayReservation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Train> Trains { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<BookingPassenger> BookingPassengers { get; set; }

        public DbSet<TrainDataImport> TrainDataImport { get; set; }

        public DbSet<SeatInventory> SeatInventories { get; set; }

        public DbSet<AdminUser> AdminUsers { get; set; }

        public DbSet<BankTransaction> BankTransactions { get; set; }

        public DbSet<PaymentOtp> PaymentOtps { get; set; }

        public DbSet<StationLocation> StationLocations { get; set; }

        public DbSet<SearchLocation> SearchLocations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------------------------------------------------------
            // TRAIN DATA IMPORT
            // ---------------------------------------------------------

            modelBuilder.Entity<TrainDataImport>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TrainDataImport");
            });

            // ---------------------------------------------------------
            // STATION LOCATIONS
            // ---------------------------------------------------------

            modelBuilder.Entity<StationLocation>(entity =>
            {
                entity.ToTable("StationLocations");

                entity.HasKey(s => s.Id);

                entity.Property(s => s.StationCode)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(s => s.StationName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(s => s.Latitude)
                    .HasPrecision(10, 7);

                entity.Property(s => s.Longitude)
                    .HasPrecision(10, 7);
            });

            // ---------------------------------------------------------
            // SEARCH LOCATIONS
            // ---------------------------------------------------------

            modelBuilder.Entity<SearchLocation>(entity =>
            {
                entity.ToTable("SearchLocations");

                entity.HasKey(s => s.Id);

                entity.Property(s => s.LocationName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Latitude)
                    .HasPrecision(10, 7);

                entity.Property(s => s.Longitude)
                    .HasPrecision(10, 7);
            });

            // ---------------------------------------------------------
            // SEAT INVENTORY
            // ---------------------------------------------------------

            modelBuilder.Entity<SeatInventory>(entity =>
            {
                entity.ToTable("SeatInventory");

                entity.HasKey(s => s.Id);

                entity.Property(s => s.Fare)
                    .HasPrecision(18, 2);
            });

            // ---------------------------------------------------------
            // BOOKING PASSENGER
            // ---------------------------------------------------------

            modelBuilder.Entity<BookingPassenger>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Passengers)
                .HasForeignKey(p => p.BookingId);

            // ---------------------------------------------------------
            // BOOKING
            // ---------------------------------------------------------

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Train)
                .WithMany()
                .HasForeignKey(b => b.TrainId);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalFare)
                .HasPrecision(18, 2);

            // ---------------------------------------------------------
            // TRAIN
            // ---------------------------------------------------------

            modelBuilder.Entity<Train>()
                .Property(t => t.Fare)
                .HasPrecision(18, 2);

            // ---------------------------------------------------------
            // ADMIN BALANCE
            // ---------------------------------------------------------

            modelBuilder.Entity<AdminUser>()
                .Property(a => a.Balance)
                .HasPrecision(18, 2);

            // ---------------------------------------------------------
            // BANK TRANSACTION
            // ---------------------------------------------------------

            modelBuilder.Entity<BankTransaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            // ---------------------------------------------------------
            // PAYMENT OTP
            // ---------------------------------------------------------

            modelBuilder.Entity<PaymentOtp>()
                .HasIndex(o => o.BookingId);

            // ---------------------------------------------------------
            // BOOKING REFERENCE
            // ---------------------------------------------------------

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingReference)
                .IsUnique();
        }
    }
}