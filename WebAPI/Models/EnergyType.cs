namespace WebAPI.Models
{
    /// <summary>Décrit un type de production d’énergie renouvelable.</summary>
    public class EnergyType
    {
        /// <summary>Identifiant technique du type d’énergie.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Nom affiché du type d’énergie.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Production annuelle estimée en kWh.</summary>
        public float ProductionKwh { get; set; }

        /// <summary>Description éditoriale du type d’énergie.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Part de la production totale exprimée en pourcentage.</summary>
        public float SharePercentage { get; set; }
    }
}
