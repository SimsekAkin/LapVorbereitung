using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities
{
    /// <summary>
    /// Represents a booking made for a specific room.
    /// Stores the selected date, time slot, base price, total price,
    /// and the room associated with the booking.
    /// Equipment selections are stored separately in BuchungAusstattung.
    /// </summary>
    public class Buchung
    {
        public int Id { get; set; }

        // Foreign key to the booked room
        public int RaumId { get; set; }
        public Raum Raum { get; set; } = null!;

        [Required]
        public DateTime Datum { get; set; }

        [Required]
        public bool IsVormittag { get; set; } // true = morning, false = afternoon

        [Required]
        public decimal Basispreis { get; set; }

        [Required]
        public decimal Totalpreis { get; set; }
    }
}
