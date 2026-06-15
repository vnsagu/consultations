using Microsoft.AspNetCore.Mvc;
using Consultations.Data;
using Consultations.Models;
using Microsoft.AspNetCore.Hosting;

namespace Consultations.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public ProfileController(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var email =
                HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user =
                _context.Users.FirstOrDefault(x => x.Email == email);

            var bookingsCount =
                _context.Bookings.Count(x => x.UserEmail == email);
            var lastBooking =
                _context.Bookings
                .Where(x => x.UserEmail == email)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
            ViewBag.BookingsCount =
                bookingsCount;
            ViewBag.LastTeacher =
                 lastBooking?.TeacherName ?? "-";

            ViewBag.LastBookings =
                _context.Bookings
                .Where(x => x.UserEmail == email)
                .OrderByDescending(x => x.Id)
                .Take(3)
                .ToList();
        return View(user);
        }
       
        [HttpPost]
        public IActionResult Save(User model)
        {
            var user =
                _context.Users.FirstOrDefault(x => x.Id == model.Id);

            if (user == null)
                return RedirectToAction("Index");

            user.Name = model.Name;
            user.Email = model.Email;

            user.Phone = model.Phone ?? "";
            user.BirthDate = model.BirthDate;
            user.About = string.IsNullOrWhiteSpace(model.About)
                ? ""
                : model.About;
            _context.SaveChanges();
            HttpContext.Session.SetString(
                "UserName",
                user.Name);

            HttpContext.Session.SetString(
                "UserEmail",
                user.Email);
            HttpContext.Session.SetString(
                "UserEmail",
                user.Email);

            return RedirectToAction("Index");
        }
        [HttpPost]
public async Task<IActionResult> UploadAvatar(IFormFile avatar)
{
    var email =
        HttpContext.Session.GetString("UserEmail");

    if (string.IsNullOrEmpty(email))
        return RedirectToAction("Login", "Account");

    var user =
        _context.Users.FirstOrDefault(x => x.Email == email);

    if (user == null)
        return RedirectToAction("Index");

    if (avatar != null)
    {
        var fileName =
            Guid.NewGuid() +
            Path.GetExtension(avatar.FileName);

        var path =
            Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "avatars",
                fileName);

        using (var stream = new FileStream(path, FileMode.Create))
        {
            await avatar.CopyToAsync(stream);
        }

        user.Avatar =
            "/uploads/avatars/" + fileName;

        _context.SaveChanges();
    }

    return RedirectToAction("Index");
}

    [HttpPost]
public async Task<IActionResult> UploadCroppedAvatar(string image)
{
    var email =
        HttpContext.Session.GetString("UserEmail");

    if (string.IsNullOrEmpty(email))
        return Json(new { success = false });

    var user =
        _context.Users.FirstOrDefault(x => x.Email == email);

    if (user == null)
        return Json(new { success = false });

    if (string.IsNullOrEmpty(image))
        return Json(new { success = false });

    var base64 =
        image.Split(',')[1];

    byte[] bytes =
        Convert.FromBase64String(base64);

    var fileName =
        Guid.NewGuid() + ".png";

    var folder =
        Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "avatars");

    if (!Directory.Exists(folder))
    {
        Directory.CreateDirectory(folder);
    }

    var path =
        Path.Combine(folder, fileName);

    await System.IO.File.WriteAllBytesAsync(path, bytes);

    user.Avatar =
        "/uploads/avatars/" + fileName;

    _context.SaveChanges();

    return Json(new
    {
        success = true
    });
}
}
}