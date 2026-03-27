
namespace MyWebStore.Repositories;
public interface IAusstattungRepository
{
    Task<IEnumerable<Ausstattungsvariante>> GetAllAusstattungAsync();
    Task<Ausstattungsvariante?> GetAusstattungByIdAsync(int id);
    Task<List<Ausstattungsvariante?>> GetByIdsAsync(List<int> ids);
    Task AddAusstattungAsync(Ausstattungsvariante ausstattung);
    Task UpdateAusstattungAsync(Ausstattungsvariante editAusstattung);
    Task DeleteAusstattungAsync(int id);
}