# VetLibrary (Vet Details) — UWP Vet Office Sample

A small Universal Windows Platform (UWP) sample demonstrating separation of UI and data access. The solution shows a lightweight data access layer (Dapper) calling stored procedures in SQL Server and a simple UWP client that consumes that data.

## Table of contents
- Overview
- Primary purpose
- Key features
- Technology stack
- Repository layout
- Database initialization (required)
- Connection strings and where to configure them
- UWP network & deployment notes
- Build & run
- Testing stored procedures manually
- Common issues & troubleshooting
- Developer checklist
- Recommended repo changes
- Contributing
- License

## Overview
This sample demonstrates a small, practical separation of concerns between a UI (UWP app) and a data layer (class library) backed by SQL Server stored procedures.

## Primary purpose
- Demonstrate CRUD and filtered queries for pets and species.
- Show how views, scalar functions and stored procedures can be consumed from a client app via lightweight data access (Dapper).

## Key features
- Pet list, filter and search (by species, name, DOB range, owner count).
- Pet add / edit / delete via stored procedures.
- Species lookup list.
- Sample seed data included in the provided SQL initialization script.

## Technology stack
- UWP (Universal Windows Platform)
- C# (.NET for UWP)
- Dapper (micro ORM) for data access
- SQL Server (database created by provided SQL script)

## Project details
- UWP target platform version: 10.0.26100.0
- UWP minimum platform version: 10.0.17763.0
- NuGet packages (examples used in this solution):
  - Dapper 2.1.66
  - Microsoft.NETCore.UniversalWindowsPlatform 6.2.14

## Repository layout (high level)
- src/
  - VetLibrary/ — class library with models and repository interfaces/implementations
    - Data/ — IPetRepository, ISpeciesRepository and implementations
    - Models/ — Pet, Lookup models
  - Vet Details/ — UWP client app
    - Assets/, Converters/, Utilities/ (Jeeves.cs), App.xaml, Package.appxmanifest
- VetLibrary.sln — solution file
- sql/VetOfficeFinalProject.sql — SQL initialization script (see Database initialization)

Note: The UWP project folder name contains a space (`Vet Details`). When referencing paths use the project folder name exactly as shown.

## Database initialization (required)
The repository contains a SQL script at `./sql/VetOfficeFinalProject.sql`. This script drops/recreates a database named `VetOfficeFP`, creates tables, views, scalar functions, indexes and stored procedures, and seeds sample data.

IMPORTANT: The script will drop and recreate a database named `VetOfficeFP`. Back up any existing database with that name before running.

How to run the script (pick one):

a) SQL Server Management Studio (GUI)
- Open `VetOfficeFinalProject.sql` in SSMS, connect to the target instance, review the script, then Execute.

b) sqlcmd (PowerShell / cmd)
- Windows auth (recommended for local development):
  sqlcmd -S <ServerName> -E -i "C:\path\to\VetOfficeFinalProject.sql"
- SQL auth:
  sqlcmd -S <ServerName> -U <User> -P <Password> -i "C:\path\to\VetOfficeFinalProject.sql"

c) PowerShell (Invoke-Sqlcmd)
- Install module if missing:
  Install-Module -Name SqlServer -Scope CurrentUser
- Run:
  Invoke-Sqlcmd -ServerInstance "<ServerName>" -InputFile "C:\path\to\VetOfficeFinalProject.sql"

d) LocalDB example
- If using LocalDB (Visual Studio local developer instance):
  sqlcmd -S (localdb)\MSSQLLocalDB -i "C:\path\to\VetOfficeFinalProject.sql"

Objects created by the script (verify these exist in the `VetOfficeFP` DB):
- Tables: CLIENT, PET, SPECIES, OWNERSHIP
- Views: vw_Pets, vw_Clients
- Scalar functions: dbo.udf_FormatPhone, dbo.udf_OwnerCount, dbo.udf_PetCount
- Stored procedures: usp_SelectAllPets, usp_SelectPetByID, usp_InsertPet, usp_UpdatePet, usp_DeletePet, usp_PetSelectByX, usp_PetSelectBySpecies, usp_SpeciesList
- Indexes: IX_CLIENT, IX_PET_TAG, IX_Species_Name

## Connection strings and where to configure them
Edit the connection string used by the app in this file:

- File: `src/Vet Details/Utilities/Jeeves.cs`
- Member: the `connectionString` field / `ConnectionString` property

