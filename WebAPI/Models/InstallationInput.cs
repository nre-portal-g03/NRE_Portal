using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models;

/// <summary>Données validées provenant du formulaire de création.</summary>
public sealed class InstallationInput
{
    [Required(ErrorMessage = "La rue est obligatoire.")]
    [StringLength(120)]
    /// <summary>Rue de l’installation.</summary>
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro est obligatoire.")]
    [StringLength(20)]
    /// <summary>Numéro de bâtiment.</summary>
    public string HouseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le NPA est obligatoire.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Le NPA doit contenir quatre chiffres.")]
    /// <summary>Code postal suisse.</summary>
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "La localité est obligatoire.")]
    [StringLength(100)]
    /// <summary>Localité suisse.</summary>
    public string Locality { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choisissez une énergie renouvelable.")]
    /// <summary>Identifiant du type d’énergie choisi.</summary>
    public string EnergyTypeId { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'orientation est obligatoire.")]
    [Range(0, 360, ErrorMessage = "L'orientation doit être comprise entre 0° et 360°.")]
    /// <summary>Orientation en degrés.</summary>
    public double? OrientationDegrees { get; set; }

    [Required(ErrorMessage = "La pente est obligatoire.")]
    [Range(0, 90, ErrorMessage = "La pente doit être comprise entre 0° et 90°.")]
    /// <summary>Pente en degrés.</summary>
    public double? SlopeDegrees { get; set; }

    [Required(ErrorMessage = "La longueur est obligatoire.")]
    [Range(0.01, 10000, ErrorMessage = "La longueur doit être supérieure à zéro.")]
    /// <summary>Longueur en mètres.</summary>
    public double? LengthMeters { get; set; }

    [Required(ErrorMessage = "La largeur est obligatoire.")]
    [Range(0.01, 10000, ErrorMessage = "La largeur doit être supérieure à zéro.")]
    /// <summary>Largeur en mètres.</summary>
    public double? WidthMeters { get; set; }

    // Détails facultatifs du photovoltaïque, visibles dans la maquette.
    /// <summary>Type d’intégration photovoltaïque facultatif.</summary>
    public string? IntegrationType { get; set; }
    /// <summary>Type de cellule photovoltaïque facultatif.</summary>
    public string? PvCellType { get; set; }
}
