# Modèle de données NRE

La base Azure SQL `NRE` contient les données métier persistantes du dossier
`WebAPI/Data`. Le géocodeur suisse est un service externe : il fournit des
coordonnées, qui sont enregistrées avec l'installation. Il ne constitue pas
une table. Le registre des installations de production d'électricité de l'OFEN
est lui aussi externe : `FederalInstallationSource` le télécharge au démarrage
de l'API et le garde en mémoire, sans table ni écriture en base. Seules les
installations ajoutées par les utilisateurs sont enregistrées.

## MCD

```mermaid
erDiagram
    TYPE_ENERGIE ||--o{ INSTALLATION : "caractérise"
    TYPE_ENERGIE {
        string Id PK
        string Nom
        float ProductionKwh
        float PartPourcentage
        string Description
    }
    INSTALLATION {
        guid Id PK
        string Rue
        string Numero
        string NPA
        string Localite
        string TypeEnergieId FK
        double OrientationDegres
        double PenteDegres
        double LongueurMetres
        double LargeurMetres
        string TypeIntegration "facultatif"
        string TypeCellulePv "facultatif"
        double Latitude
        double Longitude
        datetimeoffset DateCreation
    }
```

Un type d'énergie peut caractériser zéro ou plusieurs installations. Chaque
installation a exactement un type d'énergie. Le nom du type d'énergie est lu
par cette relation et renvoyé dans l'API ; il n'est pas dupliqué dans la table
`Installations`.

## Modèle logique SQL Server

- `EnergyTypes(Id nvarchar(32) PK, Name nvarchar(100), ProductionKwh real,
  Description nvarchar(max), SharePercentage real)`
- `Installations(Id uniqueidentifier PK, Street nvarchar(120), HouseNumber
  nvarchar(20), PostalCode nvarchar(4), Locality nvarchar(100), EnergyTypeId
  nvarchar(32) FK -> EnergyTypes.Id, OrientationDegrees float, SlopeDegrees
  float, LengthMeters float, WidthMeters float, IntegrationType nvarchar(30)
  NULL, PvCellType nvarchar(30) NULL, Latitude float, Longitude float,
  CreatedAt datetimeoffset)`
- Index sur `Installations.EnergyTypeId`; suppression d'un type d'énergie
  référencé interdite par la clé étrangère.

Les quatre types d'énergie initiaux sont insérés par la migration EF Core.
Les nouvelles installations sont écrites directement dans Azure SQL via
`NreDbContext`. Le fichier JSON historique n'est lu que par la commande
d'import explicite, qui conserve ce fichier et ignore les identifiants déjà
présents en base.
