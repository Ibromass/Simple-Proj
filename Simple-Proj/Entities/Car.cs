namespace Simple_Proj.Entities
{
    public class Car
    {
        public Guid Id { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
     
    }
}
