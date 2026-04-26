# Student Information System (ASP.NET Core MVC)

This repository contains a **Student Information System** built with:

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core (Code-First)
- SQL Server
- Razor Views + Bootstrap 5 + jQuery Validation

## Project Structure

- `StudentInformationSystem/` - ASP.NET Core MVC application
- `StudentInformationSystem/Models` - Domain entities (`Department`, `Course`, `Instructor`, `Student`, `Subject`, `Enrollment`)
- `StudentInformationSystem/Data/ApplicationDbContext.cs` - EF Core DbContext and relationship mappings
- `StudentInformationSystem/Controllers` - CRUD controllers for all modules
- `StudentInformationSystem/Views` - Razor CRUD views
- `StudentInformationSystem/Migrations` - Initial schema migration

## Database Configuration

Update the SQL Server connection string in:

- `StudentInformationSystem/appsettings.json`

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=StudentInformationSystemDb;Trusted_Connection=True;TrustServerCertificate=true"
}
```

## Setup Instructions

1. Install .NET SDK 8+ and SQL Server.
2. Restore packages:
   ```bash
   dotnet restore StudentInformationSystem/StudentInformationSystem.csproj
   ```
3. Apply migrations:
   ```bash
   dotnet ef database update --project StudentInformationSystem/StudentInformationSystem.csproj
   ```
4. Run the app:
   ```bash
   dotnet run --project StudentInformationSystem/StudentInformationSystem.csproj
   ```

Then browse to the local URL shown in the terminal.
