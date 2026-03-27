namespace MyWebStore.Models
{
    /// <summary>
    /// ViewModel used for both creating and editing:
    /// - Rooms (Raum)
    /// - Equipment variants (Ausstattungsvariante)
    ///
    /// The view dynamically displays the correct form fields based on the EntityType value.
    /// </summary>
    public class EditViewModel
    {
        /// <summary>
        /// Defines which entity type is being edited or created.
        /// Expected values:
        /// - "Raum"
        /// - "Ausstattung"
        /// </summary>
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// When editing equipment, this stores the parent room ID.
        /// It is null when editing a room.
        /// </summary>
        public int? ParentRaumId { get; set; }

        /// <summary>
        /// Room object used when editing or creating a room.
        /// Null when working with equipment.
        /// </summary>
        public Raum? Raum { get; set; }

        /// <summary>
        /// Equipment variant object used when editing or creating equipment.
        /// Null when working with rooms.
        /// </summary>
        public Ausstattungsvariante? Ausstattung { get; set; }
    }
}
