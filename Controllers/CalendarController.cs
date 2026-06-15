using Microsoft.AspNetCore.Mvc;
using Consultations.Data;
using Consultations.Models;
using System.Linq;

namespace Consultations.Controllers
{
    public class CalendarController : Controller
    {
        private readonly AppDbContext _context;
       

        public CalendarController(
            AppDbContext context
            )
        {
            _context = context;
         
        }

        public IActionResult Index(int? teacherId)
{
    var teachers = _context.Teachers.ToList();

    ViewBag.SelectedTeacherId = teacherId;

    return View(teachers);
}
[HttpGet]
public IActionResult GetBookedTimes(
    string teacherName,
    string date)
{
    var bookedTimes = _context.Bookings
        .Where(b =>
            b.TeacherName == teacherName &&
            b.Date == date)
        .Select(b => b.Time)
        .ToList();

    return Json(bookedTimes);
}
        [HttpPost]
[HttpPost]
public IActionResult CreateBooking(
    string teacherName,
    string subject,
    string date,
    string time)
{
    var email = HttpContext.Session.GetString("UserEmail");

    if (string.IsNullOrEmpty(email))
        return Json(new { success = false });

    int day = int.Parse(date.Split(' ')[0]);

    if (day < DateTime.Now.Day)
        return Json(new { success = false, message = "Прошедшая дата" });

    var exists = _context.Bookings.Any(b =>
        b.TeacherName == teacherName &&
        b.Date == date &&
        b.Time == time);

    if (exists)
        return Json(new { success = false, message = "Занято" });

    var booking = new Booking
    {
        UserEmail = email,
        TeacherName = teacherName,
        Subject = subject,
        Date = date,
        Time = time
    };

    _context.Bookings.Add(booking);
    _context.SaveChanges();

    return Json(new { success = true });
}
    
}
    }
