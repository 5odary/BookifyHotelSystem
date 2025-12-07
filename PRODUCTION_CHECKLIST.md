# Production Deployment Checklist

## Pre-Deployment

### 1. Configuration Files
- [ ] Create `appsettings.Production.json` with production settings
- [ ] Update connection string to production database
- [ ] Set production JWT secret key (min 32 characters, use strong random key)
- [ ] Configure production Stripe keys (use live keys, not test keys)
- [ ] Update Stripe SuccessUrl and CancelUrl to production domain
- [ ] Configure production email SMTP settings
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production` environment variable

### 2. Security
- [ ] Change default JWT key to a strong random key
- [ ] Use strong database passwords
- [ ] Enable HTTPS only (remove HTTP in production)
- [ ] Configure CORS to allow only your production domain(s)
- [ ] Review and update `AllowedHosts` in appsettings
- [ ] Ensure secure cookie options are enabled
- [ ] Remove or disable Swagger in production
- [ ] Review API endpoints for proper authorization
- [ ] Enable HSTS (HTTP Strict Transport Security)

### 3. Database
- [ ] Create production database
- [ ] Run migrations: `dotnet ef database update`
- [ ] Backup production database before deployment
- [ ] Test database connection from production server
- [ ] Configure database connection pooling
- [ ] Set up database backup strategy

### 4. Environment Variables
Set these in your hosting platform (Azure/IIS/etc.):
- [ ] `ASPNETCORE_ENVIRONMENT=Production`
- [ ] `ConnectionStrings__DefaultConnection` (if using environment variables)
- [ ] `Jwt__Key` (if using environment variables)
- [ ] `Stripe__SecretKey` (if using environment variables)
- [ ] `Email__Username` and `Email__Password` (if using environment variables)

### 5. Build & Publish
- [ ] Build in Release mode: `dotnet build -c Release`
- [ ] Publish application: `dotnet publish -c Release -o ./publish`
- [ ] Verify no debug symbols in production build
- [ ] Test published application locally before deployment

## Deployment

### 6. Server Configuration
- [ ] Install .NET 8.0 Runtime or Hosting Bundle
- [ ] Configure IIS Application Pool (if using IIS)
  - [ ] Set .NET CLR Version to "No Managed Code"
  - [ ] Set Managed Pipeline Mode to "Integrated"
  - [ ] Configure appropriate identity
- [ ] Set folder permissions (IIS_IUSRS: Read & Execute)
- [ ] Create logs folder with write permissions

### 7. SSL/HTTPS
- [ ] Obtain SSL certificate
- [ ] Configure HTTPS binding
- [ ] Force HTTPS redirect (already configured in Program.cs)
- [ ] Test SSL certificate validity
- [ ] Configure HSTS headers

### 8. Application Settings
- [ ] Copy `appsettings.Production.json` to server
- [ ] Set environment variables
- [ ] Configure connection strings
- [ ] Verify all configuration values are correct

## Post-Deployment

### 9. Testing
- [ ] Test homepage loads correctly
- [ ] Test user registration
- [ ] Test user login
- [ ] Test booking creation
- [ ] Test payment processing (use Stripe test mode first)
- [ ] Test email notifications
- [ ] Test admin panel access
- [ ] Verify HTTPS is working
- [ ] Test API endpoints
- [ ] Check health endpoint: `/health`

### 10. Monitoring & Logging
- [ ] Verify logs are being written to `logs/` folder
- [ ] Set up log rotation/monitoring
- [ ] Configure application monitoring (Application Insights, etc.)
- [ ] Set up error alerts
- [ ] Monitor database performance
- [ ] Set up uptime monitoring

### 11. Performance
- [ ] Enable response compression (already configured)
- [ ] Enable caching (already configured)
- [ ] Configure CDN for static files (if applicable)
- [ ] Optimize database queries
- [ ] Test load times
- [ ] Monitor memory usage

### 12. Backup & Recovery
- [ ] Set up automated database backups
- [ ] Test database restore procedure
- [ ] Document recovery procedures
- [ ] Set up application backup strategy

## Security Hardening

### 13. Additional Security
- [ ] Review firewall rules
- [ ] Enable SQL injection protection (EF Core handles this)
- [ ] Review XSS protection (Razor encoding handles this)
- [ ] Review CSRF protection (AntiForgeryToken)
- [ ] Remove sensitive data from error messages
- [ ] Configure security headers
- [ ] Review and update dependencies for security patches
- [ ] Set up security scanning

## Maintenance

### 14. Ongoing
- [ ] Schedule regular security updates
- [ ] Monitor application performance
- [ ] Review logs regularly
- [ ] Update dependencies
- [ ] Perform regular backups
- [ ] Test disaster recovery procedures

## Quick Reference

### Build Command
```bash
dotnet publish -c Release -o ./publish
```

### Database Migration
```bash
dotnet ef database update --project Bookify.Data
```

### Health Check
```
https://yourdomain.com/health
```

### Environment Variable Format
```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection="Server=..."
Jwt__Key="your-secret-key"
```

## Important Notes

1. **Never commit** `appsettings.Production.json` with real credentials
2. **Always use** environment variables for sensitive data in production
3. **Test thoroughly** in staging environment before production
4. **Monitor** application after deployment for issues
5. **Keep backups** of both application and database

