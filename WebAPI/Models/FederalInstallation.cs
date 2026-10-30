namespace WebAPI.Models;

// Installation du registre de l'OFEN : lue à la demande, jamais enregistrée en base.
public sealed class FederalInstallation
{
    public string Id { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public string Locality { get; init; } = string.Empty;
    public string EnergyTypeId { get; init; } = string.Empty;
    public string EnergyTypeName { get; init; } = string.Empty;
    public double PowerKw { get; init; }
    public DateOnly? CommissioningDate { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
