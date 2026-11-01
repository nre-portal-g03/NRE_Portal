namespace BlazorApp.Models
{
    // Contrat de lecture de l'API (WebAPI.Models.EnergyType) : le front n'a pas de
    // référence vers le projet WebAPI, il désérialise donc sa propre copie du DTO.
    /// <summary>Contrat de lecture d’un type d’énergie fourni par la WebAPI.</summary>
    public class EnergyType
    {
        /// <summary>Identifiant technique.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Nom affiché.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Production annuelle en kWh.</summary>
        public float ProductionKwh { get; set; }

        /// <summary>Description du type d’énergie.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Part de production en pourcentage.</summary>
        public float SharePercentage { get; set; }
    }
}
