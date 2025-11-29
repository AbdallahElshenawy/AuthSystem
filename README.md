# 🔐 Auth System API

A comprehensive ASP.NET Core Web API for Authentication & User Management with JWT tokens, OTP-based passwordless login, and Role-Based Access Control (RBAC).

## 📋 Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Running the Application](#running-the-application)
- [API Documentation](#api-documentation)
- [Testing the API](#testing-the-api)
- [Project Structure](#project-structure)
- [Security](#security)
- [Contributing](#contributing)
- [License](#license)

## ✨ Features

### Authentication
- ✅ User Registration with email and password
- ✅ Login with credentials
- ✅ JWT Access Token & Refresh Token
- ✅ Token refresh mechanism
- ✅ Passwordless authentication via OTP (One-Time Password)
- ✅ Email verification support

### Authorization
- ✅ Role-Based Access Control (RBAC)
- ✅ Admin and User roles (extensible)
- ✅ Protected endpoints with role requirements

### User Management (Admin Only)
- ✅ View all users
- ✅ View user details
- ✅ Update user information
- ✅ Delete users (soft delete)
- ✅ Assign/Remove roles to/from users

### Role Management (Admin Only)
- ✅ View all roles
- ✅ Create new roles
- ✅ Delete roles

## 🛠 Tech Stack

- **Framework**: ASP.NET Core 8.0
- **Architecture**: Clean Architecture (Domain, Application, Infrastructure, API)
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: JWT (JSON Web Tokens)
- **Password Hashing**: BCrypt.Net
- **Email**: MailKit (with Console fallback for development)
- **API Documentation**: Swagger/OpenAPI
- **Logging**: Microsoft.Extensions.Logging

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer Edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)


## 🚀 Installation

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/AuthSystem.git
cd AuthSystem
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Update Connection String

Open `src/AuthSystem.API/appsettings.json` and update the connection string to match your SQL Server instance:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=AuthSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Common SQL Server connection strings:**
```json
// For SQL Server Express
"Server=.\\SQLEXPRESS;Database=AuthSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"

// For LocalDB
"Server=(localdb)\\mssqllocaldb;Database=AuthSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true"

// For SQL Server with username/password
"Server=YOUR_SERVER;Database=AuthSystemDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

## ⚙️ Configuration

### appsettings.json Structure
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AuthSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Key": "THIS_IS_A_VERY_LONG_AND_SECURE_SECRET_KEY_FOR_HMAC_SHA256_SIGNATURE",
    "Issuer": "AuthSystemApi",
    "Audience": "AuthSystemClients",
    "ExpirationMinutes": 30,
    "RefreshTokenValidityDays": 7
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderName": "Auth System",
    "Password": "your-app-password"
  }
}
```

### JWT Configuration

- **Key**: Must be at least 32 characters long for HS256
- **ExpirationMinutes**: Access token validity period (default: 30 minutes)
- **RefreshTokenValidityDays**: Refresh token validity period (default: 7 days)

### Email Configuration

**For Development** (Console Email Service):
- OTP codes are displayed in the console
- No email configuration needed

**For Production** (Gmail):
1. Enable 2-Step Verification on Gmail
2. Generate App Password: https://myaccount.google.com/apppasswords
3. Use the 16-character app password in configuration

## 💾 Database Setup

Open Package Manager Console in Visual Studio or terminal:
```bash
# Navigate to the Infrastructure project
cd src/AuthSystem.Infrastructure
```

### 1. Update Database
```bash
# Apply migration
dotnet ef database update --project src/AuthSystem.Infrastructure --startup-project src/AuthSystem.API

# Or in Package Manager Console
Update-Database
```

### 2. Verify Database

The database will be created with:
- **Users** table
- **Roles** table (seeded with "User" and "Admin")
- **RoleUser** junction table

### 3. Default Admin Account

The system includes a pre-configured admin account for testing:

**Admin Credentials:**
```
Email: admin@authsystem.com
Password: Admin123
```
**To login as admin:**
1. Navigate to Swagger UI at `https://localhost:7001/`
2. Use the `/api/auth/login` endpoint with the credentials above
3. Copy the `accessToken` from the response
4. Click **"Authorize"** button and enter: `YOUR_ACCESS_TOKEN`
5. Now you can access all admin endpoints


## 📁 Project Structure
```
AuthSystem/
├── src/
│   ├── AuthSystem.Domain/              # Domain entities and business logic
│   │   └── Entities/
│   │       ├── BaseEntity.cs
│   │       ├── User.cs
│   │       └── Role.cs
│   │
│   ├── AuthSystem.Application/         # Application business logic
│   │   ├── DTOs/
│   │   │   ├── Auth/
│   │   │   │   ├── RegisterRequest.cs
│   │   │   │   ├── LoginRequest.cs
│   │   │   │   ├── AuthResponse.cs
│   │   │   │   └── ...
│   │   │   └── Admin/
│   │   │       └── UserManagementDtos.cs
│   │   ├── Interfaces/
│   │   │   ├── IUserRepository.cs
│   │   │   ├── IRoleRepository.cs
│   │   │   ├── IPasswordHasher.cs
│   │   │   ├── IJwtTokenGenerator.cs
│   │   │   └── IEmailService.cs
│   │   └── Services/
│   │       ├── Auth/
│   │       │   ├── IAuthService.cs
│   │       │   └── AuthService.cs
│   │       ├── Admin/
│   │       │   ├── IAdminService.cs
│   │       │   └── AdminService.cs
│   │       └── OtpGenerator/
│   │           ├── IOtpGenerator.cs
│   │           └── OtpGenerator.cs
│   │
│   ├── AuthSystem.Infrastructure/      # Data access and external services
│   │   ├── Data/
│   │   │   └── ApplicationDbContext.cs
│   │   ├── Helpers/
│   │   │   ├── JwtSettings.cs
│   │   │   └── EmailSettings.cs
│   │   ├── Implementation/
│   │   │   ├── UserRepository.cs
│   │   │   ├── RoleRepository.cs
│   │   │   ├── PasswordHasher.cs
│   │   │   ├── JwtTokenGenerator.cs
│   │   │   ├── RefreshTokenGenerator.cs
│   │   │   ├── MailKitEmailService.cs
│   │   │   └── ConsoleEmailService.cs
│   │   └── AddInfrastructure.cs
│   │
│   └── AuthSystem.API/                 # Web API project
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   └── AdminController.cs
│       ├── appsettings.json
│       └── Program.cs
│
├── AuthSystem.sln
└── README.md
```

## 🔒 Security

### Best Practices Implemented

1. **Password Security**
   - Passwords hashed with BCrypt (work factor 11)
   - Minimum password length enforced (8 characters)
   - No plain text password storage

2. **JWT Security**
   - Access tokens expire after 30 minutes
   - Refresh tokens expire after 7 days
   - Tokens signed with HMAC-SHA256
   - ClockSkew set to zero for strict expiration

3. **API Security**
   - HTTPS enforced
   - Role-based authorization
   - Protected endpoints require valid JWT
   - Input validation on all endpoints

4. **Database Security**
   - Soft deletes (IsDeleted flag)
   - Query filters for soft-deleted records
   - Parameterized queries via EF Core

5. **OTP Security**
   - OTP expires after 5 minutes
   - One-time use (cleared after verification)
   - 6-digit random code


## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
