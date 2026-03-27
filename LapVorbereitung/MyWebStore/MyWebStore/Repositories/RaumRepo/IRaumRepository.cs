using MyWebStore.Models;

namespace MyWebStore.Repositories;
/// <summary>
/// The RAumRepository interface defines the contract for a raum repository in the booking program. 
/// </summary>
public interface IRaumRepository
{
    Task<IEnumerable<Raum>> GetAllRaumAsync();
    Task<Raum?> GetRaumByIdAsync(int id);
    Task AddRaumAsync(Raum raum);
    Task UpdateRaumAsync(Raum raum);
    Task DeleteRaumAsync(int id);
}
