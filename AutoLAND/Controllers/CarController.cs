using AutoLAND.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AutoLAND.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarAdService _carService;

        public CarController(ICarAdService carService)
        {
            _carService = carService;
        }

        // GET: /Car
        public async Task<IActionResult> Index()
        {
            var cars = await _carService.GetAllAsync();
            return View(cars);
        }
    }
}
