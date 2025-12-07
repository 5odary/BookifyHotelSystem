# Quick Start Guide - Bookify Hotel Booking System

## 🚀 Getting Started in 5 Minutes

### Step 1: Start the Backend Server

Open a terminal/command prompt and run:

```bash
cd DEPI/Bookify
dotnet run --launch-profile http
```

**Wait for this message:**

```
Now listening on: http://localhost:5151
Application started. Press Ctrl+C to shut down.
```

**Keep this terminal window open!** The backend must be running for the frontend to work.

### Step 2: Access the Application

1. Open your browser and navigate to:

   - **MVC Application**: `http://localhost:5151`
   - **API Swagger**: `http://localhost:5151/swagger`

2. The application will be available at the root URL

### Step 3: Test Login/Signup

1. **First, create an account:**

   - Navigate to the Signup page (usually `/AuthMvc/Signup`)
   - Fill in the form
   - Click "Create Account"

2. **Then login:**
   - Navigate to the Login page (usually `/AuthMvc/Login`)
   - Use your email and password
   - Click "Login"

## ✅ Verification

If everything is working:

- ✅ Backend shows "Application started"
- ✅ No connection errors in browser console
- ✅ Login/Signup forms submit successfully
- ✅ You can access Swagger UI at `http://localhost:5151/swagger`

## ❌ Common Issues

### "Cannot connect to server" Error

**Solution:**

1. Make sure backend is running (Step 1)
2. Check the terminal shows "Now listening on: http://localhost:5151"
3. Try refreshing the page
4. Check browser console for detailed errors

### Port Already in Use

**Solution:**

```bash
# Windows - Find process using port 5151
netstat -ano | findstr :5151

# Kill the process (replace PID)
taskkill /PID <PID> /F

# Then run backend again
dotnet run --launch-profile http
```

### Database Connection Error

**Solution:**

1. Make sure SQL Server is running
2. Update connection string in `DEPI/Bookify/appsettings.json`
3. Run migrations:
   ```bash
   cd DEPI/Bookify
   dotnet ef database update --project ../Bookify.Data
   ```

## 📝 Next Steps

Once login/signup works:

1. Browse rooms at `/Rooms`
2. Create a booking
3. Test payment flow
4. Access admin dashboard at `/Admin/Dashboard` (if you have admin role)

## 🔧 Development Tips

- **Backend logs**: Check the terminal where `dotnet run` is executing
- **Frontend logs**: Open browser Developer Tools (F12) → Console tab
- **API testing**: Use Swagger UI at `http://localhost:5151/swagger`
- **Database**: Use SQL Server Management Studio to view data

## 📞 Need Help?

1. Check `README_COMPLETE.md` for detailed documentation
2. Check `MIGRATION_GUIDE.md` for database setup
3. Review error messages in browser console and backend terminal

---

**Remember:** The backend must be running for the frontend to work!
