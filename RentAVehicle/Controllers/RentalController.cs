//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using RentAVehicle.Data;
//using RentAVehicle.Models;
//using RentAVehicle.ViewModels;

//namespace RentAVehicle.Controllers
//{
//    public class RentalController : Controller
//    {
//        private readonly RentAVehicleDbContext _context;

//        public RentalController(RentAVehicleDbContext context)
//        {
//            _context = context;
//        }


//        [HttpGet]
//        public IActionResult Create(int vehicleId)
//        {
//            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == vehicleId);
//            if (vehicle == null) return NotFound();

//            var vm = new RentalViewModel
//            {
//                VehicleId = vehicle.Id,
//                DailyFee = vehicle.DailyFee,
//                StartDate = DateTime.Today,
//                EndDate = DateTime.Today.AddDays(1),
//                Vehicle = vehicle
//            };

//            return View(vm);
//        }

//        [HttpPost]
//        public IActionResult Create(RentalViewModel model)
//        {
//            // 0. Araç kontrolü
//            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == model.VehicleId);
//            if (vehicle == null)
//            {
//                TempData["Error"] = "Araç bulunamadı.";
//                return RedirectToAction("Index", "Vehicle");
//            }

//            // 1. Müşteri kontrolü
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            if (customerId == null)
//            {
//                TempData["Error"] = "Kiralama yapabilmek için giriş yapmalısınız.";
//                return RedirectToAction("Login", "Customer");
//            }

//            var customer = _context.Customers.Find(customerId);
//            if (customer == null)
//            {
//                TempData["Error"] = "Müşteri bulunamadı.";
//                return RedirectToAction("Index", "Vehicle");
//            }

//            // 2. Ehliyet tipi kontrolü
//            if (!IsLicenceValid(customer.LicenceType, vehicle.VehicleType))
//            {
//                TempData["Error"] = $"Bu aracı kiralamak için uygun ehliyetiniz bulunmuyor.";
//                return RedirectToAction("Create", new { vehicleId = vehicle.Id });
//            }

//            // 3. Tarih kontrolü
//            if (model.StartDate < DateTime.Today)
//            {
//                TempData["Error"] = "Kiralama başlangıcı bugün veya sonrasında olmalıdır!";
//                return RedirectToAction("Create", new { vehicleId = vehicle.Id });
//            }

//            if (model.StartDate > model.EndDate)
//            {
//                TempData["Error"] = "Bitiş tarihi, başlangıç tarihinden sonra olmalıdır.";
//                return RedirectToAction("Create", new { vehicleId = vehicle.Id });
//            }

//            // 4. Müsaitlik kontrolü
//            bool isAvailable = !_context.Rentals.Any(r =>
//                r.VehicleId == vehicle.Id &&
//                (
//                    (model.StartDate >= r.StartDate && model.StartDate < r.EndDate) ||
//                    (model.EndDate > r.StartDate && model.EndDate <= r.EndDate) ||
//                    (model.StartDate <= r.StartDate && model.EndDate >= r.EndDate)
//                ));

//            if (!isAvailable)
//            {
//                TempData["Error"] = "Seçilen tarihlerde araç müsait değil.";
//                return RedirectToAction("Create", new { vehicleId = vehicle.Id });
//            }

//            // 5. Kiralama ekleme
//            var days = (model.EndDate - model.StartDate).Days;
//            var totalFee = (days + 1) * vehicle.DailyFee;

//            var rental = new Rental(vehicle, customer, model.StartDate, model.EndDate, DateTime.Now);

//            _context.Rentals.Add(rental);
//            _context.SaveChanges();


//            return RedirectToAction("Success", "Vehicle",
//                new { startDate = model.StartDate, endDate = model.EndDate, totalPrice = totalFee });
//        }


//        [HttpGet]
//        public IActionResult Manage(int id)
//        {
//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            if (customerId == null)
//            {
//                // Kullanıcı giriş yapmamışsa Login sayfasına yönlendir
//                return RedirectToAction("Login", "Customer", new { returnUrl = Request.Path });
//            }
//            var rental = _context.Rentals
//                .Include(r => r.Vehicle)
//                .FirstOrDefault(r => r.Id == id);

//            if (rental == null) return NotFound();

//            // Sadece aktif/geçerli kiralamaları göster
//            if (rental.EndDate < DateTime.Today)
//            {
//                return RedirectToAction("Profile", "Customer");
//            }

//            return View("Manage", rental);
//        }


//        [HttpPost]
//        public IActionResult UpdateEndDate(int id, DateTime newEndDate)
//        {

