using Microsoft.AspNetCore.Mvc;
using RentAVehicle.Data;
using RentAVehicle.Models;
using System.Linq;

namespace RentAVehicle.Controllers
{
    public class HomeController : Controller
    {
            private readonly RentAVehicleDbContext _context;

            public HomeController(RentAVehicleDbContext context)
            {
                _context = context;
            }
        
            public IActionResult Index()
            { 
                // Ýlk 3 aracý çekelim (örnek için popüler araçlar)


                var popularVehicles = _context.Vehicles.Take(3).ToList();
                return View(popularVehicles);
            }
        }
}
