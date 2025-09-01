# Skill Matrix API

A comprehensive Skill Matrix management system built with .NET 9, using Clean Architecture, Mediator pattern, and JWT authentication.

## 🏗️ Architecture Overview

This project follows **Clean Architecture** principles with the following layers:

```
SkillMatrix/
├── Domain/           # Core business entities and interfaces
├── Application/      # Business logic and use cases
├── Infrastructure/   # Data access and external services
└── API/             # Web API layer
```

## 📁 Project Structure

### Domain Layer (`Domain/`)
**Core business entities and domain logic**

```
Domain/
├── Entities/
│   ├── User.cs                 # User entity with authentication
│   ├── Role.cs                 # Role entity for authorization
│   └── AuditableEntity.cs      # Base entity with audit fields
├── Interfaces/
│   ├── IUserRepository.cs      # User data access interface
│   └── IRoleRepository.cs      # Role data access interface
└── Enums/
    └── UserStatus.cs           # User status enumeration
```

**Key Features:**
- ✅ JWT-based authentication
- ✅ Role-based authorization
- ✅ Audit trail (Created/Updated timestamps)
- ✅ Soft delete support
- ✅ Email uniqueness validation

### Application Layer (`Application/`)
**Business logic, commands, queries, and DTOs**

```
Application/
├── Commands/
│   ├── RegisterCommand.cs      # User registration command
│   ├── LoginCommand.cs         # User authentication command
│   ├── CreateRoleCommand.cs    # Role creation command
│   ├── UpdateRoleCommand.cs    # Role update command
│   └── DeleteRoleCommand.cs    # Role deletion command
├── Queries/
│   ├── GetAllRolesQuery.cs     # Get all roles query
│   └── GetRoleByIdQuery.cs     # Get role by ID query
├── DTOs/
│   ├── AuthResponseDto.cs      # Authentication response
│   ├── UserDto.cs              # User data transfer object
│   └── RoleDto.cs              # Role data transfer object
├── Handlers/
│   └── AuthHandlers.cs         # Command/Query handlers
├── Services/
│   └── JwtService.cs           # JWT token generation/validation
├── Abstractions/
│   └── ICurrentUserService.cs  # Current user service interface
└── Models/
    ├── RegisterRequest.cs      # Registration request model
    └── LoginRequest.cs         # Login request model
```

**Key Features:**
- ✅ Mediator pattern implementation
- ✅ Command/Query separation (CQRS)
- ✅ AutoMapper for object mapping
- ✅ JWT token service
- ✅ Current user context

### Infrastructure Layer (`Infrastructure/`)
**Data access, repositories, and external services**

```
Infrastructure/
├── Data/
│   ├── SkillMatrixDbContext.cs # Entity Framework DbContext
│   └── SkillMatrixDbContextFactory.cs
├── Repositories/
│   ├── UserRepository.cs       # User data access implementation
│   └── RoleRepository.cs       # Role data access implementation
├── Services/
│   └── CurrentUserService.cs   # Current user service implementation
├── Configuration/
│   └── InfrastructureServiceExtensions.cs # DI configuration
└── Migrations/                 # Entity Framework migrations
```

**Key Features:**
- ✅ Entity Framework Core with PostgreSQL
- ✅ Repository pattern implementation
- ✅ DbContext factory for design-time support
- ✅ Dependency injection configuration
- ✅ Database migrations

### API Layer (`API/`)
**Web API controllers and configuration**

```
API/
├── Controllers/
│   ├── V1/
│   │   ├── AuthController.cs   # Authentication endpoints
│   │   └── RolesController.cs  # Role management endpoints
│   ├── V2/                     # Future API version
│   ├── BaseController.cs       # Base controller with common responses
│   └── SkillsController.cs     # Skills management (placeholder)
├── Models/
│   └── ApiResponse.cs          # Standardized API response wrapper
├── Filters/
│   └── SwaggerSecurityOperationFilter.cs # Swagger authorization filter
├── Program.cs                  # Application entry point
├── Program.Configuration.cs    # Application configuration
├── Program.Services.cs         # Service registration
├── Program.Pipeline.cs         # Middleware pipeline
└── Properties/
    └── launchSettings.json     # Development launch settings
```

**Key Features:**
- ✅ API versioning support
- ✅ Swagger/OpenAPI documentation
- ✅ JWT authentication middleware
- ✅ CORS configuration
- ✅ Health checks
- ✅ Standardized API responses

## 🚀 Getting Started

### Prerequisites

