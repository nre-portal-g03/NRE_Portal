namespace WebAPI.Models
{
    public class EnergyType
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public float ProductionKwh { get; set; }

        public string Description { get; set; } = string.Empty;

        public float SharePercentage { get; set; }
    }
}
