using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models;

/// <summary>Représente une installation privée enregistrée.</summary>
public sealed class Installation
{
    /// <summary>Identifiant unique de l’installation.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();
    /// <summary>Nom de la rue.</summary>
    public string Street { get; init; } = string.Empty;
    /// <summary>Numéro de bâtiment.</summary>
    public string HouseNumber { get; init; } = string.Empty;
    /// <summary>Code postal.</summary>
    public string PostalCode { get; init; } = string.Empty;
    /// <summary>Localité.</summary>
    public string Locality { get; init; } = string.Empty;
    /// <summary>Identifiant du type d’énergie.</summary>
    public string EnergyTypeId { get; init; } = string.Empty;
    /// <summary>Type d’énergie associé.</summary>
    [JsonIgnore]
    public EnergyType? EnergyType { get; set; }
    /// <summary>Nom du type d’énergie associé.</summary>
    [NotMapped]
    public string EnergyTypeName => EnergyType?.Name ?? string.Empty;
    /// <summary>Orientation de l’installation en degrés.</summary>
    public double OrientationDegrees { get; init; }
    /// <summary>Pente de l’installation en degrés.</summary>
    public double SlopeDegrees { get; init; }
    /// <summary>Longueur de la surface en mètres.</summary>
    public double LengthMeters { get; init; }
    /// <summary>Largeur de la surface en mètres.</summary>
    public double WidthMeters { get; init; }
    /// <summary>Type d’intégration photovoltaïque facultatif.</summary>
    public string? IntegrationType { get; init; }
    /// <summary>Type de cellule photovoltaïque facultatif.</summary>
    public string? PvCellType { get; init; }
    /// <summary>Latitude WGS84.</summary>
    public double Latitude { get; init; }
    /// <summary>Longitude WGS84.</summary>
    public double Longitude { get; init; }
    /// <summary>Date et heure de création.</summary>
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
