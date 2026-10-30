using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebAPI.Models;

public sealed class Installation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public string Locality { get; init; } = string.Empty;
    public string EnergyTypeId { get; init; } = string.Empty;
    [JsonIgnore]
    public EnergyType? EnergyType { get; set; }
    [NotMapped]
    public string EnergyTypeName => EnergyType?.Name ?? string.Empty;
    public double OrientationDegrees { get; init; }
    public double SlopeDegrees { get; init; }
    public double LengthMeters { get; init; }
    public double WidthMeters { get; init; }
    public string? IntegrationType { get; init; }
    public string? PvCellType { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
