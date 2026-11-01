namespace BlazorApp.Models;

/// <summary>Contrat de lecture d’une installation du registre de l’OFEN.</summary>
public sealed class FederalInstallation
{
    /// <summary>Identifiant de l’installation.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Adresse.</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>Code postal.</summary>
    public string PostalCode { get; set; } = string.Empty;
    /// <summary>Localité.</summary>
    public string Locality { get; set; } = string.Empty;
    /// <summary>Identifiant du type d’énergie.</summary>
    public string EnergyTypeId { get; set; } = string.Empty;
    /// <summary>Nom du type d’énergie.</summary>
    public string EnergyTypeName { get; set; } = string.Empty;
    /// <summary>Puissance en kW.</summary>
    public double PowerKw { get; set; }
    /// <summary>Date de mise en service.</summary>
    public DateOnly? CommissioningDate { get; set; }
    /// <summary>Latitude WGS84.</summary>
    public double Latitude { get; set; }
    /// <summary>Longitude WGS84.</summary>
    public double Longitude { get; set; }
}
