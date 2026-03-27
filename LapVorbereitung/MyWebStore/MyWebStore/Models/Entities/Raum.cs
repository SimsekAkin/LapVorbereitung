using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities
{
    /// <summary>
    /// Represents a room that can be booked. 
    /// Contains capacity, size, default seating, default equipment, and pricing information.
    /// Used as a database entity within the application.
    /// </summary>
    public class Raum
    {
        public int Id { get; set; }

        [Range(1, 500, ErrorMessage = "Bitte geben Sie einen gültigen Wert ein")]
        public int PersonenKapazitaet { get; set; }

        [Range(1, 1000, ErrorMessage = "Bitte geben Sie einen gültigen Wert ein")]
        public int Groesse { get; set; }

        [Required(ErrorMessage = "Standardbestuhlung ist erforderlich.")]
        public string Standardbestuhlung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Standardaustattung ist erforderlich.")]
        public string Standardausstattung { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Preis muss positiv sein.")]
        public decimal Halbtagpreis { get; set; }
    }
}