Example connection strings:
- Integrated security (local/default instance):
  Server=localhost;Database=VetOfficeFP;Integrated Security=True;TrustServerCertificate=True;
- SQL Server Express named instance:
  Server=.\SQLEXPRESS;Database=VetOfficeFP;Integrated Security=True;TrustServerCertificate=True;
- SQL Auth:
  Server=yourserver;Database=VetOfficeFP;User Id=sa;Password=yourPassword;
- LocalDB:
  Server=(localdb)\MSSQLLocalDB;Database=VetOfficeFP;Integrated Security=True;

Security note: Do not commit passwords or secrets to source control. For a sample this file holds the string for convenience, but in real projects use secure secrets management.

Default connection string in this repo (change as needed):

```
Data Source=.\SQLEXPRESS;Initial Catalog=VetOfficeFP;Integrated Security=true
```

This default is defined in `src/Vet Details/Utilities/Jeeves.cs` as a private static field exposed via the `ConnectionString` property. Update that value to match your environment before running the app.

## UWP network & deployment notes
- Enable Developer Mode on the Windows machine for UWP deployment.
- If the app connects to a remote SQL Server, ensure network capabilities are allowed in `Package.appxmanifest`:
  - Capabilities -> Internet (Client) and/or Private Networks (Client & Server) depending on your SQL Server accessibility.
- UWP apps typically should not connect directly to a production database. For this sample only, direct DB access is used for simplicity. In production, use a web API or service layer.

## Build & run (step-by-step)
1. Run the SQL initialization script and confirm `VetOfficeFP` exists and stored procedures return data.
2. Open `VetLibrary.sln` in Visual Studio (with UWP workload).
3. Update the connection string in `src/Vet Details/Utilities/Jeeves.cs` to point to your DB.
4. Ensure the required SDK version from the project file is installed (check `TargetPlatformVersion` in `Vet Details.csproj`).
5. Restore NuGet packages (Visual Studio does this on build).
6. Select Debug configuration and appropriate architecture (x86/x64).
7. Rebuild solution.
8. Enable Developer Mode in Windows, then deploy/run the UWP app (F5).

## Testing stored procedures manually (SSMS)
- Verify `usp_SelectAllPets`:
  EXEC dbo.usp_SelectAllPets;
- Verify `usp_SelectPetByID`:
  EXEC dbo.usp_SelectPetByID @ID = 1;

## Common issues & troubleshooting
- Error: "Cannot open database" / login failed
  - Verify connection string (server name, instance name, credentials).
  - Check SQL Server is running and accessible.
  - If using integrated auth, run Visual Studio under an account with DB permissions or use SQL auth.
- Error: missing stored procedure / view
  - Confirm the SQL script executed without errors; re-run the script and inspect output.
  - Use SSMS to list objects under VetOfficeFP -> Programmability.
- UWP deployment fails
  - Ensure Developer Mode is enabled and manifest capabilities are set correctly.
  - If the app requires network access, enable the appropriate manifest capabilities and allow firewall rules.
- Dapper / runtime exceptions
  - Check stored proc parameter types and names match what repository code expects.
  - Inspect repository implementations in `src/VetLibrary/Data` for expected stored proc names and signatures.

## Recommended developer checklist before running app
- [ ] SQL script executed successfully and `VetOfficeFP` exists
- [ ] Connection string in `src/Vet Details/Utilities/Jeeves.cs` updated
- [ ] Visual Studio running with UWP workload and target SDK installed
- [ ] Developer Mode enabled on Windows
- [ ] NuGet packages restored and solution builds

## Recommended repo changes (optional but suggested)
- Ensure `./sql/VetOfficeFinalProject.sql` is present in the `sql/` folder and committed to the repo.
- Add a `LICENSE` file (e.g., MIT) to clarify reuse permissions.
- Add a short screenshot or GIF of the running app to the README (store in `docs/` or `assets/`).
- Consider extracting the connection string to a configuration file or secure store for non-demo scenarios.

## Contributing
- Fork, create a branch, implement changes, add unit tests where applicable, and open a pull request.
- If changing DB schema or stored proc contracts, update `/sql/VetOfficeFinalProject.sql` and document breaking changes in the PR.

## License
Added a `LICENSE` file to the repository root (`MIT`) to state permissions.

## Support & reporting bugs
When opening issues include:
- Exact error text / stack trace
- Steps to reproduce
- Connection string (redact passwords)
- SQL script execution output if relevant

---

