namespace Consultations.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // старые поля
        public int TeacherId { get; set; }

        public string StudentName { get; set; } = "";

        public DateTime DateTime { get; set; }

        // новые поля для Моих записей
        public string UserEmail { get; set; } = "";

        public string TeacherName { get; set; } = "";

        public string Subject { get; set; } = "";

        public string Date { get; set; } = "";

        public string Time { get; set; } = "";
    }
}