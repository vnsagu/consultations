namespace Consultations.Models
{
    public class BookingRequest
    {
        public int TeacherId { get; set; }

        public string StudentName { get; set; } = "";

        public int Day { get; set; }

        public string Time { get; set; } = "";
    }
}