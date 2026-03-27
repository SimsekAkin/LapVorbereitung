using Microsoft.EntityFrameworkCore;
using MyWebStore.Data;

namespace MyWebStore.Repositories
{
    /// <summary>
    /// Repository responsible for managing equipment variants (Ausstattungsvarianten).
    /// Provides CRUD operations and database access using Entity Framework Core.
    /// </summary>
    public class AusstattungRepository : IAusstattungRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AusstattungRepository> _logger;

        /// <summary>
        /// Constructor injecting the database context and logger.
        /// </summary>
        public AusstattungRepository(ILogger<AusstattungRepository> logger, AppDbContext context)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all equipment variants from the database.
        /// </summary>
        public async Task<IEnumerable<Ausstattungsvariante>> GetAllAusstattungAsync()
        {
            try
            {
                return await _context.Ausstattungsvariante.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving all equipment variants.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a single equipment variant by its ID.
        /// Returns null if not found.
        /// </summary>
        public async Task<Ausstattungsvariante?> GetAusstattungByIdAsync(int id)
        {
            try
            {
                return await _context.Ausstattungsvariante.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving equipment variant by ID.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves multiple equipment variants based on a list of IDs.
        /// Used when the user selects multiple equipment options during booking.
        /// </summary>
        public async Task<List<Ausstattungsvariante>> GetByIdsAsync(List<int> ids)
        {
            return await _context.Ausstattungsvariante
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new equipment variant to the database.
        /// </summary>
        public async Task AddAusstattungAsync(Ausstattungsvariante ausstattung)
        {
            try
            {
                _context.Ausstattungsvariante.Add(ausstattung);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while saving new equipment variant.");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing equipment variant.
        /// </summary>
        public async Task UpdateAusstattungAsync(Ausstattungsvariante editAusstattung)
        {
            try
            {
                _context.Ausstattungsvariante.Update(editAusstattung);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating equipment variant.");
                throw;
            }
        }

        /// <summary>
        /// Deletes an equipment variant by ID.
        /// If the item does not exist, nothing happens.
        /// </summary>
        public async Task DeleteAusstattungAsync(int id)
        {
            var existingAusstattung = await _context.Ausstattungsvariante.FindAsync(id);

            if (existingAusstattung != null)
            {
                try
                {
                    _context.Ausstattungsvariante.Remove(existingAusstattung);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while deleting equipment variant.");
                    throw;
                }
            }
        }
    }
}
