namespace BlazorApp.Models;

public sealed class Installation
{
    public Guid Id { get; set; }
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string EnergyTypeId { get; set; } = string.Empty;
    public string EnergyTypeName { get; set; } = string.Empty;
    public double OrientationDegrees { get; set; }
    public double SlopeDegrees { get; set; }
    public double LengthMeters { get; set; }
    public double WidthMeters { get; set; }
    public string? IntegrationType { get; set; }
    public string? PvCellType { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
