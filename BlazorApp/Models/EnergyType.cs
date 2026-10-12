namespace BlazorApp.Models
{
    // Contrat de lecture de l'API (WebAPI.Models.EnergyType) : le front n'a pas de
    // référence vers le projet WebAPI, il désérialise donc sa propre copie du DTO.
    public class EnergyType
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public float ProductionKwh { get; set; }

        public string Description { get; set; } = string.Empty;

        public float SharePercentage { get; set; }
    }
}
