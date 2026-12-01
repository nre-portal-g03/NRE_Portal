using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Contexte Entity Framework Core de l’application NRE.</summary>
public sealed class NreDbContext(DbContextOptions<NreDbContext> options) : DbContext(options)
{
    /// <summary>Types d’énergie disponibles.</summary>
    public DbSet<EnergyType> EnergyTypes => Set<EnergyType>();
    /// <summary>Installations privées enregistrées.</summary>
    public DbSet<Installation> Installations => Set<Installation>();

    /// <summary>Configure le modèle, ses contraintes et ses données initiales.</summary>
    /// <param name="modelBuilder">Constructeur du modèle EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EnergyType>(energy =>
        {
            energy.ToTable("EnergyTypes");
            energy.HasKey(item => item.Id);
            energy.Property(item => item.Id).HasMaxLength(32);
            energy.Property(item => item.Name).HasMaxLength(100).IsRequired();
            energy.Property(item => item.Description).IsRequired();
            var energies = new[]
            {
                new EnergyType { Id = "pv", Name = "Photovoltaïque", ProductionKwh = 412_000_000f, Description = "Installations solaires sur toitures et en plaine, forte croissance en Valais." },
                new EnergyType { Id = "eolien", Name = "Éolien", ProductionKwh = 29_000_000f, Description = "Parcs de Collonges et Martigny, exposés aux vents de la vallée du Rhône." },
                new EnergyType { Id = "hydro", Name = "Mini-hydraulique", ProductionKwh = 186_000_000f, Description = "Petites centrales au fil de l'eau et turbinage des réseaux d'eau potable." },
                new EnergyType { Id = "biogaz", Name = "Biogaz", ProductionKwh = 54_000_000f, Description = "Valorisation des déchets organiques agricoles et des boues d'épuration." }
            };

            var totalProductionKwh = energies.Sum(item => item.ProductionKwh);
            foreach (var energyType in energies)
            {
                energyType.SharePercentage = energyType.ProductionKwh / totalProductionKwh * 100;
            }

            energy.HasData(energies);
        });

        modelBuilder.Entity<Installation>(installation =>
        {
            installation.ToTable("Installations");
            installation.HasKey(item => item.Id);
            installation.Property(item => item.Id).ValueGeneratedNever();
            installation.Property(item => item.Street).HasMaxLength(120).IsRequired();
            installation.Property(item => item.HouseNumber).HasMaxLength(20).IsRequired();
            installation.Property(item => item.PostalCode).HasMaxLength(4).IsRequired();
            installation.Property(item => item.Locality).HasMaxLength(100).IsRequired();
            installation.Property(item => item.EnergyTypeId).HasMaxLength(32).IsRequired();
            installation.Property(item => item.IntegrationType).HasMaxLength(30);
            installation.Property(item => item.PvCellType).HasMaxLength(30);
            installation.HasOne(item => item.EnergyType)
                .WithMany()
                .HasForeignKey(item => item.EnergyTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            installation.HasIndex(item => item.EnergyTypeId);
        });
    }
}
