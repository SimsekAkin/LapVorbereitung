using MyWebStore.Data;

namespace MyWebStore.Repositories
{
    /// <summary>
    /// Repository responsible for handling all booking-related database operations.
    /// This includes:
    /// - Creating a booking (Buchung)
    /// - Adding equipment assigned to a booking (BuchungAusstattung)
    /// 
    /// The repository uses Entity Framework Core through AppDbContext.
    /// </summary>
    public class BuchungenRepository : IBuchungenRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Constructor injecting the application's database context.
        /// </summary>
        public BuchungenRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Saves a new booking (Buchung) to the database.
        /// This represents the main booking record containing:
        /// - Room ID
        /// - Date
        /// - Time slot (morning/afternoon)
        /// - Base price
        /// - Total price
        /// </summary>
        public async Task AddBuchungAsync(Buchung buchung)
        {
            _context.Buchung.Add(buchung);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Saves a single equipment assignment for a booking.
        /// Each selected equipment item is stored as a separate record.
        /// </summary>
        public async Task AddBuchungAusstattungAsync(BuchungAusstattung ba)
        {
            _context.BuchungAusstattungen.Add(ba);
            await _context.SaveChangesAsync();
        }
    }
}
