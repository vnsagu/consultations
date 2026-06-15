using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Consultations.Models;
using Consultations.Data;

namespace Consultations.Controllers
{
    public class HomeController : Controller
    {
       private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TeachersCount = _context.Teachers.Count();

            var teachers = _context.Teachers.ToList();

            int daysInMonth =
                DateTime.DaysInMonth(
                    DateTime.Now.Year,
                    DateTime.Now.Month);

            int remainingDays =
                daysInMonth - DateTime.Now.Day + 1;

            int totalSlots = teachers.Sum(t =>
            {
                if (string.IsNullOrWhiteSpace(t.AvailableTimes))
                    return 0;

                return t.AvailableTimes
                    .Split(',')
                    .Length * remainingDays;
            });

            int bookedSlots =
                _context.Bookings.Count();

            ViewBag.AvailableSlotsCount =
                totalSlots - bookedSlots;

            ViewBag.BookingsCount = _context.Bookings.Count();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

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