using Microsoft.AspNetCore.Mvc;
using VoidStudio.Data;
using Microsoft.EntityFrameworkCore;
using VoidStudio.Models;
using Microsoft.AspNetCore.Hosting;
using System.Linq;

namespace VoidStudio.Controllers
{
    public class AdminController : Controller
    {


        private readonly ApplicationDbContext _context;

        private readonly IWebHostEnvironment _environment;

        public AdminController(
    ApplicationDbContext context,
    IWebHostEnvironment environment)
        {
            _context = context;

            _environment = environment;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Artists = _context.Artists?.ToList() ?? new List<Artist>(),
                Reviews = _context.Reviews?.ToList() ?? new List<Review>(),
                Bookings = _context.Bookings?.ToList() ?? new List<Booking>(),
                TattooWorks = _context.TattooWorks?.ToList() ?? new List<TattooWork>()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteBooking(int id)
        {
            var booking =
                _context.Bookings.Find(id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult DeleteReview(int id)
        {
            var review =
                _context.Reviews.Find(id);

            if (review != null)
            {
                _context.Reviews.Remove(review);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteArtist(int id)
        {
            var artist =
                _context.Artists.Find(id);

            if (artist != null)
            {
                _context.Artists.Remove(artist);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteTattooWork(int id)
        {
            var work =
                _context.TattooWorks.Find(id);

            if (work != null)
            {
                _context.TattooWorks.Remove(work);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CreateArtist(
    Artist artist,
    IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(ImageFile.FileName);

                string path =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        fileName);

                using (var stream =
                       new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                artist.ImageUrl =
                    "/uploads/" + fileName;
            }

            _context.Artists.Add(artist);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTattooWork(
    TattooWork tattooWork,
    IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(ImageFile.FileName);

                string path =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        fileName);

                using (var stream =
                       new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                tattooWork.ImageUrl =
                    "/uploads/" + fileName;
            }

            _context.TattooWorks.Add(tattooWork);

            if (!_context.Artists.Any(a => a.Id == tattooWork.ArtistId))
            {
                return BadRequest("Artist not found");
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