//            var customerId = HttpContext.Session.GetInt32("CustomerId");
//            if (customerId == null)
//            {
//                // Kullanıcı giriş yapmamışsa Login sayfasına yönlendir
//                return RedirectToAction("Login", "Customer", new { returnUrl = Request.Path });
//            }
//            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
//            if (rental == null) return NotFound();

//            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == rental.VehicleId);
//            if (vehicle == null) return BadRequest("Araç bulunamadı.");

//            // Müsaitlik kontrolü
//            bool isAvailable = !_context.Rentals.Any(r =>
//                r.VehicleId == vehicle.Id &&
//                r.Id != rental.Id &&
//                r.StartDate <= newEndDate &&
//                r.EndDate >= rental.StartDate);

//            if (rental.StartDate > newEndDate)
//            {
//                TempData["ErrorMessage"] = "Bitiş tarihi başlangıç tarihinden önce olamaz";
//                return View("Manage", rental);
//            }

//            if (!isAvailable)
//            {
//                TempData["ErrorMessage"] = "Seçtiğiniz tarihlerde araç müsait değil!";
//                return View("Manage", rental);
//            }
//            if (newEndDate == rental.EndDate)
//            {
//                TempData["ErrorMessage"] = "Güncellemek için yeni bir tarih giriniz!";
//                return View("Manage", rental);
//            }
//            // Güncelle
//            if (newEndDate >= rental.StartDate)
//            {
//                rental.EndDate = newEndDate;
//                rental.TotalFee = ((newEndDate - rental.StartDate).Days + 1) * vehicle.DailyFee;

//                TempData["SuccessMessage"] = "Tarih güncellemesi başarıyla yapıldı!";
//                _context.SaveChanges();
//            }

//            return View("Manage", rental);
//        }

//        // ------------------- [POST] Cancel -------------------
//        [HttpPost]
//        public IActionResult Cancel(int id)
//        {

//            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
//            if (rental == null) return NotFound();

//            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == rental.VehicleId);
//            if (vehicle != null) vehicle.IsAvailable = true;

//            _context.Rentals.Remove(rental);
//            _context.SaveChanges();

//            TempData["SuccessMessage"] = "Kiralama iptali başarıyla yapıldı!";
//            return RedirectToAction("Profile", "Customer");
//        }

//        // ------------------- Licence Validation -------------------
//        private bool IsLicenceValid(string licenceType, string vehicleType)
//        {
//            if (vehicleType == "Car" && (licenceType == "B" || licenceType == "C")) return true;
//            if (vehicleType == "Motorcycle" && licenceType == "A") return true;
//            if (vehicleType == "Truck" && licenceType == "C") return true;

//            return false;
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAVehicle.Data;
using RentAVehicle.Models;
using RentAVehicle.ViewModels;

namespace RentAVehicle.Controllers
{
    public class RentalController : Controller
    {
        private readonly RentAVehicleDbContext _context;

        public RentalController(RentAVehicleDbContext context)
        {
            _context = context;
        }

        // ------------------- [GET] Create -------------------
        [HttpGet]
        public IActionResult Create(int vehicleId)
        {
            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return NotFound();

            var vm = new RentalViewModel
            {
                VehicleId = vehicle.Id,
                DailyFee = vehicle.DailyFee,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                Vehicle = vehicle
            };

            return View(vm);
        }

        // ------------------- [POST] Create -------------------
        [HttpPost]
        public IActionResult Create(RentalViewModel model)
        {
            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == model.VehicleId);
            if (!IsValidForRental(model, vehicle, out var customer))
            {
                // Validasyon başarısız → aynı sayfayı tekrar göster
                model.Vehicle = vehicle;
                return View(model);
            }

            // Buraya gelmişse validasyon başarılıdır → kayıt ekle
            var days = (model.EndDate - model.StartDate).Days;
            var totalFee = (days + 1) * vehicle.DailyFee;

            var rental = new Rental(vehicle, customer, model.StartDate, model.EndDate, DateTime.Now);

            _context.Rentals.Add(rental);
            _context.SaveChanges();

            return RedirectToAction("Success", "Vehicle",
                new { startDate = model.StartDate, endDate = model.EndDate, totalPrice = totalFee });
        }

