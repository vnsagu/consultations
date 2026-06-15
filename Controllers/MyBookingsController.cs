using Microsoft.AspNetCore.Mvc;
using Consultations.Data;

namespace Consultations.Controllers
{
    public class MyBookingsController : Controller
    {
        private readonly AppDbContext _context;

        public MyBookingsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
{
    var email =
        HttpContext.Session.GetString("UserEmail");

    Console.WriteLine("EMAIL = " + email);

    if (string.IsNullOrEmpty(email))
        return RedirectToAction("Login", "Account");

    var bookings = _context.Bookings
        .Where(x => x.UserEmail == email)
        .ToList();

    return View(bookings);
}
[HttpPost]
public IActionResult Delete(int id)
{
    var email =
        HttpContext.Session.GetString("UserEmail");

    if (string.IsNullOrEmpty(email))
        return RedirectToAction("Login", "Account");

    var booking = _context.Bookings
        .FirstOrDefault(x =>
            x.Id == id &&
            x.UserEmail == email);

    if (booking == null)
        return NotFound();

    _context.Bookings.Remove(booking);
    _context.SaveChanges();

    return RedirectToAction("Index");
}
    }
    
}