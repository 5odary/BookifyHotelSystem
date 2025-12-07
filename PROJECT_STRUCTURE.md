# Bookify Project Structure

## 📁 Complete Project Organization

```
DEPI/
├── Bookify/                      # Presentation Layer (MVC + API)
│   ├── Controllers/              # MVC & API Controllers
│   │   ├── AdminController.cs
│   │   ├── AuthController.cs
│   │   ├── AuthMvcController.cs
│   │   ├── BookingController.cs
│   │   ├── ContactController.cs
│   │   ├── HomeController.cs
│   │   ├── PaymentController.cs
│   │   ├── RoomController.cs
│   │   ├── RoomsController.cs
│   │   ├── RoomTypeController.cs
│   │   ├── UserController.cs
│   │   └── WebhookController.cs
│   ├── Views/                    # Razor Views (CSHTML)
│   │   ├── Admin/
│   │   ├── AuthMvc/
│   │   ├── Booking/
│   │   ├── Contact/
│   │   ├── Home/
│   │   ├── Rooms/
│   │   └── Shared/
│   ├── wwwroot/                  # Static Files
│   │   ├── css/                  # Stylesheets
│   │   ├── js/                   # JavaScript Files
│   │   └── lib/                  # Third-party Libraries
│   ├── Middlewares/              # Error Handling
│   ├── Validators/               # FluentValidation Validators
│   ├── Mapping/                  # AutoMapper Profiles
│   ├── Filters/                  # Action Filters
│   ├── Models/                   # View Models
│   └── Program.cs                # Startup & Configuration
│
├── Bookify.web/                  # Web-specific static files
│   └── Payment/                  # Payment pages (HTML)
│       ├── Success.html
│       └── Cancel.html
│
├── Bookify.Core/                 # Domain Layer
│   ├── Entities/                  # Database Entities
│   │   ├── ApplicationUser.cs
│   │   ├── Booking.cs
│   │   ├── Room.cs
│   │   ├── RoomType.cs
│   │   ├── Payment.cs
│   │   └── ...
│   ├── DTOs/                     # Data Transfer Objects
│   │   ├── Auth/
│   │   ├── Booking/
│   │   ├── Payment/
│   │   ├── Room/
│   │   └── RoomType/
│   └── Configs/                   # Configuration Classes
│
├── Bookify.Data/                 # Data Access Layer
│   ├── Repositories/              # Repository Pattern
│   │   ├── GenericRepository.cs
│   │   ├── BookingRepository.cs
│   │   ├── RoomRepository.cs
│   │   └── ...
│   ├── Interfaces/                # Repository Interfaces
│   ├── Configurations/            # EF Core Configurations
│   └── Migrations/                # Database Migrations
│
├── Bookify.Logic/                # Business Logic Layer
│   ├── Services/                  # Business Services
│   │   ├── BookingService.cs
│   │   ├── RoomService.cs
│   │   ├── PaymentService.cs
│   │   └── ...
│   └── Interfaces/                # Service Interfaces
│       ├── IBookingService.cs
│       ├── IRoomService.cs
│       └── ...
│
├── Bookify.Tests/                # Unit Tests
│   ├── Controllers/
│   └── Services/
│
├── DEPI.sln                      # Solution File
├── start-backend.bat             # Windows startup script
├── start-backend.sh              # Linux/Mac startup script
│
└── Documentation/
    ├── README_COMPLETE.md         # Detailed documentation
    ├── QUICK_START.md             # Quick start guide
    ├── MIGRATION_GUIDE.md         # Database migration guide
    └── DEPLOYMENT_GUIDE.md        # Deployment instructions
```

## 📋 Naming Conventions

### Folders

- **PascalCase** for all folder names (e.g., `Controllers`, `Services`, `DTOs`)
- **Singular** for entity/model folders (e.g., `Entity`, `Model`)
- **Plural** for collections (e.g., `Controllers`, `Services`, `DTOs`)

### Files

- **PascalCase** for C# files (e.g., `BookingService.cs`, `LoginDto.cs`)
- **Descriptive names** that indicate purpose (e.g., `CreateBookingDto.cs`)

### Namespaces

- Follow folder structure: `Bookify.{Layer}.{Folder}`
- Examples:
  - `Bookify.Core.DTOs.Auth`
  - `Bookify.Logic.Interfaces`
  - `Bookify.Data.Repositories`

## 🎯 Layer Responsibilities

### Bookify (Presentation Layer)

- **Controllers**: Handle HTTP requests, route to services
- **Views**: Razor views for MVC responses
- **wwwroot**: Static files (CSS, JS, images)
- **Validators**: Input validation using FluentValidation
- **Mapping**: DTO to Entity mapping

### Bookify.Core (Domain Layer)

- **Entities**: Domain models representing database tables
- **DTOs**: Data Transfer Objects for API communication
- **Configs**: Configuration classes

### Bookify.Data (Data Access Layer)

- **Repositories**: Data access implementation
- **Interfaces**: Repository contracts
- **Configurations**: EF Core entity configurations
- **Migrations**: Database schema changes

### Bookify.Logic (Business Logic Layer)

- **Services**: Business logic implementation
- **Interfaces**: Service contracts

### Bookify.web (Web Assets)

- **Payment**: Static HTML pages for payment flows

## ✅ Organization Principles

1. **Separation of Concerns**: Each layer has a clear responsibility
2. **Dependency Direction**: Outer layers depend on inner layers
3. **Consistent Naming**: All folders and files follow conventions
4. **Clear Structure**: Easy to navigate and understand
5. **Scalability**: Structure supports future growth

