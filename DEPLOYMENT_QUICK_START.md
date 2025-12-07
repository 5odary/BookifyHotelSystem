# Quick Deployment Guide

## Prerequisites
- .NET 8.0 SDK installed
- SQL Server (or Azure SQL Database)
- SSL Certificate for HTTPS
- Stripe account (for payments)
- SMTP server credentials (for emails)

## Step 1: Configure Production Settings

1. **Create `appsettings.Production.json`** (already created, update with your values):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=BookifyDB;..."
     },
     "Jwt": {
       "Key": "YOUR_STRONG_RANDOM_KEY_MIN_32_CHARS"
     },
     "Stripe": {
       "PublishableKey": "pk_live_...",
       "SecretKey": "sk_live_...",
       "SuccessUrl": "https://yourdomain.com/...",
       "CancelUrl": "https://yourdomain.com/..."
     }
   }
   ```

2. **Set Environment Variable**:
   ```bash
   export ASPNETCORE_ENVIRONMENT=Production
   # Or in Windows:
   set ASPNETCORE_ENVIRONMENT=Production
   ```

## Step 2: Build for Production

```bash
cd Bookify
dotnet publish -c Release -o ./publish
```

## Step 3: Database Migration

```bash
dotnet ef database update --project Bookify.Data
```

## Step 4: Deploy

### Option A: IIS
1. Copy `publish` folder to `C:\inetpub\wwwroot\Bookify`
2. Create Application Pool (No Managed Code, Integrated)
3. Create Website pointing to the folder
4. Configure HTTPS binding with SSL certificate
5. Set environment variable: `ASPNETCORE_ENVIRONMENT=Production`

### Option B: Azure App Service
1. Create App Service in Azure Portal
2. Deploy via Visual Studio Publish or Azure CLI
3. Set Connection Strings in Azure Portal
4. Set Application Settings (environment variables)
5. Enable HTTPS

### Option C: Docker (if configured)
```bash
docker build -t bookify .
docker run -p 80:80 -e ASPNETCORE_ENVIRONMENT=Production bookify
```

## Step 5: Verify

1. Check health endpoint: `https://yourdomain.com/health`
2. Test homepage
3. Test user registration/login
4. Test booking flow
5. Check logs in `logs/` folder

## Important Security Notes

- ✅ Swagger is disabled in production
- ✅ CORS is restricted to your domain(s)
- ✅ HTTPS is enforced
- ✅ HSTS is enabled
- ✅ Response compression is enabled
- ✅ Health checks are configured
- ✅ Database retry logic is enabled

## Environment Variables

Set these in your hosting platform:

```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Server=...
Jwt__Key=your-secret-key
Stripe__SecretKey=sk_live_...
Email__Username=your-email
Email__Password=your-password
```

## Troubleshooting

- **500 Error**: Check logs in `logs/` folder
- **Database Connection**: Verify connection string and SQL Server accessibility
- **HTTPS Issues**: Ensure SSL certificate is properly configured
- **CORS Errors**: Update `Cors:AllowedOrigins` in appsettings

For detailed checklist, see `PRODUCTION_CHECKLIST.md`

