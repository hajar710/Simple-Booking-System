using Microsoft.EntityFrameworkCore;
using QuickBookApp.Models;

namespace QuickBookApp.Context
{
    public class BookingDBContext : DbContext
    {
        
        public BookingDBContext(DbContextOptions<BookingDBContext> options) : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    //hard code
        //    optionsBuilder.UseSqlServer("server=(localdb)\\MSSQLLocalDB;database=QuickBookDB;trusted_connection=true;TrustServerCertificate=True;");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasQueryFilter(b => !b.IsDeleted);
            });

            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = 1,
                    CreatedAt = new DateTime(2026, 4, 1, 10, 0, 0),
                    CustomerName = "John Doe",
                    Phone = "123-456-7890",
                    Service = "Haircut",
                    AppointmentDate = new DateTime(2026, 1, 1, 10, 0, 0),
                },
                new Booking
                {
                    Id = 2,
                    CreatedAt = new DateTime(2026, 4, 1, 10, 0, 0),
                    CustomerName = "Jane Smith",
                    Phone = "987-654-3210",
                    Service = "Manicure",
                    AppointmentDate = new DateTime(2026, 1, 5, 10, 0, 0),
                },
                new Booking
                {
                    Id = 3,
                    CreatedAt = new DateTime(2026, 4, 1, 10, 0, 0),
                    CustomerName = "Alice Johnson",
                    Phone = "555-123-4567",
                    Service = "Massage",
                    AppointmentDate = new DateTime(2026, 10, 1, 10, 0, 0),
                },
                new Booking
                {
                    Id = 4,
                    CreatedAt = new DateTime(2026, 4, 1, 10, 0, 0),
                    CustomerName = "Bob Brown",
                    Phone = "444-987-6543",
                    Service = "Facial",
                    AppointmentDate = new DateTime(2026, 2, 1, 10, 0, 0),
                }
            );
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        { 
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<Booking>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = null;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

    }
}
