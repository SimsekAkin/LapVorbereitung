using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models
{
    /// <summary>
    /// ViewModel used for the room details page.
    /// It contains:
    /// - A single room (Raum)
    /// - A list of all equipment variants belonging to that room
    /// 
    /// This model is used only for displaying data and does not represent a database entity.
    /// </summary>
    public class DetailViewModel
    {
        /// <summary>
        /// The room whose details are being displayed.
        /// Marked as required because the details page cannot function without it.
        /// </summary>
        [Required]
        public Raum raum { get; set; } = null!;

        /// <summary>
        /// List of equipment variants available for this room.
        /// This list may be empty but never null.
        /// </summary>
        public List<Ausstattungsvariante> ausstattungsvarianten { get; set; } = new();
    }
}
