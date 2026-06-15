namespace Consultations.Models
{
    public class Consultation
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public DateTime Date { get; set; }
    }
}