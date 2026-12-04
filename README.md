# Introduction 
NRE_Portal: production’s potential of new renewable energies (NRE)   
— The Energy Strategy 2050 of the Swiss government seeks to considerably increase the production of 
energy from renewable and distributed sources. In this context, information technologies play an 
important role, particularly by facilitating the integration of energy-related data and its distribution to 
companies active in this field. 
— The aim of the project is to set up a platform with real-time data about the production from new renewable 
energy sources and to offer an information system that shows the production potential for the canton. 
— The New Renewable Energies Portal (NRE_Portal), will be used to visualise the current NRE power 
plants and to allow the registration of new power plants. 
— A Bachelor’s thesis will cover the second part of the project, i.e. integrate the analysis of the production 
potential from renewable energy sources in the region and visualize it in order to determine peak and off
peak periods, the problem of their integration into the network and the need of storage. 
Objectives :  
— Research and define an information system architecture to represent the NRE production of our region. 
— Define a common language within your group to implement your version of the portal. 
— Manage the project based on agile software development methodologies and the existing TFS 
infrastructure for the industrialisation of software development.

# Getting Started
The solution targets .NET 10. Start both projects (the WebAPI and then BlazorApp)
with their `https` launch profiles. In Visual Studio, configure both projects as
startup projects. The Blazor application uses `WebApi:BaseUrl` from
`BlazorApp/appsettings.Development.json` (currently `https://localhost:7026/`).

The **Ajouter mon installation** button on `/ner` opens the installation form.
Its address is located through the Swiss [geo.admin.ch search API](https://docs.geo.admin.ch/access-data/search.html).
The NER page displays saved installations on an interactive Leaflet/OpenStreetMap
map, so this feature needs an internet connection for address lookup and map tiles.
Installations and renewable energy types are stored in the Azure SQL database
`NRE` on `nre.database.windows.net`. See [the data model](docs/data-model.md).
The API no longer writes to `%LOCALAPPDATA%/NREPortal/installations.json`.

The map also shows the photovoltaic, wind, biogas and hydroelectric installations
of Valais from the SFOE register of [electricity production plants](https://opendata.swiss/fr/dataset/elektrizitatsproduktionsanlagen)
(`GET api/federal-installations`). The WebAPI downloads this register on the
first request after it starts and keeps it in memory only; it is never written
to the database.

The NER page also compares each energy type's production between the two most
recent years in a grouped bar chart (`GET api/renewableenergy/comparison`, with
an optional `year` parameter). The figures come from the Swissgrid production
CSV, which is national rather than cantonal, like the home page history.

Configure `ConnectionStrings:NreDatabase` in **WebAPI > Manage User Secrets**
in Visual Studio. Use the SQL Server login assigned to you; keep the password
outside Git. The secret has this shape:

```json
{
  "ConnectionStrings": {
    "NreDatabase": "Server=tcp:nre.database.windows.net,1433;Database=NRE;User ID=YOUR_SQL_LOGIN;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False"
  }
}
```

For another environment, set the `ConnectionStrings__NreDatabase` environment
variable instead. Apply EF Core migrations with `dotnet ef database update
--project WebAPI --startup-project WebAPI`. Existing installations can be imported
once with `dotnet run --project WebAPI -- --import-installations
"%LOCALAPPDATA%\\NREPortal\\installations.json"` (PowerShell: use
`"$env:LOCALAPPDATA\\NREPortal\\installations.json"`). The import keeps the JSON
file and skips rows already present by ID.

The API currently has no user accounts; do not deploy it publicly with real
private addresses until access control is in place.

# Build and Test
Run `dotnet build NREProject.slnx` from the repository root. To check the
installation flow, submit an incomplete form (it must be rejected), then submit
a valid Swiss address and verify its energy type and location on `/ner`.

# Contribute
TODO: Explain how other users and developers can contribute to make your code better. 

If you want to learn more about creating good readme files then refer the following [guidelines](https://docs.microsoft.com/en-us/azure/devops/repos/git/create-a-readme?view=azure-devops). You can also seek inspiration from the below readme files:
- [ASP.NET Core](https://github.com/aspnet/Home)
- [Visual Studio Code](https://github.com/Microsoft/vscode)
- [Chakra Core](https://github.com/Microsoft/ChakraCore)

<!-- tutorial screenshot test -->
