using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities
{
    /// <summary>
    /// Represents an equipment variant that can be added to a room booking.
    /// Each variant has a name and a price, and can be selected by users
    /// during the booking process to extend the room's functionality.
    /// </summary>
    public class Ausstattungsvariante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name ist erforderlich.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000, ErrorMessage = "Preis muss positiv sein.")]
        public decimal Preis { get; set; }
    }
}
