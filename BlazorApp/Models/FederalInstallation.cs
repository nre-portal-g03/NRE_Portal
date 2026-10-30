namespace BlazorApp.Models;

// Contrat de lecture de l'API (WebAPI.Models.FederalInstallation) : registre de l'OFEN.
public sealed class FederalInstallation
{
    public string Id { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string EnergyTypeId { get; set; } = string.Empty;
    public string EnergyTypeName { get; set; } = string.Empty;
    public double PowerKw { get; set; }
    public DateOnly? CommissioningDate { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
