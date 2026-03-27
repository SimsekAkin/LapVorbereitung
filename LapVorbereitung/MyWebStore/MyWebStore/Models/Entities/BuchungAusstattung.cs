namespace MyWebStore.Models.Entities
{
    /// <summary>
    /// Represents the relationship between a booking and a selected equipment variant.
    /// Stores which equipment item was chosen for a specific booking and the price at the time of booking.
    /// This ensures historical price accuracy even if equipment prices change later.
    /// </summary>
    public class BuchungAusstattung
    {
        public int BuchungId { get; set; }
        public Buchung Buchung { get; set; } = null!;

        public int AusstattungsvarianteId { get; set; }
        public Ausstattungsvariante Ausstattungsvariante { get; set; } = null!;

        public decimal Preis { get; set; } // Price at booking time (may differ from current price)
    }
}
