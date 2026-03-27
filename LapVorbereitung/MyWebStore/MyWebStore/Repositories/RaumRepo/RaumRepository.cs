using Microsoft.EntityFrameworkCore;
using MyWebStore.Data;

namespace MyWebStore.Repositories
{
    /// <summary>
    /// Repository responsible for managing room entities (Raum).
    /// Provides CRUD operations and database access using Entity Framework Core.
    /// </summary>
    public class RaumRepository : IRaumRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RaumRepository> _logger;

        /// <summary>
        /// Constructor injecting the database context and logger.
        /// </summary>
        public RaumRepository(AppDbContext context, ILogger<RaumRepository> logger)
        {
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Retrieves all rooms from the database.
        /// </summary>
        public async Task<IEnumerable<Raum>> GetAllRaumAsync()
        {
            try
            {
                return await _context.Raum.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving room list.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a single room by its ID.
        /// Returns null if not found.
        /// </summary>
        public async Task<Raum?> GetRaumByIdAsync(int id)
        {
            try
            {
                return await _context.Raum.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving room by ID.");
                throw;
            }
        }

        /// <summary>
        /// Adds a new room to the database.
        /// </summary>
        public async Task AddRaumAsync(Raum raum)
        {
            try
            {
                _context.Raum.Add(raum);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while saving room.");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing room.
        /// </summary>
        public async Task UpdateRaumAsync(Raum editRaum)
        {
            try
            {
                _context.Raum.Update(editRaum);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating room.");
                throw;
            }
        }

        /// <summary>
        /// Deletes a room by ID.
        /// If the room does not exist, nothing happens.
        /// </summary>
        public async Task DeleteRaumAsync(int id)
        {
            var existingRaum = await _context.Raum.FindAsync(id);

            if (existingRaum != null)
            {
                try
                {
                    _context.Raum.Remove(existingRaum);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while deleting room.");
                    throw;
                }
            }
        }
    }
}
