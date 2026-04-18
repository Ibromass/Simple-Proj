using Microsoft.EntityFrameworkCore;
using Simple_Proj.Entities;
namespace Simple_Proj.DTOs
{
    public class CarDTO
    {
        public Guid Id { get; set; }
        public required string PlateNumber { get; set; }
        public required string Model { get; set; }
        public required string Brand { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
