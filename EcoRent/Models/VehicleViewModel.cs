namespace EcoRent.Models
{
    public class VehicleViewModel
    {
        public int VehicleID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? FuelType { get; set; }
        public decimal DailyRate { get; set; }
        public string? EcoRating { get; set; }
        public string? Status { get; set; }
        public string? ImageUrl { get; set; }
        public bool Persisted { get; set; }
    }
}