        // ------------------- Validasyon Methodu -------------------
        private bool IsValidForRental(RentalViewModel model, Vehicle? vehicle, out Customer? customer)
        {
            customer = null;

            // 0. Araç kontrolü
            if (vehicle == null)
            {
                TempData["Error"] = "Araç bulunamadı.";
                return false;
            }

            // 1. Müşteri kontrolü
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
            {
                TempData["Error"] = "Kiralama yapabilmek için giriş yapmalısınız.";
                return false;
            }

            customer = _context.Customers.Find(customerId);
            if (customer == null)
            {
                TempData["Error"] = "Müşteri bulunamadı.";
                return false;
            }

            // 2. Ehliyet tipi kontrolü
            if (!IsLicenceValid(customer.LicenceType, vehicle.VehicleType))
            {
                TempData["Error"] = "Bu aracı kiralamak için uygun ehliyetiniz yok.";
                return false;
            }

            // 3. Tarih kontrolü
            if (model.StartDate < DateTime.Today)
            {
                TempData["Error"] = "Kiralama başlangıcı bugün veya sonrasında olmalıdır.";
                return false;
            }

            if (model.StartDate > model.EndDate)
            {
                TempData["Error"] = "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.";
                return false;
            }

            // 4. Müsaitlik kontrolü
            bool isAvailable = !_context.Rentals.Any(r =>
                r.VehicleId == vehicle.Id &&
                (
                    (model.StartDate >= r.StartDate && model.StartDate < r.EndDate) ||
                    (model.EndDate > r.StartDate && model.EndDate <= r.EndDate) ||
                    (model.StartDate <= r.StartDate && model.EndDate >= r.EndDate)
                ));

            if (!isAvailable)
            {
                TempData["Error"] = "Seçilen tarihlerde araç müsait değil.";
                return false;
            }

            return true;
        }

        // ------------------- [GET] Manage -------------------
        [HttpGet]
        public IActionResult Manage(int id)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer", new { returnUrl = Request.Path });

            var rental = _context.Rentals
                .Include(r => r.Vehicle)
                .FirstOrDefault(r => r.Id == id);

            if (rental == null) return NotFound();

            if (rental.EndDate < DateTime.Today)
                return RedirectToAction("Profile", "Customer");

            return View("Manage", rental);
        }

        // ------------------- [POST] Update EndDate -------------------
        [HttpPost]
        public IActionResult UpdateEndDate(int id, DateTime newEndDate)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer", new { returnUrl = Request.Path });

            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == rental.VehicleId);
            if (vehicle == null) return BadRequest("Araç bulunamadı.");

            bool isAvailable = !_context.Rentals.Any(r =>
                r.VehicleId == vehicle.Id &&
                r.Id != rental.Id &&
                r.StartDate <= newEndDate &&
                r.EndDate >= rental.StartDate);

            if (rental.StartDate > newEndDate)
            {
                TempData["ErrorMessage"] = "Bitiş tarihi başlangıç tarihinden önce olamaz";
                return View("Manage", rental);
            }

            if (!isAvailable)
            {
                TempData["ErrorMessage"] = "Seçtiğiniz tarihlerde araç müsait değil!";
                return View("Manage", rental);
            }
            if (newEndDate == rental.EndDate)
            {
                TempData["ErrorMessage"] = "Güncellemek için yeni bir tarih giriniz!";
                return View("Manage", rental);
            }

            if (newEndDate >= rental.StartDate)
            {
                rental.EndDate = newEndDate;
                rental.TotalFee = ((newEndDate - rental.StartDate).Days + 1) * vehicle.DailyFee;
                TempData["SuccessMessage"] = "Tarih güncellemesi başarıyla yapıldı!";
                _context.SaveChanges();
            }

            return View("Manage", rental);
        }

        // ------------------- [POST] Cancel -------------------
        [HttpPost]
        public IActionResult Cancel(int id)
        {
            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == rental.VehicleId);
            if (vehicle != null) vehicle.IsAvailable = true;

            _context.Rentals.Remove(rental);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Kiralama iptali başarıyla yapıldı!";
            return RedirectToAction("Profile", "Customer");
        }
        [HttpPost]
        public IActionResult CheckRental([FromBody] RentalViewModel model)
        {
            var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == model.VehicleId);
            if (!IsValidForRental(model, vehicle, out var customer))
            {
                return Json(new { success = false, message = TempData["Error"] });
            }

            return Json(new { success = true });
        }

        // ------------------- Licence Validation -------------------
        private bool IsLicenceValid(string licenceType, string vehicleType)
        {
            if (vehicleType == "Car" && (licenceType == "B" || licenceType == "C")) return true;
            if (vehicleType == "Motorcycle" && licenceType == "A") return true;
            if (vehicleType == "Truck" && licenceType == "C") return true;
            return false;
        }
    }
}
