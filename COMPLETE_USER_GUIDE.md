# Complete User Guide - Bookify Hotel Booking System

## 📖 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Initial Setup](#initial-setup)
3. [Database Configuration](#database-configuration)
4. [Running the Application](#running-the-application)
5. [Using the Website](#using-the-website)
6. [Admin Features](#admin-features)
7. [Troubleshooting](#troubleshooting)
8. [Production Deployment](#production-deployment)

---

## Prerequisites

Before you begin, ensure you have the following installed:

### Required Software

1. **.NET 8.0 SDK**

   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Verify installation:
     ```bash
     dotnet --version
     ```
   - Should display: `8.0.x` or higher

2. **SQL Server**

   - SQL Server Express (free) or Full version
   - Download from: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Verify installation: Check Services or SQL Server Management Studio (SSMS)

3. **Code Editor (Optional but Recommended)**
   - Visual Studio 2022 (Community edition is free)
   - OR Visual Studio Code with C# extension

### System Requirements

- **Operating System**: Windows 10/11, macOS, or Linux
- **RAM**: Minimum 4GB (8GB recommended)
- **Disk Space**: At least 500MB free space
- **Internet Connection**: Required for NuGet package downloads

---

## Initial Setup

### Step 1: Navigate to Project Directory

Open a terminal/command prompt and navigate to the project:

```bash
cd DEPI
```

### Step 2: Restore NuGet Packages

Restore all required packages:

```bash
dotnet restore
```

This will download all dependencies defined in the project files.

**Expected Output:**

```
Restore succeeded.
```

### Step 3: Verify Project Structure

Ensure you have the following projects in the solution:

- ✅ Bookify (Main MVC application)
- ✅ Bookify.Core (Domain layer)
- ✅ Bookify.Data (Data access layer)
- ✅ Bookify.Logic (Business logic layer)
- ✅ Bookify.Tests (Unit tests)

---

## Database Configuration

### Step 1: Install Entity Framework Core Tools (If Not Installed)

```bash
dotnet tool install --global dotnet-ef
```

**Note**: If you get an error that the tool is already installed, you can skip this step.

### Step 2: Configure Connection String

1. Open `Bookify/appsettings.json` in a text editor
2. Locate the `ConnectionStrings` section
3. Update the connection string to match your SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BookifyDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Connection String Examples:**

- **SQL Server Express (Default Instance)**:

  ```
  Server=localhost\\SQLEXPRESS;Database=BookifyDB;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server (Named Instance)**:

  ```
  Server=localhost\\MSSQLSERVER;Database=BookifyDB;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server with Username/Password**:

  ```
  Server=localhost;Database=BookifyDB;User Id=your_username;Password=your_password;TrustServerCertificate=True;
  ```

- **Remote SQL Server**:
  ```
  Server=your_server_ip;Database=BookifyDB;User Id=your_username;Password=your_password;TrustServerCertificate=True;
  ```

### Step 3: Create Database and Tables

Navigate to the Bookify project:

```bash
cd Bookify
```

Create the initial migration:

```bash
dotnet ef migrations add InitialCreate --project ../Bookify.Data
```

**Expected Output:**

```
Done. To undo this action, use 'ef migrations remove'
```

Apply the migration to create the database:

```bash
dotnet ef database update --project ../Bookify.Data
```

**Expected Output:**

```
Applying migration '20251125110651_InitialCreate'.
Done.
```

**Verify Database Creation:**

- Open SQL Server Management Studio (SSMS)
- Connect to your SQL Server instance
- You should see `BookifyDB` database with all tables:
  - AspNetUsers
  - AspNetRoles
  - Rooms
  - RoomTypes
  - Bookings
  - Payments
  - ContactMessages
  - And more...

---

## Running the Application

### Method 1: Using Command Line (Recommended)

1. **Navigate to Bookify Project:**

   ```bash
   cd DEPI/Bookify
   ```

2. **Run the Application:**

   ```bash
   dotnet run --launch-profile http
   ```

3. **Wait for Startup Message:**

   ```
   Now listening on: http://localhost:5151
   Application started. Press Ctrl+C to shut down.
   ```

4. **Keep the Terminal Open**: The application must keep running for the website to work.

### Method 2: Using Startup Scripts

**Windows:**

- Double-click `DEPI/start-backend.bat`
- A command window will open and start the server

**Linux/Mac:**

- Open terminal in `DEPI` folder
- Run: `./start-backend.sh`
- Or: `bash start-backend.sh`

### Method 3: Using Visual Studio

1. Open `DEPI/DEPI.sln` in Visual Studio
2. Set `Bookify` as the startup project (right-click → Set as Startup Project)
3. Press `F5` or click the "Run" button
4. The application will start and open in your default browser

### Access the Application

Once running, access the application at:

- **MVC Website**: http://localhost:5151
- **API Swagger UI**: http://localhost:5151/swagger

**Note**: The port may vary. Check the terminal output for the actual port number.

---

## Using the Website

### First-Time Setup: Create Admin Account

The application automatically creates "Admin" and "User" roles on startup, but you need to create your first admin account.

#### Option 1: Using the Website

1. **Register a New Account:**

   - Go to: http://localhost:5151/AuthMvc/Signup
   - Fill in the registration form:
     - First Name
     - Last Name
     - Email
     - Password (minimum requirements apply)
     - Phone Number
   - Click "Create Account"

2. **Assign Admin Role (Using SQL Server):**
   - Open SQL Server Management Studio
   - Connect to your database
   - Run this query (replace `your_email@example.com` with your registered email):

     ```sql
     USE BookifyDB;

     -- Get your user ID
     DECLARE @UserId INT;
     SELECT @UserId = Id FROM AspNetUsers WHERE Email = 'your_email@example.com';

     -- Get Admin role ID
     DECLARE @RoleId INT;
     SELECT @RoleId = Id FROM AspNetRoles WHERE Name = 'Admin';

     -- Assign Admin role
     INSERT INTO AspNetUserRoles (UserId, RoleId)
     VALUES (@UserId, @RoleId);
     ```

#### Option 2: Using Swagger API

1. Go to: http://localhost:5151/swagger
2. Find the `POST /api/Auth/register` endpoint
3. Click "Try it out"
4. Enter registration data:
   ```json
   {
     "firstName": "Admin",
     "lastName": "User",
     "email": "admin@bookify.com",
     "password": "Admin@123",
     "phone": "1234567890"
   }
   ```
5. Click "Execute"
6. Follow the SQL steps above to assign Admin role

### User Features

#### 1. Registration and Login

**Register New Account:**

- Navigate to: http://localhost:5151/AuthMvc/Signup
- Fill in all required fields
- Click "Create Account"
- You'll be redirected to login page

**Login:**

- Navigate to: http://localhost:5151/AuthMvc/Login
- Enter your email and password
- Click "Login"
- You'll be redirected to the home page

**Forgot Password:**

- Click "Forgot Password?" on login page
- Enter your email
- Follow instructions (if email service is configured)

#### 2. Browse Rooms

**View All Rooms:**

- Navigate to: http://localhost:5151/Rooms
- Browse available rooms
- Use filters to search by:
  - Room Type
  - Price Range
  - Availability

**View Room Details:**

- Click on any room card
- See detailed information:
  - Room description
  - Amenities
  - Price per night
  - Availability calendar
  - Images

#### 3. Create Booking

**From Room Details Page:**

1. Select check-in date
2. Select check-out date
3. Click "Book Now"
4. You'll be redirected to booking page

**From Cart (Multiple Rooms):**

1. Add multiple rooms to cart
2. Go to cart page
3. Review all items
4. Click "Proceed to Checkout"
5. Confirm booking details
6. Complete booking

**Booking Process:**

- Fill in guest information
- Review booking summary
- Select payment method
- Complete payment
- Receive confirmation

#### 4. View My Bookings

**Access Booking History:**

- Navigate to: http://localhost:5151/Booking/MyBookings
- View all your bookings:
  - Upcoming bookings
  - Past bookings
  - Cancelled bookings

**Booking Actions:**

- **View Details**: Click on any booking
- **Cancel Booking**: Click "Cancel" button (if allowed)
- **Download Invoice**: Available after payment

#### 5. Contact Support

**Send Message:**

- Navigate to: http://localhost:5151/Contact
- Fill in contact form:
  - Name
  - Email
  - Subject
  - Message
- Click "Send Message"
- You'll receive a confirmation

#### 6. Payment Processing

**Payment Methods Available:**

1. **Stripe (Online Payment):**

   - Enter card details
   - Complete secure payment
   - Instant confirmation

2. **Pay at Hotel:**

   - Reserve now, pay later
   - Payment due at check-in

3. **Cash Payment:**
   - For walk-in bookings
   - Payment at reception

**Payment Flow:**

1. Complete booking
2. Select payment method
3. Enter payment details (if online)
4. Confirm payment
5. Receive confirmation email (if configured)

---

## Admin Features

### Accessing Admin Dashboard

1. **Login as Admin:**

   - Use an account with Admin role
   - Navigate to: http://localhost:5151/Admin/Dashboard

2. **Admin Dashboard Overview:**
   - Statistics and metrics
   - Quick actions
   - Recent activities

### Admin Capabilities

#### 1. Room Management

**View All Rooms:**

- See all rooms in the system
- Filter and search rooms
- View room availability

**Add New Room:**

- Click "Add Room"
- Fill in room details:
  - Room number
  - Room type
  - Price
  - Description
  - Images
- Save room

**Edit Room:**

- Click on any room
- Update information
- Save changes

**Delete Room:**

- Select room
- Click "Delete"
- Confirm deletion

#### 2. Booking Management

**View All Bookings:**

- See all bookings (all users)
- Filter by:
  - Date range
  - Status
  - User
  - Room

**Booking Actions:**

- **View Details**: See full booking information
- **Update Status**: Change booking status
- **Cancel Booking**: Cancel on behalf of user
- **Generate Invoice**: Create and send invoice

#### 3. User Management

**View All Users:**

- List of all registered users
- User details:
  - Name
  - Email
  - Registration date
  - Role

**User Actions:**

- **View Profile**: See user details
- **Change Role**: Assign/remove Admin role
- **Deactivate User**: Disable user account
- **View Bookings**: See user's booking history

#### 4. Contact Messages

**View Messages:**

- All contact form submissions
- Filter by:
  - Read/Unread
  - Date
  - Subject

**Message Actions:**

- **Mark as Read**: Update message status
- **Reply**: Send email response (if configured)
- **Delete**: Remove message

#### 5. Reports and Analytics

**Available Reports:**

- Revenue reports
- Booking statistics
- Room occupancy rates
- User activity
- Payment summaries

**Export Options:**

- Export to Excel
- Export to PDF
- Print reports

---

## Troubleshooting

### Common Issues and Solutions

#### 1. Application Won't Start

**Error: "Port already in use"**

**Solution:**

```bash
# Windows - Find process using port 5151
netstat -ano | findstr :5151

# Kill the process (replace <PID> with actual process ID)
taskkill /PID <PID> /F

# Linux/Mac
lsof -ti:5151 | xargs kill -9
```

**Error: "Cannot find project"**

**Solution:**

- Ensure you're in the correct directory: `DEPI/Bookify`
- Verify `Bookify.PL.csproj` exists
- Run `dotnet restore` first

#### 2. Database Connection Errors

**Error: "Cannot open database"**

**Solutions:**

1. **Verify SQL Server is Running:**

   - Windows: Check Services (services.msc)
   - Look for "SQL Server (MSSQLSERVER)" or "SQL Server (SQLEXPRESS)"
   - Ensure it's "Running"

2. **Check Connection String:**

   - Verify server name is correct
   - Check database name
   - Ensure credentials are correct

3. **Test Connection:**

   ```bash
   # Try connecting with SQL Server Management Studio
   # If connection fails, check SQL Server configuration
   ```

4. **Create Database Manually:**
   ```sql
   CREATE DATABASE BookifyDB;
   ```

**Error: "Migration failed"**

**Solutions:**

1. **Check EF Core Tools:**

   ```bash
   dotnet tool list -g
   # If dotnet-ef is not listed, install it:
   dotnet tool install --global dotnet-ef
   ```

2. **Remove and Recreate Migration:**
   ```bash
   dotnet ef migrations remove --project ../Bookify.Data
   dotnet ef migrations add InitialCreate --project ../Bookify.Data
   dotnet ef database update --project ../Bookify.Data
   ```

#### 3. Authentication Issues

**Error: "Invalid login attempt"**

**Solutions:**

1. Verify email and password are correct
2. Check if account exists in database
3. Verify password requirements are met:
   - Minimum length
   - Uppercase letter
   - Lowercase letter
   - Number
   - Special character

**Error: "Cannot access admin dashboard"**

**Solutions:**

1. Verify user has Admin role:

   ```sql
   SELECT u.Email, r.Name as Role
   FROM AspNetUsers u
   LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
   LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id
   WHERE u.Email = 'your_email@example.com';
   ```

2. Assign Admin role if missing (see First-Time Setup section)

#### 4. Payment Issues

**Error: "Stripe payment failed"**

**Solutions:**

1. **Check Stripe Configuration:**

   - Verify Stripe keys in `appsettings.json`
   - Ensure using test keys for development
   - Check key format (starts with `pk_test_` or `sk_test_`)

2. **Test Stripe Connection:**
   - Use Stripe test cards:
     - Success: `4242 4242 4242 4242`
     - Decline: `4000 0000 0000 0002`

**Error: "Payment page not found"**

**Solutions:**

1. Verify `Bookify.web` folder exists
2. Check `Program.cs` has static file configuration
3. Ensure files are at: `DEPI/Bookify.web/Payment/Success.html`

#### 5. Email Not Sending

**Error: "Email service not configured"**

**Solutions:**

1. **Configure SMTP Settings:**

   - Open `appsettings.json`
   - Fill in Email section:
     ```json
     "Email": {
       "SmtpServer": "smtp.gmail.com",
       "SmtpPort": "587",
       "Username": "your-email@gmail.com",
       "Password": "your-app-password",
       "FromEmail": "noreply@bookify.com",
       "FromName": "Bookify Hotel"
     }
     ```

2. **Gmail Setup:**

   - Enable 2-factor authentication
   - Generate App Password:
     - Go to Google Account → Security
     - App passwords → Generate
     - Use generated password (not your regular password)

3. **Check Logs:**
   - View logs in `logs/` folder
   - Check for email-related errors

#### 6. Static Files Not Loading

**Error: "CSS/JS files not found"**

**Solutions:**

1. Verify `wwwroot` folder exists in `Bookify` project
2. Check file paths in views
3. Ensure `app.UseStaticFiles()` is in `Program.cs`
4. Clear browser cache

#### 7. CORS Errors

**Error: "CORS policy blocked"**

**Solutions:**

1. Check CORS configuration in `Program.cs`
2. Verify allowed origins
3. For development, ensure `AllowAll` policy is active

### Getting Help

If you encounter issues not covered here:

1. **Check Logs:**

   - Application logs: `logs/bookify-*.txt`
   - Browser console: F12 → Console tab
   - Server terminal output

2. **Review Documentation:**

   - `README_COMPLETE.md` - Detailed documentation
   - `MIGRATION_GUIDE.md` - Database setup
   - `DEPLOYMENT_GUIDE.md` - Deployment help

3. **Verify Configuration:**
   - All settings in `appsettings.json`
   - Database connection string
   - API keys and secrets

---

## Production Deployment

### Pre-Deployment Checklist

- [ ] Database connection string updated for production
- [ ] JWT secret key changed (min 32 characters)
- [ ] Stripe keys updated to live keys
- [ ] Email SMTP configured for production
- [ ] HTTPS enabled
- [ ] Error pages tested
- [ ] Logging configured
- [ ] Security settings reviewed
- [ ] Database migrations applied
- [ ] Admin account created

### Deployment Steps

1. **Build for Production:**

   ```bash
   cd DEPI/Bookify
   dotnet publish -c Release -o ./publish
   ```

2. **Configure Production Settings:**

   - Create `appsettings.Production.json`
   - Update all connection strings and keys
   - Set environment variables

3. **Deploy to Server:**

   - Copy `publish` folder to server
   - Configure IIS or hosting platform
   - Set up SSL certificate

4. **Run Migrations:**

   ```bash
   dotnet ef database update --project ../Bookify.Data
   ```

5. **Test Application:**
   - Verify all endpoints work
   - Test payment processing
   - Check email notifications
   - Verify admin dashboard

For detailed deployment instructions, see `DEPLOYMENT_GUIDE.md`.

---

## Quick Reference

### Important URLs

- **Home**: http://localhost:5151
- **Login**: http://localhost:5151/AuthMvc/Login
- **Signup**: http://localhost:5151/AuthMvc/Signup
- **Rooms**: http://localhost:5151/Rooms
- **My Bookings**: http://localhost:5151/Booking/MyBookings
- **Contact**: http://localhost:5151/Contact
- **Admin Dashboard**: http://localhost:5151/Admin/Dashboard
- **API Swagger**: http://localhost:5151/swagger

### Common Commands

```bash
# Start application
cd DEPI/Bookify
dotnet run --launch-profile http

# Restore packages
dotnet restore

# Run migrations
dotnet ef database update --project ../Bookify.Data

# Run tests
cd DEPI
dotnet test

# Build for production
dotnet publish -c Release
```

### Default Ports

- **HTTP**: 5151
- **HTTPS**: 7132 (if configured)

---

## Support and Resources

- **Project Documentation**: See `README_COMPLETE.md`
- **Database Setup**: See `MIGRATION_GUIDE.md`
- **Deployment**: See `DEPLOYMENT_GUIDE.md`
- **Project Structure**: See `PROJECT_STRUCTURE.md`
- **Quick Start**: See `QUICK_START.md`

---

**Last Updated**: 2025-01-27  
**Version**: 1.0.0  
**Status**: ✅ Production Ready

