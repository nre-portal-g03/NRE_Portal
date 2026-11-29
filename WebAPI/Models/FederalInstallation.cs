namespace WebAPI.Models;

/// <summary>Installation issue du registre de l’OFEN, lue à la demande.</summary>
public sealed class FederalInstallation
{
    /// <summary>Identifiant de l’installation dans le registre fédéral.</summary>
    public string Id { get; init; } = string.Empty;
    /// <summary>Adresse de l’installation.</summary>
    public string Address { get; init; } = string.Empty;
    /// <summary>Code postal de l’installation.</summary>
    public string PostalCode { get; init; } = string.Empty;
    /// <summary>Localité de l’installation.</summary>
    public string Locality { get; init; } = string.Empty;
    /// <summary>Identifiant du type d’énergie produit.</summary>
    public string EnergyTypeId { get; init; } = string.Empty;
    /// <summary>Nom du type d’énergie produit.</summary>
    public string EnergyTypeName { get; init; } = string.Empty;
    /// <summary>Puissance installée en kW.</summary>
    public double PowerKw { get; init; }
    /// <summary>Date de mise en service, si elle est connue.</summary>
    public DateOnly? CommissioningDate { get; init; }
    /// <summary>Latitude WGS84 de l’installation.</summary>
    public double Latitude { get; init; }
    /// <summary>Longitude WGS84 de l’installation.</summary>
    public double Longitude { get; init; }
}
