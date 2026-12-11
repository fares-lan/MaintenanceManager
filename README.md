# MaintenanceManager

MaintenanceManager is a work-in-progress REST API for tracking machines, employees, and maintenance tasks. Each task is assigned to an employee and a machine. The API uses ASP.NET Core, EF Core, and SQLite.

## Run locally

1. Install the .NET 10 SDK and open `MaintenanceManager.slnx` in Visual Studio.
2. Open **Tools → NuGet Package Manager → Package Manager Console**, select `MaintenanceManager.API` as the default project, and run:

   ```powershell
   Update-Database -Project MaintenanceManager.API -StartupProject MaintenanceManager.API -Context MaintenanceDbContext
   ```

3. Start the API with the **https** launch profile. Open `MaintenanceManager.API/MaintenanceManager.API.http` and check that `@host` matches the address in the app output.

The migration creates a local `maintenance.db` file. Git ignores the database and its SQLite companion files.

## Try the API

| Resource | Route |
| --- | --- |
| Employees | `/api/Employees` |
| Machines | `/api/Machines` |
| Maintenance tasks | `/api/MaintenanceTasks` |

Each resource supports list, get by ID, create, update, and delete. Use the sample HTTP requests to create an employee and a machine, then assign a task to them. Set the ID variables from the responses. Restart the API and fetch the task by ID to verify that SQLite retained it.

**Delete behavior.** Deleting an employee or machine also deletes its assigned maintenance tasks. This is the current database behavior.

## Project status

The main create-and-read workflow has been exercised locally with the sample HTTP requests. Automated integration tests are planned.
