using Microsoft.AspNetCore.Mvc;
using Consultations.Data;
using Consultations.Models;

namespace Consultations.Controllers
{
public class ConsultationsController : Controller
{
private readonly AppDbContext _context;


    public ConsultationsController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? subject)
    {
        var teachers = _context.Teachers.AsQueryable();

        if (!string.IsNullOrEmpty(subject))
        {
            teachers = teachers.Where(t => t.Subject == subject);
        }

        return View(teachers.ToList());
    }

    public IActionResult Test()
    {
        var teachers = _context.Teachers.ToList();

        foreach (var teacher in teachers)
        {
            Console.WriteLine($"{teacher.Id} | {teacher.FullName}");
        }

        return Content("Готово");
    }

    public IActionResult FillSubjects()
    {
        var teacher1 = _context.Teachers.FirstOrDefault(x => x.Id == 1);
        if (teacher1 != null)
        {
            teacher1.Subject = "Математика";
            teacher1.Description = "Подготовка к ОГЭ и ЕГЭ по математике";
        }

        var teacher2 = _context.Teachers.FirstOrDefault(x => x.Id == 2);
        if (teacher2 != null)
        {
            teacher2.Subject = "Английский язык";
            teacher2.Description = "Разговорный английский и подготовка к экзаменам";
        }

        var teacher3 = _context.Teachers.FirstOrDefault(x => x.Id == 3);
        if (teacher3 != null)
        {
            teacher3.Subject = "Информатика";
            teacher3.Description = "Программирование и подготовка к ЕГЭ";
        }

        var teacher4 = _context.Teachers.FirstOrDefault(x => x.Id == 4);
        if (teacher4 != null)
        {
            teacher4.Subject = "Физика";
            teacher4.Description = "Физика для школы, ОГЭ и ЕГЭ";
        }

        _context.SaveChanges();

        return Content("Готово");
    }
   public IActionResult AddTeachers()
{
    if (!_context.Teachers.Any(x => x.FullName == "Андрей Морозов"))
    {
        _context.Teachers.AddRange(

            new Teacher
            {
                FullName = "Андрей Морозов",
                Subject = "Математика",
                Description = "Подготовка к ЕГЭ по математике",
                Price = 1800,
                AvailableTimes = "09:00,10:00,11:00,12:00"
            },

            new Teacher
            {
                FullName = "Елена Белова",
                Subject = "Английский язык",
                Description = "Разговорный английский и подготовка к экзаменам",
                Price = 1700,
                AvailableTimes = "13:00,14:00,15:00,16:00"
            },

            new Teacher
            {
                FullName = "Дмитрий Соколов",
                Subject = "Python",
                Description = "Программирование на Python с нуля",
                Price = 2000,
                AvailableTimes = "10:00,12:00,14:00,18:00"
            },

            new Teacher
            {
                FullName = "Ольга Васильева",
                Subject = "Базы данных",
                Description = "SQL и проектирование баз данных",
                Price = 1900,
                AvailableTimes = "09:30,11:30,15:30,17:30"
            },

            new Teacher
            {
                FullName = "Сергей Кузнецов",
                Subject = "Маркетинг",
                Description = "Интернет-маркетинг и продвижение",
                Price = 1800,
                AvailableTimes = "10:00,11:00,16:00,17:00"
            },

            new Teacher
            {
                FullName = "Мария Орлова",
                Subject = "Микроэкономика",
                Description = "Экономика для студентов и школьников",
                Price = 1800,
                AvailableTimes = "15:00,16:00,17:00,18:00"
            },

            new Teacher
            {
                FullName = "Алексей Новиков",
                Subject = "Информатика",
                Description = "Подготовка к ОГЭ и ЕГЭ по информатике",
                Price = 1900,
                AvailableTimes = "09:00,11:00,13:00,15:00"
            },

            new Teacher
            {
                FullName = "Виктор Павлов",
                Subject = "Физика",
                Description = "Физика и решение сложных задач",
                Price = 1900,
                AvailableTimes = "10:00,12:00,16:00,18:00"
            }
        );

        _context.SaveChanges();
    }

    return Content("Преподаватели добавлены");
}
    public IActionResult FillTimes()
{
    var teacher1 = _context.Teachers.FirstOrDefault(x => x.Id == 1);
    if (teacher1 != null)
        teacher1.AvailableTimes = "09:00,10:00,11:00,12:00";

    var teacher2 = _context.Teachers.FirstOrDefault(x => x.Id == 2);
    if (teacher2 != null)
        teacher2.AvailableTimes = "13:00,14:00,15:00,16:00";

    var teacher3 = _context.Teachers.FirstOrDefault(x => x.Id == 3);
    if (teacher3 != null)
        teacher3.AvailableTimes = "10:00,12:00,14:00,18:00";

    var teacher4 = _context.Teachers.FirstOrDefault(x => x.Id == 4);
    if (teacher4 != null)
        teacher4.AvailableTimes = "09:30,11:30,15:30,17:30";

    _context.SaveChanges();

    return Content("Время обновлено");
}
    public IActionResult ShowTeachers()
{
    var result = "";

    foreach (var t in _context.Teachers.ToList())
    {
        result += $"{t.Id} | {t.FullName} | {t.Subject}<br>";
    }

    return Content(result, "text/html");
}
    public IActionResult Details(int id)
    {
        var teacher = _context.Teachers.FirstOrDefault(t => t.Id == id);

        if (teacher == null)
        {
            return NotFound();
        }

        return View(teacher);
    }

    [HttpPost]
    public IActionResult CreateBooking([FromBody] BookingRequest request)
    {
        var bookingDate = DateTime.SpecifyKind(
    new DateTime(
        2026,
        6,
        request.Day,
        int.Parse(request.Time.Split(':')[0]),
        0,
        0),
    DateTimeKind.Utc);

        var exists = _context.Bookings.Any(x =>
            x.TeacherId == request.TeacherId &&
            x.DateTime == bookingDate);

        if (exists)
        {
            return Content("Это время уже занято!");
        }

        var teacher = _context.Teachers
    .FirstOrDefault(t => t.Id == request.TeacherId);

var email =
    HttpContext.Session.GetString("UserEmail");

var booking = new Booking
{
    TeacherId = request.TeacherId,
    StudentName = request.StudentName,
    DateTime = bookingDate,

    UserEmail = email ?? "",

    TeacherName = teacher?.FullName ?? "",

    Subject = teacher?.Subject ?? "",

    Date = $"{request.Day} июня",

    Time = request.Time
};

        _context.Bookings.Add(booking);
        _context.SaveChanges();

        return Content("Запись успешно создана!");
    }

    [HttpGet]
    public IActionResult GetBookings(int teacherId, int day)
    {
        var bookings = _context.Bookings
            .Where(b =>
                b.TeacherId == teacherId &&
                b.DateTime.Day == day)
            .Select(b => b.DateTime.ToString("HH:mm"))
            .ToList();

        return Json(bookings);
    }
}

}
