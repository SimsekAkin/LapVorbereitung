namespace MyWebStore.Repositories;

public interface IBuchungenRepository
{
    Task AddBuchungAsync(Buchung buchung);
    Task AddBuchungAusstattungAsync(BuchungAusstattung ba);
}