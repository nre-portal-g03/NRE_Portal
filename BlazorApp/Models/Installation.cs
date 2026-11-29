namespace BlazorApp.Models;

/// <summary>Contrat de lecture d’une installation privée.</summary>
public sealed class Installation
{
    /// <summary>Identifiant unique.</summary>
    public Guid Id { get; set; }
    /// <summary>Rue.</summary>
    public string Street { get; set; } = string.Empty;
    /// <summary>Numéro de bâtiment.</summary>
    public string HouseNumber { get; set; } = string.Empty;
    /// <summary>Code postal.</summary>
    public string PostalCode { get; set; } = string.Empty;
    /// <summary>Localité.</summary>
    public string Locality { get; set; } = string.Empty;
    /// <summary>Identifiant du type d’énergie.</summary>
    public string EnergyTypeId { get; set; } = string.Empty;
    /// <summary>Nom du type d’énergie.</summary>
    public string EnergyTypeName { get; set; } = string.Empty;
    /// <summary>Orientation en degrés.</summary>
    public double OrientationDegrees { get; set; }
    /// <summary>Pente en degrés.</summary>
    public double SlopeDegrees { get; set; }
    /// <summary>Longueur en mètres.</summary>
    public double LengthMeters { get; set; }
    /// <summary>Largeur en mètres.</summary>
    public double WidthMeters { get; set; }
    /// <summary>Type d’intégration photovoltaïque.</summary>
    public string? IntegrationType { get; set; }
    /// <summary>Type de cellule photovoltaïque.</summary>
    public string? PvCellType { get; set; }
    /// <summary>Latitude WGS84.</summary>
    public double Latitude { get; set; }
    /// <summary>Longitude WGS84.</summary>
    public double Longitude { get; set; }
    /// <summary>Date et heure de création.</summary>
    public DateTimeOffset CreatedAt { get; set; }
}
