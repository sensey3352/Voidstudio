using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using VoidStudio.Models;
using VoidStudio.Data;
using System.Linq;

namespace VoidStudio.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;


        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index(bool success = false)
        {
            var model = new HomeViewModel
            {
                TattooWorks = _context.TattooWorks.ToList(),
                Artists = _context.Artists.ToList(),
                Reviews = _context.Reviews.ToList()
            };

            ViewBag.Success = success;

            int artistsCount = _context.Artists.Count();
            int maxPerDay = artistsCount * 2;

            ViewBag.BlockedDates = _context.Bookings
                .GroupBy(b => b.BookingDate.Date)
                .Where(g => g.Count() >= maxPerDay)
                .Select(g => g.Key.ToString("yyyy-MM-dd"))
                .ToList();

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult CreateReview(Review review)
        {
            _context.Reviews.Add(review);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CreateBooking(Booking booking)
        {

            _context.Bookings.Add(booking);

            _context.SaveChanges();

            return RedirectToAction("Index", new { success = true });
        }
    }

}
