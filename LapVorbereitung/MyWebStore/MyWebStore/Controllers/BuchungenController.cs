using Microsoft.AspNetCore.Mvc;
using MyWebStore.Repositories;

namespace MyWebStore.Controllers
{
    /// <summary>
    /// Handles the complete booking workflow:
    /// - Receiving selected room + equipment from the details page
    /// - Displaying the booking form
    /// - Validating and saving a booking
    /// - Showing a confirmation page
    /// </summary>
    public class BuchungenController : Controller
    {
        private readonly IRaumRepository _raumRepo;
        private readonly IAusstattungRepository _ausRepo;
        private readonly IBuchungenRepository _buchungenRepository;

        /// <summary>
        /// Constructor injecting all required repositories.
        /// </summary>
        public BuchungenController(
            IRaumRepository raumRepo,
            IAusstattungRepository ausRepo,
            IBuchungenRepository buchungenRepository)
        {
            _raumRepo = raumRepo;
            _ausRepo = ausRepo;
            _buchungenRepository = buchungenRepository;
        }

        /// <summary>
        /// Receives the selected room and equipment IDs from the Details page
        /// and redirects to the GET Create action with the selected IDs encoded.
        /// </summary>
        [HttpPost]
        public IActionResult StartBuchung(int raumId, List<int> SelectedAusstattungIds)
        {
            // Convert the list of selected equipment IDs into a comma-separated string
            string ids = string.Join(",", SelectedAusstattungIds);

            // Redirect to the booking creation page
            return RedirectToAction("Create", "Buchungen", new
            {
                raumId = raumId,
                ausstattungIds = ids
            });
        }

        /// <summary>
        /// Displays the booking form with:
        /// - Room details
        /// - Selected equipment
        /// - Pre-filled booking view model
        /// </summary>
        public async Task<IActionResult> Create(int raumId, string? ausstattungIds)
        {
            // Load the selected room
            var raum = await _raumRepo.GetRaumByIdAsync(raumId);
            if (raum == null)
                return RedirectToAction("Index", "Home");

            var ausgewaehlt = new List<Ausstattungsvariante>();
            var ids = new List<int>();

            // Parse equipment IDs if provided
            if (!string.IsNullOrEmpty(ausstattungIds))
            {
                ids = ausstattungIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                // Load all selected equipment variants
                ausgewaehlt = await _ausRepo.GetByIdsAsync(ids);
            }

            // Build the booking view model
            var vm = new BuchungViewModel
            {
                RaumId = raumId,
                Datum = DateTime.Today,
                IsVormittag = true,
                AusstattungsIds = ids
            };

            // Pass room + equipment to the view
            ViewBag.Raum = raum;
            ViewBag.Ausstattungen = ausgewaehlt;

            return View(vm);
        }

        /// <summary>
        /// Handles the POST request for creating a booking.
        /// Validates the input, calculates the total price,
        /// saves the booking and its equipment, and redirects to confirmation.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(BuchungViewModel vm)
        {
            // If validation fails, reload room + equipment and return the form
            if (!ModelState.IsValid)
            {
                var raumInvalid = await _raumRepo.GetRaumByIdAsync(vm.RaumId);
                var ausgewaehltInvalid = await _ausRepo.GetByIdsAsync(vm.AusstattungsIds);

                ViewBag.Raum = raumInvalid;
                ViewBag.Ausstattungen = ausgewaehltInvalid;

                return View(vm);
            }

            // Load the room again for price calculation
            var raum = await _raumRepo.GetRaumByIdAsync(vm.RaumId);
            if (raum == null)
                return RedirectToAction("Index", "Home");

            // Base price (half-day price)
            decimal basispreis = raum.Halbtagpreis;

            // Load selected equipment
            var ausgewaehlt = await _ausRepo.GetByIdsAsync(vm.AusstattungsIds);

            // Calculate total equipment price
            decimal ausstattungPreis = ausgewaehlt.Sum(a => a.Preis);

            // Final total price
            decimal total = basispreis + ausstattungPreis;

            // Create the booking entity
            var buchung = new Buchung
            {
                RaumId = vm.RaumId,
                Datum = vm.Datum,
                IsVormittag = vm.IsVormittag,
                Basispreis = basispreis,
                Totalpreis = total
            };

            // Save the booking
            await _buchungenRepository.AddBuchungAsync(buchung);

            // Save each selected equipment item as a separate entry
            foreach (var a in ausgewaehlt)
            {
                var ba = new BuchungAusstattung
                {
                    BuchungId = buchung.Id,
                    AusstattungsvarianteId = a.Id,
                    Preis = a.Preis
                };

                await _buchungenRepository.AddBuchungAusstattungAsync(ba);
            }

            // Store confirmation data in TempData (must be strings)
            TempData["Preis"] = total.ToString();
            TempData["Datum"] = vm.Datum.ToShortDateString();
            TempData["Zeit"] = vm.IsVormittag ? "Vormittag" : "Nachmittag";
            TempData["RaumId"] = vm.RaumId.ToString();

            // Redirect to confirmation page
            return RedirectToAction("Bestaetigung");
        }

        /// <summary>
        /// Displays the booking confirmation page.
        /// </summary>
        public IActionResult Bestaetigung()
        {
            return View();
        }
    }
}
