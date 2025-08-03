# 🚀 Subscription Management API

A complete, secure ASP.NET Core 9.0 Web API for subscription and membership management with JWT authentication, role-based authorization, and integrated payment processing.

## 📋 Table of Contents
- [Features](#-features)
- [Quick Start](#-quick-start)
- [API Documentation](#-api-documentation)
- [Architecture](#-architecture)
- [Testing](#-testing)
- [Database](#-database)
- [Security](#-security)
- [Contributing](#-contributing)

## ✨ Features

- 🔐 **JWT Authentication** with role-based authorization
- 👥 **User Management** (Admin/User roles)
- 📋 **Subscription Plan Management** (CRUD operations)
- 💳 **Payment Processing** with dummy gateway simulation
- 📊 **Subscription Tracking** with status management
- 🔒 **Secure Password Hashing** using BCrypt
- 📖 **Interactive API Documentation** with Swagger
- ✅ **Data Validation** and error handling
- 🏗️ **Clean Architecture** with dependency injection

## 🚀 Quick Start

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 or VS Code
- Git

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/elhussein-salah/subscription-management-api.git
   cd subscription-management-api
   ```

2. **Navigate to the project directory**
   ```bash
   cd SubscriptionManagementAPI
   ```

3. **Restore packages**
   ```bash
   dotnet restore
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API**
   - **API Base URL**: http://localhost:5103
   - **Swagger Documentation**: http://localhost:5103/swagger

### Default Accounts
- **Admin**: admin@example.com / admin123
- **Test User**: john@example.com / password123

## 📚 API Documentation

### Documentation Files
- 📖 **[Complete API Reference](COMPLETE_API_REFERENCE.md)** - Detailed endpoint documentation
- 🧪 **[Test Results](TEST_RESULTS.md)** - Testing results and validation
- 💻 **[API Examples](SubscriptionManagementAPI/API_Examples.md)** - Request/response examples
- 📊 **[Project Summary](SubscriptionManagementAPI/PROJECT_SUMMARY.md)** - Architecture overview

### Interactive Documentation
Visit http://localhost:5103/swagger for interactive API testing with Swagger UI.

## 🏗️ Architecture

### Project Structure
```
SubscriptionManagementAPI/
├── Controllers/          # REST API Controllers
├── Services/            # Business logic layer
├── Models/             # Entity models
├── DTOs/               # Data Transfer Objects
├── Data/               # Entity Framework DbContext
├── Interfaces/         # Service contracts
├── Enums/              # Enumeration types
└── Program.cs          # Application startup
```

### Key Components
- **Authentication**: JWT token-based authentication
- **Authorization**: Role-based access control (Admin/User)
- **Database**: Entity Framework Core with SQL Server/InMemory
- **Payment**: Dummy payment gateway with 85% success simulation
- **Validation**: Data Annotations and business logic validation

## 🧪 Testing

### Available Testing Methods
1. **Swagger UI** - Interactive testing at http://localhost:5103/swagger
2. **HTTP Files** - Test scenarios in `*.http` files
3. **cURL Commands** - Examples in documentation
4. **Postman** - Import API for external testing

### Test Coverage
- ✅ User registration and authentication
- ✅ Subscription plan management (Admin)
- ✅ User subscription lifecycle
- ✅ Payment processing simulation
- ✅ Error handling and validation
- ✅ Role-based authorization

## 🗄️ Database

### Current Configuration
- **Development**: InMemory database (for testing)
- **Production**: SQL Server LocalDB
- **Database Name**: `SubscriptionManagementDB`

### Entity Relationships
```
User (1:N) UserSubscription (N:1) SubscriptionPlan
User (1:N) Payment (N:1) UserSubscription
```

### Seed Data
- 1 Admin user
- 3 Pre-configured subscription plans
- Sample test data for demonstration

## 🔒 Security

### Security Features
- **JWT Authentication** with 24-hour token expiration
- **Role-based Authorization** (Admin/User)
- **Password Hashing** using BCrypt
- **Input Validation** using Data Annotations
- **CORS Configuration** for cross-origin requests
- **Secure Configuration** with appsettings

### Security Best Practices
- Passwords are hashed using BCrypt
- JWT tokens include user claims and role information
- API endpoints are protected with authorization attributes
- Input validation prevents malicious data injection

## 🎯 API Endpoints Overview

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login

### Subscription Plans
- `GET /api/plans` - List all plans
- `POST /api/plans` - Create plan (Admin)
- `PUT /api/plans/{id}` - Update plan (Admin)
- `DELETE /api/plans/{id}` - Delete plan (Admin)

### User Subscriptions
- `POST /api/subscriptions` - Create subscription
- `GET /api/subscriptions/my-subscriptions` - Get user subscriptions
- `POST /api/subscriptions/subscription/{id}/cancel` - Cancel subscription

### Payments
- `POST /api/payments/process` - Process payment
- `GET /api/payments/my-payments` - Get payment history

## 💰 Payment Gateway

### Dummy Payment Simulation
- **Success Rate**: 85% (for realistic testing)
- **Transaction IDs**: Unique identifiers generated
- **Payment Methods**: Credit card simulation
- **Status Tracking**: Success/Failed/Pending states

## 📦 Dependencies

### Main Packages
- **ASP.NET Core 9.0** - Web API framework
- **Entity Framework Core 9.0** - ORM and database access
- **JWT Bearer** - Authentication middleware
- **BCrypt.Net** - Password hashing
- **Swashbuckle** - Swagger/OpenAPI documentation

## 🛠️ Development

### Running in Development
```bash
dotnet run --environment Development
```

### Building for Production
```bash
dotnet build --configuration Release
dotnet publish --configuration Release
```

### Database Migrations (when using SQL Server)
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📋 Configuration

### Environment Variables
- `JWT:SecretKey` - JWT signing key
- `JWT:Issuer` - Token issuer
- `JWT:Audience` - Token audience
- `ConnectionStrings:DefaultConnection` - Database connection

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SubscriptionManagementDB;Trusted_Connection=true"
  },
  "JWT": {
    "SecretKey": "YourSecretKey",
    "Issuer": "SubscriptionManagementAPI",
    "Audience": "SubscriptionManagementAPI"
  }
}
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 🙋‍♂️ Support

If you have any questions or issues:

1. Check the [API Documentation](COMPLETE_API_REFERENCE.md)
2. Review [Test Results](TEST_RESULTS.md)
3. Try the [Swagger UI](http://localhost:5103/swagger)
4. Open an issue on GitHub

## 🎉 Acknowledgments

- ASP.NET Core team for the excellent framework
- Entity Framework team for the ORM
- JWT community for authentication standards
- Swagger team for API documentation tools

---

**Built with ❤️ using ASP.NET Core 9.0**
