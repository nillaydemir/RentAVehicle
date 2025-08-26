using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAVehicle.Data;
using RentAVehicle.Models;
using RentAVehicle.ViewModels;

namespace RentAVehicle.Controllers
{
    public class VehicleController : Controller
    {
        private readonly RentAVehicleDbContext _context;

        public VehicleController(RentAVehicleDbContext context)
        {
            _context = context;
        }

        // GET: Vehicle
        public IActionResult Index()
        {
            var vehicles = _context.Vehicles.ToList();
            return View(vehicles);
        }

        // GET: Vehicle/Details/5
        public IActionResult Details(int id)
        { 
            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == id);
  
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        public IActionResult Success(DateTime startDate, DateTime endDate, decimal totalPrice)
        {
            ViewBag.StartDate = startDate.ToString("dd.MM.yyyy");
            ViewBag.EndDate = endDate.ToString("dd.MM.yyyy");
            ViewBag.TotalFee = totalPrice;
            return View();
        }
    }
}
