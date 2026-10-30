using WebAPI.Models;

namespace WebAPI.Data
{
    // Source de données provisoire, en mémoire : elle tient le contrat attendu par le
    // contrôleur (GetAll / Find) pour que le front tourne en attendant la couche EF Core.
    public class EnergyStore
    {
        private readonly List<EnergyType> _energies =
        [
            new()
            {
                Id = "pv",
                Name = "Photovoltaïque",
                ProductionKwh = 412_000_000f,
                SharePercentage = 8.4f,
                Description = "Installations solaires sur toitures et en plaine, forte croissance en Valais."
            },
            new()
            {
                Id = "eolien",
                Name = "Éolien",
                ProductionKwh = 29_000_000f,
                SharePercentage = 0.6f,
                Description = "Parcs de Collonges et Martigny, exposés aux vents de la vallée du Rhône."
            },
            new()
            {
                Id = "hydro",
                Name = "Mini-hydraulique",
                ProductionKwh = 186_000_000f,
                SharePercentage = 3.8f,
                Description = "Petites centrales au fil de l'eau et turbinage des réseaux d'eau potable."
            },
            new()
            {
                Id = "biogaz",
                Name = "Biogaz",
                ProductionKwh = 54_000_000f,
                SharePercentage = 1.1f,
                Description = "Valorisation des déchets organiques agricoles et des boues d'épuration."
            },
        ];

        public IReadOnlyList<EnergyType> GetAll() => _energies;

        public EnergyType? Find(string id) =>
            _energies.FirstOrDefault(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}
