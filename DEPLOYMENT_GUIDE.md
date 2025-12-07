# Deployment Guide

## Production Build Configuration

### 1. Update appsettings.json for Production

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_PRODUCTION_SERVER;Database=BookifyDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_PRODUCTION_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "Bookify",
    "Audience": "BookifyUsers"
  },
  "Stripe": {
    "PublishableKey": "pk_live_YOUR_LIVE_KEY",
    "SecretKey": "sk_live_YOUR_LIVE_KEY",
    "SuccessUrl": "https://yourdomain.com/Payment/Success",
    "CancelUrl": "https://yourdomain.com/Payment/Cancel"
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": "587",
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@yourdomain.com",
    "FromName": "Bookify Hotel"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Warning",
      "Override": {
        "Microsoft": "Error",
        "System": "Error"
      }
    }
  }
}
```

### 2. Build for Production

```bash
cd DEPI/Bookify
dotnet publish -c Release -o ./publish
```

### 3. IIS Deployment

#### Prerequisites

- Install .NET 8.0 Hosting Bundle
- Install IIS with ASP.NET Core module

#### Steps

1. Copy published files to IIS directory (e.g., `C:\inetpub\wwwroot\Bookify`)
2. Create Application Pool:
   - .NET CLR Version: No Managed Code
   - Managed Pipeline Mode: Integrated
3. Create Website:
   - Physical Path: Point to published folder
   - Binding: Configure HTTPS with SSL certificate
4. Set Permissions:
   - IIS_IUSRS: Read & Execute
   - Application Pool Identity: Modify (for logs folder)

### 4. Azure Web App Deployment

#### Option A: Visual Studio

1. Right-click project → Publish
2. Select Azure → Azure App Service
3. Create new or select existing App Service
4. Configure connection string in Azure Portal
5. Deploy

#### Option B: Azure CLI

```bash
az webapp create --resource-group YourResourceGroup --plan YourAppServicePlan --name YourAppName --runtime "DOTNET|8.0"
az webapp config connection-string set --resource-group YourResourceGroup --name YourAppName --connection-string-type SQLServer --settings DefaultConnection="YOUR_CONNECTION_STRING"
```

### 5. Environment Variables

Set in Azure Portal or IIS:

- `ASPNETCORE_ENVIRONMENT=Production`
- `ASPNETCORE_URLS=http://localhost:5000`

### 6. Database Migration on Production

```bash
# On production server or via Azure Cloud Shell
dotnet ef database update --project Bookify.Data --connection "YOUR_PRODUCTION_CONNECTION_STRING"
```

### 7. HTTPS Configuration

- IIS: Configure SSL certificate in Site Bindings
- Azure: Enable HTTPS in App Service settings
- Update `appsettings.json` URLs to use HTTPS

### 8. CORS Configuration

Update CORS policy in `Program.cs` for production:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});
```

### 9. Logging

- Logs are written to `logs/` folder
- Configure log rotation in production
- Consider using Application Insights for Azure

### 10. Performance Optimization

- Enable Response Compression:

```csharp
builder.Services.AddResponseCompression();
app.UseResponseCompression();
```

- Enable Caching:

```csharp
builder.Services.AddMemoryCache();
```

## Security Checklist

- [ ] Change default JWT key
- [ ] Use strong database passwords
- [ ] Enable HTTPS only
- [ ] Configure CORS properly
- [ ] Set secure cookie options
- [ ] Enable SQL injection protection (EF Core handles this)
- [ ] Remove sensitive data from logs
- [ ] Configure firewall rules
- [ ] Regular security updates

## Monitoring

- Set up Application Insights (Azure)
- Configure health checks
- Monitor log files
- Set up alerts for errors
- Monitor database performance

