using AutoLAND.Data;
using AutoLAND.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
 
namespace AutoLAND.Controllers
{
    public class CarAdController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarAdController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================
        // LISTA OGLASA
        // ==========================
        public async Task<IActionResult> Index()
        {
            var ads = await _context.CarAds
                .Include(c => c.Model)
                    .ThenInclude(m => m.Make)
                .Include(c => c.Images)
                .ToListAsync();

            return View(ads);
        }

        // ==========================
        // CREATE - GET
        // ==========================
        [Authorize]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        // ==========================
        // CREATE - POST
        // ==========================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]

     
        public async Task<IActionResult> Create(CarAd model, List<IFormFile> images)
        {
            Console.WriteLine(">>> CREATE POST POZVAN <<<");

            // 1️⃣ PROVERA LOGIN KORISNIKA
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Console.WriteLine("USER ID: " + (userId ?? "NULL"));

            // 2️⃣ MODELSTATE DEBUG
            if (!ModelState.IsValid)
            {
                Console.WriteLine(">>> MODELSTATE INVALID <<<");

                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"{state.Key} => {error.ErrorMessage}");
                    }
                }

                await LoadDropdowns();
                return View(model);
            }

            // 3️⃣ OBAVEZNA POLJA (DA NE PADNE SQL)
            model.OwnerId = userId!;
            model.CreatedAt = DateTime.UtcNow;
            model.ViewsCount = 0; // ⬅️ BITNO
            model.Images = new List<CarImage>();

            // 4️⃣ UPLOAD SLIKA
            if (images != null && images.Count > 0)
            {
                var uploadPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                foreach (var image in images)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await image.CopyToAsync(stream);

                    model.Images.Add(new CarImage
                    {
                        ImagePath = "/uploads/" + fileName
                    });
                }
            }

            // 5️⃣ SAVE U BAZU (TRY/CATCH)
            try
            {
                _context.CarAds.Add(model);
                await _context.SaveChangesAsync();

                Console.WriteLine(">>> USPESNO SACUVANO U BAZU <<<");
            }
            catch (Exception ex)
            {
                Console.WriteLine(">>> GRESKA PRI SAVECHANGES <<<");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // AJAX - MODELI PO MARCI
        // ==========================
        [HttpGet]
        public async Task<IActionResult> GetModelsByMake(int makeId)
        {
            var models = await _context.CarModels
                .Where(m => m.CarMakeId == makeId)
                .Select(m => new
                {
                    id = m.Id,
                    name = m.Name
                })
                .ToListAsync();

            return Json(models);
        }

        // ==========================
        // DROPDOWNS IZ BAZE
        // ==========================
        private async Task LoadDropdowns()
        {
            ViewBag.FuelTypes = new SelectList(
                await _context.FuelTypes.ToListAsync(),
                "Id", "Name");

            ViewBag.BodyTypes = new SelectList(
                await _context.BodyTypes.ToListAsync(),
                "Id", "Name");

            ViewBag.TransmissionTypes = new SelectList(
                await _context.TransmissionTypes.ToListAsync(),
                "Id", "Name");

            ViewBag.Makes = new SelectList(
                await _context.CarMakes.ToListAsync(),
                "Id", "Name");
        }
    }
}
