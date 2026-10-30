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
For this prototype, installations are stored in
`%LOCALAPPDATA%/NREPortal/installations.json`. Set `InstallationStorage__Path`
to use a different file for local testing. The API currently has no user accounts;
do not use real private addresses in a publicly accessible deployment.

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
