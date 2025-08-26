

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAVehicle.Data;
using RentAVehicle.Models;

namespace RentAVehicle.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentAVehicleDbContext _context;

        public CustomerController(RentAVehicleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            returnUrl ??= HttpContext.Session.GetString("LastValidUrl")
               ?? Request.Headers["Referer"].ToString();
            ViewData["ReturnUrl"] = returnUrl; // CSHTML’de hidden input buradan dolacak
            return View();
        }


        // POST: Login
        [HttpPost]
        public IActionResult Login(string email, string password, string? returnUrl = null)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Email == email);

            if (customer == null || !BCrypt.Net.BCrypt.Verify(password, customer.PasswordHash))
            {
                ViewBag.Error = "Geçersiz email veya şifre.";
                ViewData["ReturnUrl"] = returnUrl; // tekrar View’e taşı
                return View();
            }

            HttpContext.Session.SetInt32("CustomerId", customer.Id);
            HttpContext.Session.SetString("CustomerName", customer.FirstName);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl); // örn: /Customer/Profile
            }

            var lastUrl = HttpContext.Session.GetString("LastValidUrl");
            if (!string.IsNullOrEmpty(lastUrl) && Url.IsLocalUrl(lastUrl))
            {
                return Redirect(lastUrl);
            }

            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            returnUrl ??= HttpContext.Session.GetString("LastValidUrl")
                  ?? Request.Headers["Referer"].ToString();
            ViewData["ReturnUrl"] = returnUrl; // View’e gönderiyoruz
            return View();
        }

        // POST: Register
        [HttpPost]
        public IActionResult Register(string name, string surname, string licenceNo, string phone, string email, string password, string? returnUrl = null)
        {
            if (_context.Customers.Any(c => c.Email == email))
            {
                ViewBag.Error = "Bu email ile kayıtlı bir kullanıcı zaten var.";
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var customer = new Customer(name, surname, licenceNo, phone, email, hashedPassword);

            _context.Customers.Add(customer);
            _context.SaveChanges();

            // Otomatik login
            HttpContext.Session.SetInt32("CustomerId", customer.Id);
            HttpContext.Session.SetString("CustomerName", customer.FirstName);

            // 🔑 Öncelik returnUrl
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Fallback: Session’dan LastValidUrl
            var lastUrl = HttpContext.Session.GetString("LastValidUrl");
            if (!string.IsNullOrEmpty(lastUrl) && Url.IsLocalUrl(lastUrl))
            {
                return Redirect(lastUrl);
            }

            // Son çare → Home
            return RedirectToAction("Index", "Home");
        }

        //GET: Profile
        [HttpGet]
                public IActionResult Profile()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Customer", new { returnUrl = Request.Path });
            }

            var customer = _context.Customers
                .Include(c => c.Rentals)
                .ThenInclude(r => r.Vehicle)
                .FirstOrDefault(c => c.Id == customerId);

            if (customer == null)
            {
                return RedirectToAction("Login", "Customer");
            }

            return View(customer);
        }

        // GET: Logout
        public IActionResult Logout()
        {
            var lastUrl = HttpContext.Session.GetString("LastValidUrl");
            HttpContext.Session.Clear();

            if (!string.IsNullOrEmpty(lastUrl) && Url.IsLocalUrl(lastUrl))
            {
                // Eğer returnUrl kullanıcıya özel (Profile, Manage, Rental/Create vs.) ise
                if (lastUrl.Contains("Profile") || lastUrl.Contains("Manage") || lastUrl.Contains("Rental"))
                {
                    return RedirectToAction("Index", "Home");
                }

            }
            return Redirect(lastUrl);
        }
    }
}

