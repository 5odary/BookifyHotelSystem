# Database Migration Guide

## Prerequisites

- .NET 8.0 SDK installed
- SQL Server (Express or Full) installed and running
- Connection string configured in `appsettings.json`

## Steps to Create and Apply Migrations

### 1. Navigate to the Bookify Project

```bash
cd DEPI/Bookify
```

### 2. Create Initial Migration

```bash
dotnet ef migrations add InitialCreate --project ../Bookify.Data
```

This will create a migration file in `Bookify.Data/Migrations/` folder.

### 3. Review the Migration

Check the generated migration file to ensure all entities are included:

- ApplicationUser (Identity)
- RoomType
- Room
- Booking
- Payment
- Cart
- ContactMessage
- Blog
- Service

### 4. Apply Migration to Database

```bash
dotnet ef database update --project ../Bookify.Data
```

This will create the database and all tables.

### 5. Verify Database

Connect to your SQL Server and verify that:

- Database `BookifyDB` exists
- All tables are created
- Identity tables (AspNetUsers, AspNetRoles, etc.) exist

## Creating Additional Migrations

If you make changes to entities later:

```bash
# Create a new migration
dotnet ef migrations add MigrationName --project ../Bookify.Data

# Apply it
dotnet ef database update --project ../Bookify.Data
```

## Seeding Initial Data (Optional)

You can create a seed method in `Program.cs` or a separate class to seed:

- Initial Admin user
- Room Types
- Sample Rooms
- Sample Services

Example seed code:

```csharp
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

    // Create Admin user if doesn't exist
    if (await userManager.FindByEmailAsync("admin@bookify.com") == null)
    {
        var admin = new ApplicationUser
        {
            Email = "admin@bookify.com",
            UserName = "admin@bookify.com",
            FirstName = "Admin",
            LastName = "User",
            Role = "Admin"
        };
        await userManager.CreateAsync(admin, "Admin@123");
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
```

## Troubleshooting

### Migration Fails

- Check connection string in `appsettings.json`
- Ensure SQL Server is running
- Check if database already exists and drop it if needed: `DROP DATABASE BookifyDB;`

### Entity Not Included

- Ensure entity is added to `AppDbContext` as `DbSet<T>`
- Rebuild the solution: `dotnet build`
- Try creating migration again

### Identity Tables Not Created

- Ensure `AddIdentity` is configured in `Program.cs`
- Identity tables are created automatically when migration is applied

