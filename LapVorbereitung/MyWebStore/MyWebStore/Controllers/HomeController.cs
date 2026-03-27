using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models;
using MyWebStore.Repositories;

namespace MyWebStore.Controllers
{
    /// <summary>
    /// The HomeController handles the main navigation of the application,
    /// including listing rooms, showing details, and managing CRUD operations
    /// for both rooms and equipment variants.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IRaumRepository _raumrepository;
        private readonly IAusstattungRepository _ausstattungrepository;

        /// <summary>
        /// Constructor injecting the required repositories.
        /// </summary>
        public HomeController(IRaumRepository raumRepository, IAusstattungRepository ausstattungRepository)
        {
            _raumrepository = raumRepository;
            _ausstattungrepository = ausstattungRepository;
        }

        /// <summary>
        /// Displays a list of all rooms.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // Retrieve all rooms from the repository
            var raeume = await _raumrepository.GetAllRaumAsync();
            return View(raeume);
        }

        /// <summary>
        /// Displays detailed information for a specific room.
        /// Also loads all equipment variants to display them on the page.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            // Fetch the room by ID
            Raum? raum = await _raumrepository.GetRaumByIdAsync(id);

            // If room does not exist, redirect back with a message
            if (raum == null)
            {
                TempData["Message"] = "Der Raum konnte nicht gefunden.";
                return RedirectToAction("Index");
            }

            // Load all equipment variants
            var ausstattungsvarianten = await _ausstattungrepository.GetAllAusstattungAsync();

            // Build the view model
            var viewModel = new DetailViewModel
            {
                raum = raum,
                ausstattungsvarianten = ausstattungsvarianten.ToList()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Loads the edit page for either a room or an equipment variant.
        /// </summary>
        public async Task<IActionResult> Edit(string type, int id, int? parentRaumId)
        {
            // Prepare the view model
            var vm = new EditViewModel
            {
                EntityType = type,
                ParentRaumId = parentRaumId
            };

            // Load the correct entity based on the type
            if (type == "Raum")
                vm.Raum = await _raumrepository.GetRaumByIdAsync(id);

            if (type == "Ausstattung")
                vm.Ausstattung = await _ausstattungrepository.GetAusstattungByIdAsync(id);

            return View(vm);
        }

        /// <summary>
        /// Handles the POST request for editing a room or equipment variant.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Edit(EditViewModel vm)
        {
            // If validation fails, reload the entity and return the view
            if (!ModelState.IsValid)
            {
                if (vm.EntityType == "Raum")
                    vm.Raum = await _raumrepository.GetRaumByIdAsync(vm.Raum.Id);

                else if (vm.EntityType == "Ausstattung")
                    vm.Ausstattung = await _ausstattungrepository.GetAusstattungByIdAsync(vm.Ausstattung.Id);

                return View(vm);
            }

            // Update room
            if (vm.EntityType == "Raum" && vm.Raum != null)
            {
                await _raumrepository.UpdateRaumAsync(vm.Raum);
                TempData["Message"] = "Raum erfolgreich aktualisiert.";
                return RedirectToAction("Details", new { id = vm.Raum.Id });
            }

            // Update equipment variant
            if (vm.EntityType == "Ausstattung")
            {
                await _ausstattungrepository.UpdateAusstattungAsync(vm.Ausstattung);
                TempData["Message"] = "Ausstattungsvariante erfolgreich aktualisiert.";
                return RedirectToAction("Details", new { id = vm.ParentRaumId });
            }

            TempData["Message"] = "Fehler: Ungültige Eingabe.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Loads the creation page for either a room or an equipment variant.
        /// </summary>
        public IActionResult Create(string type)
        {
            var vm = new EditViewModel
            {
                EntityType = type,
                Raum = type == "Raum" ? new Raum() : null,
                Ausstattung = type == "Ausstattung" ? new Ausstattungsvariante() : null
            };

            return View(vm);
        }

        /// <summary>
        /// Handles the POST request for creating a room or equipment variant.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(EditViewModel vm)
        {
            // Validation failed → reload empty objects and return view
            if (!ModelState.IsValid)
            {
                if (vm.EntityType == "Raum")
                    vm.Raum ??= new Raum();

                if (vm.EntityType == "Ausstattung")
                    vm.Ausstattung ??= new Ausstattungsvariante();

                return View(vm);
            }

            // Create room
            if (vm.EntityType == "Raum")
            {
                await _raumrepository.AddRaumAsync(vm.Raum);
                TempData["Message"] = "Raum erfolgreich hinzugefügt.";
                return RedirectToAction("Index");
            }

            // Create equipment variant
            if (vm.EntityType == "Ausstattung")
            {
                await _ausstattungrepository.AddAusstattungAsync(vm.Ausstattung);
                TempData["Message"] = "Ausstattungsvariante erfolgreich hinzugefügt.";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Fehler: Ungültige Eingabe.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Deletes a room by ID.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeleteRaum(int id)
        {
            await _raumrepository.DeleteRaumAsync(id);
            TempData["Message"] = "Raum gelöscht.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Deletes an equipment variant by ID.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeleteAusstattung(int id)
        {
            await _ausstattungrepository.DeleteAusstattungAsync(id);
            TempData["Message"] = "Ausstattung gelöscht.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Displays the privacy page.
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Displays an error page with diagnostic information.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel 
            { 
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier 
            });
        }
    }
}
