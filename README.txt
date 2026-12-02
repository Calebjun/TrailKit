# TrailKit – Outdoor Gear Rental (PROG30000)

Team: Alison, Layan, Utsah, Caleb

## Run it
1. Open TrailKit.sln in Visual Studio 2026 (.NET 10 SDK required).
2. Set TrailKit.Web as the startup project and press F5.
3. The SQLite database is created automatically in src/TrailKit.Web/App_Data,
   and demo data is added on first run (Development mode).

## Demo logins (password for all demo accounts: Password123)
| Role | Email |
|---|---|
| Manager | manager@trailkit.com (password Manager123) |
| Counter staff | staff@trailkit.com |
| Customer | sam@trailkit.com |
| Customer (suspended) | jordan@trailkit.com |

## Tests
Test > Run All Tests in Visual Studio (NUnit).

## IIS
Publish TrailKit.Web to a folder, create an IIS site with a "No Managed Code"
app pool, and give IIS AppPool\<pool name> Modify permission on the folder.
Requires the ASP.NET Core 10 Hosting Bundle.