# SkillMatrix API with JWT Authentication

A .NET 9 Web API with JWT authentication, PostgreSQL database, and Clean Architecture using MediatR pattern.

## Features

- ✅ JWT Authentication
- ✅ PostgreSQL Database
- ✅ Clean Architecture (Domain, Application, Infrastructure, API)
- ✅ MediatR Pattern (CQRS)
- ✅ Entity Framework Core
- ✅ Swagger/OpenAPI Documentation
- ✅ Role-based Authorization

## Prerequisites

- .NET 9 SDK
- PostgreSQL Server
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Database Configuration

Update the connection string in `API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=skillmatrix;Username=postgres;Password=your_password"
  }
}
```

### 2. JWT Configuration

Update the JWT settings in `API/appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-with-at-least-256-bits",
    "Issuer": "SkillMatrix",
    "Audience": "SkillMatrixUsers",
    "ExpirationInMinutes": 60
  }
}
```

### 3. Database Migration

Run the database setup script:

**Windows (PowerShell):**
```powershell
.\setup-database.ps1
```

**Windows (Command Prompt):**
```cmd
setup-database.bat
```

**Manual:**
```bash
dotnet ef migrations add InitialCreate --project SkillMatrix/Infrastructure --startup-project SkillMatrix/API
dotnet ef database update --project SkillMatrix/Infrastructure --startup-project SkillMatrix/API
```

### 4. Run the Application

```bash
cd SkillMatrix/API
dotnet run
```

The API will be available at: `https://localhost:7001` (or the port shown in the console)

## API Endpoints

### Authentication

- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user
- `GET /api/auth/me` - Get current user info (requires authentication)

### Users

- `GET /api/users` - Get all users (requires authentication)
- `GET /api/users/{id}` - Get user by ID (requires authentication)

## Default Users

The system comes with a default super admin user:

- **Email:** admin@skillmatrix.com
- **Password:** admin123
- **Role:** SuperAdmin

## Available Roles

- **SuperAdmin** - Full access to all features
- **Employee** - Regular employee access

## Authentication

To access protected endpoints, include the JWT token in the Authorization header:

```
Authorization: Bearer {your-jwt-token}
```

## Swagger Documentation

Access the interactive API documentation at: `https://localhost:7001`

You can test the API endpoints directly from the Swagger UI.

## Project Structure

```
SkillMatrix/
├── API/                    # Web API layer
│   ├── Controllers/       # API controllers
│   ├── Program.cs        # Application startup
│   └── appsettings.json   # Configuration
├── Application/           # Application layer
│   ├── Commands/         # CQRS commands
│   ├── Queries/          # CQRS queries
│   ├── DTOs/             # Data transfer objects
│   ├── Handlers/         # Command/Query handlers
│   └── Services/         # Application services
├── Domain/               # Domain layer
│   ├── Entities/         # Domain entities
│   └── Interfaces/       # Repository interfaces
└── Infrastructure/       # Infrastructure layer
    ├── Data/             # Database context
    ├── Repositories/     # Repository implementations
    └── Configuration/    # Service configuration
```

## Security Notes

- Change the default JWT secret key in production
- Use strong passwords in production
- Enable HTTPS in production
- Consider using environment variables for sensitive configuration
