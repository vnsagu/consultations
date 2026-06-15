namespace Consultations.Models
{
    public class Teacher
    {
        public string AvailableTimes { get; set; } = "";
        public int Age { get; set; }

        public string About { get; set; } = "";

        public string Education { get; set; } = "";
        public string Avatar { get; set; } = "";
        public int ExperienceYears { get; set; }
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public string Subject { get; set; } = "";
    }
}