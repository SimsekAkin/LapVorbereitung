using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel
{
    /// <summary>
    /// ViewModel used for creating a booking (Buchung).
    /// It contains:
    /// - Room information
    /// - Selected equipment IDs
    /// - Customer details
    /// - Booking date and time slot
    /// 
    /// This model is used only for the booking form and does not represent a database entity.
    /// </summary>
    public class BuchungViewModel
    {
        /// <summary>
        /// ID of the room being booked.
        /// Required because every booking must be linked to a room.
        /// </summary>
        [Required]
        public int RaumId { get; set; }

        /// <summary>
        /// The selected date for the booking.
        /// </summary>
        [Required]
        public DateTime Datum { get; set; }

        /// <summary>
        /// Indicates whether the booking is for the morning (true) or afternoon (false).
        /// </summary>
        [Required]
        public bool IsVormittag { get; set; }

        /// <summary>
        /// List of selected equipment variant IDs.
        /// This is populated from the checkboxes on the details page.
        /// </summary>
        public List<int> AusstattungsIds { get; set; } = new();

        /// <summary>
        /// Customer first name.
        /// </summary>
        [Required]
        public string KundenVorname { get; set; } = string.Empty;

        /// <summary>
        /// Customer last name.
        /// </summary>
        [Required]
        public string KundenNachname { get; set; } = string.Empty;

        /// <summary>
        /// Customer email address.
        /// Used for confirmation or contact.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
