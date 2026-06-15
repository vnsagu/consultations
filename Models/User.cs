namespace Consultations.Models
{
    public class User
     {
            public int Id { get; set; }

            public string Name { get; set; } = "";

            public string Email { get; set; } = "";

            public string Password { get; set; } = "";

            public string Role { get; set; } = "User";

            public string Avatar { get; set; } = "";

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateOnly? BirthDate { get; set; }

            public string Phone { get; set; } = "";

            public string About { get; set; } = "";
            
    }

}