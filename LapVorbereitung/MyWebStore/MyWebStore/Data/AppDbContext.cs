using Microsoft.EntityFrameworkCore;
using MyWebStore.Models.Entities;
using MyWebStore.Models;

namespace MyWebStore.Data
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the application.
    /// 
    /// This context manages all database access and maps the application's entity
    /// classes to their corresponding database tables. It is responsible for:
    /// 
    /// • Defining DbSet properties for each entity  
    /// • Configuring entity relationships and composite keys  
    /// • Applying seed data during model creation  
    /// • Configuring the database provider (SQLite)  
    /// 
    /// The context is registered in the application's dependency injection container
    /// and is used by repositories and services to perform CRUD operations.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Represents the table containing all rooms that can be booked.
        /// </summary>
        public DbSet<Raum> Raum { get; set; }

        /// <summary>
        /// Represents the table containing all available equipment variants.
        /// </summary>
        public DbSet<Ausstattungsvariante> Ausstattungsvariante { get; set; }

        /// <summary>
        /// Represents the table containing all bookings made by users.
        /// </summary>
        public DbSet<Buchung> Buchung { get; set; }

        /// <summary>
        /// Represents the join table linking bookings with selected equipment.
        /// This table stores many-to-many relationships with additional price data.
        /// </summary>
        public DbSet<BuchungAusstattung> BuchungAusstattungen { get; set; }

        /// <summary>
        /// Initializes a new instance of the AppDbContext class using the provided options.
        /// These options are typically configured in Program.cs or Startup.cs.
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        /// <summary>
        /// Configures the entity model during creation.
        /// 
        /// Responsibilities:
        /// • Defines composite keys  
        /// • Applies entity configurations  
        /// • Loads initial seed data  
        /// 
        /// This method is executed once when the database schema is created or updated.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite primary key for the join table
            modelBuilder.Entity<BuchungAusstattung>()
                .HasKey(ba => new { ba.BuchungId, ba.AusstattungsvarianteId });

            // Apply initial seed data for rooms and equipment
            SeedData.Seed(modelBuilder);
        }

        /// <summary>
        /// Configures the database provider and connection string.
        /// 
        /// This application uses SQLite as its database engine.
        /// The database file is stored locally as "app.db".
        /// 
        /// Note: When using dependency injection with AddDbContext, this method
        /// may be overridden by external configuration.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }
}