- .NET 9 SDK
- PostgreSQL database
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd SkillMatrix
   ```

2. **Configure database connection**
   ```json
   // appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=SkillMatrix;Username=postgres;Password=postgres"
     }
   }
   ```

3. **Configure JWT settings**
   ```json
   // appsettings.json
   {
     "JwtSettings": {
       "SecretKey": "YourSecretKeyHereAtLeast32CharactersLong",
       "Issuer": "SkillMatrix",
       "Audience": "SkillMatrixUsers",
       "ExpirationInMinutes": 60
     }
   }
   ```

4. **Run database migrations**
   ```bash
   cd Infrastructure
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   cd API
   dotnet run
   ```

6. **Access Swagger UI**
   ```
   https://localhost:7122
   ```

## 🔐 Authentication & Authorization

### JWT Token Flow

1. **Register/Login** → Get JWT token
2. **Use token** → Include in Authorization header: `Bearer {token}`
3. **Protected endpoints** → Require valid JWT token

### Role-Based Access

- **SuperAdmin**: Full access to all endpoints
- **Employee**: Limited access (future implementation)

### Swagger Authorization

1. Login using `POST /api/v1/Auth/login`
2. Copy the `token` value from response
3. Click "Authorize" in Swagger UI
4. Enter: `Bearer {your_token_here}`
5. Click "Authorize"

## 📋 API Endpoints

### Authentication (`/api/v1/Auth`)

| Method | Endpoint | Auth Required | Description |
|--------|----------|---------------|-------------|
| POST | `/register` | ❌ | User registration |
| POST | `/login` | ❌ | User authentication |
| GET | `/me` | ✅ | Get current user info |

### Role Management (`/api/v1/Roles`)

| Method | Endpoint | Auth Required | Role Required | Description |
|--------|----------|---------------|---------------|-------------|
| GET | `/` | ✅ | SuperAdmin | Get all roles |
| POST | `/` | ✅ | SuperAdmin | Create new role |
| GET | `/{id}` | ✅ | SuperAdmin | Get role by ID |
| PUT | `/{id}` | ✅ | SuperAdmin | Update role |
| DELETE | `/{id}` | ✅ | SuperAdmin | Delete role |

## 🛠️ Development

### Project Dependencies

```xml
<!-- Domain -->
- No external dependencies

<!-- Application -->
- MediatR (CQRS pattern)
- AutoMapper (Object mapping)
- Microsoft.IdentityModel.Tokens (JWT)

<!-- Infrastructure -->
- Microsoft.EntityFrameworkCore
- Npgsql.EntityFrameworkCore.PostgreSQL
- Microsoft.AspNetCore.Http

<!-- API -->
- Swashbuckle.AspNetCore (Swagger)
- Microsoft.AspNetCore.Mvc.Versioning
- Microsoft.AspNetCore.Authentication.JwtBearer
```

### Key Design Patterns

1. **Clean Architecture**: Separation of concerns across layers
2. **CQRS**: Command/Query Responsibility Segregation
3. **Mediator Pattern**: Decoupled communication between components
4. **Repository Pattern**: Data access abstraction
5. **Dependency Injection**: Loose coupling between components

### Database Schema

```sql
-- Users table
CREATE TABLE "Users" (
    "Id" UUID PRIMARY KEY,
    "Email" VARCHAR(150) UNIQUE NOT NULL,
    "FirstName" VARCHAR(100) NOT NULL,
    "LastName" VARCHAR(100) NOT NULL,
    "PasswordHash" VARCHAR(255) NOT NULL,
    "PhoneNumber" VARCHAR(255),
    "IsActive" BOOLEAN DEFAULT true,
    "RoleId" UUID NOT NULL,
    "LastLoginAt" TIMESTAMP,
    "CreatedAt" TIMESTAMP NOT NULL,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "UpdatedBy" VARCHAR(100)
);

-- Roles table
CREATE TABLE "Roles" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(50) UNIQUE NOT NULL,
    "Description" VARCHAR(200),
    "IsActive" BOOLEAN DEFAULT true,
    "CreatedAt" TIMESTAMP NOT NULL,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "UpdatedBy" VARCHAR(100)
);
```

## 🔧 Configuration

### Environment Variables

```bash
# Database
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=SkillMatrix;Username=postgres;Password=postgres

# JWT
JwtSettings__SecretKey=YourSecretKeyHereAtLeast32CharactersLong
JwtSettings__Issuer=SkillMatrix
JwtSettings__Audience=SkillMatrixUsers
JwtSettings__ExpirationInMinutes=60

# Environment
ASPNETCORE_ENVIRONMENT=Development
```

### Swagger Configuration

- **URL**: `/` (root)
- **JSON**: `/swagger/v1/swagger.json`
- **Authentication**: Bearer token support
- **Versioning**: v1 and v2 support

## 🧪 Testing

### Manual Testing with Swagger

1. **Register a new user**
   ```json
   POST /api/v1/Auth/register
   {
     "email": "user@example.com",
     "password": "password123",
     "firstName": "John",
     "lastName": "Doe",
     "roleName": "Employee"
   }
   ```

2. **Login to get token**
   ```json
   POST /api/v1/Auth/login
   {
     "email": "user@example.com",
     "password": "password123"
   }
   ```

3. **Use token for protected endpoints**
   - Copy token from login response
   - Authorize in Swagger with `Bearer {token}`
   - Test protected endpoints

## 🚀 Deployment

### Production Considerations

1. **Database**: Use production PostgreSQL instance
2. **JWT Secret**: Use strong, randomly generated secret key
3. **HTTPS**: Enable HTTPS in production
4. **CORS**: Configure CORS for your frontend domain
5. **Logging**: Configure proper logging
6. **Health Checks**: Monitor application health

### Docker Support (Future)

```dockerfile
# Example Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["API/API.csproj", "API/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "API/API.csproj"
COPY . .
WORKDIR "/src/API"
RUN dotnet build "API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "API.dll"]
```

## 📝 License

This project is licensed under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📞 Support

For support and questions, please contact the development team.

---

**Built with ❤️ using .NET 9, Clean Architecture, and Modern Web Development Practices**
