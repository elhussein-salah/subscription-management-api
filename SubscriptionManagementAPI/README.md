# Subscription Management API

A secure ASP.NET Core 9.0 Web API for managing subscription plans and user memberships with JWT authentication and role-based authorization.

## 📚 Documentation

- **📖 Complete API Reference**: [COMPLETE_API_REFERENCE.md](../COMPLETE_API_REFERENCE.md)
- **🧪 Test Results**: [TEST_RESULTS.md](../TEST_RESULTS.md)
- **💻 API Examples**: [API_Examples.md](API_Examples.md)
- **🌐 Interactive Swagger UI**: http://localhost:5103/swagger

## ✨ Features

- **🔐 JWT Authentication** for secure API access
- **👥 Role-based Authorization** (Admin/User roles)
- **📋 Subscription Plan Management** (CRUD operations)
- **👤 User Subscription Management** with payment integration
- **💳 Dummy Payment Gateway** simulation (85% success rate)
- **✅ Data Validation** using Data Annotations
- **📖 Swagger/OpenAPI Documentation** with examples
- **🏗️ Clean Architecture** with dependency injection
- **🗄️ Entity Framework Core** with InMemory/SQL Server support

## 🚀 Quick Start

### Prerequisites

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code

### Installation & Running

```bash
# Clone and navigate to project
cd SubscriptionManagementAPI

# Restore packages
dotnet restore

# Run the application
dotnet run
```

**Application will be available at:** http://localhost:5103  
**Swagger Documentation:** http://localhost:5103/swagger

### 👤 Default Accounts

- **Admin**: admin@example.com / admin123
- **Test User**: john@example.com / password123

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user

### Subscription Plans (Admin only for CUD operations)
- `GET /api/plans` - Get all subscription plans
- `GET /api/plans/{id}` - Get plan by ID
- `POST /api/plans` - Create new plan (Admin only)
- `PUT /api/plans/{id}` - Update plan (Admin only)
- `DELETE /api/plans/{id}` - Disable plan (Admin only)

### User Subscriptions
- `POST /api/subscriptions` - Subscribe to a plan
- `GET /api/subscriptions/{userId}` - Get user's subscriptions
- `GET /api/subscriptions/my-subscriptions` - Get current user's subscriptions
- `GET /api/subscriptions/my-active-subscriptions` - Get current user's active subscriptions
- `POST /api/subscriptions/subscription/{id}/cancel` - Cancel subscription

### Payments
- `POST /api/payments/process` - Process dummy payment
- `GET /api/payments/{id}` - Get payment details
- `GET /api/payments/my-payments` - Get current user's payments
- `GET /api/payments/user/{userId}` - Get user's payments (Admin only)
- `POST /api/payments/{id}/refund` - Refund payment (Admin only)

## Example Usage

### 1. Register a new user
```bash
POST /api/auth/register
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "password123"
}
```

### 2. Login
```bash
POST /api/auth/login
{
  "email": "john.doe@example.com",
  "password": "password123"
}
```

### 3. Create a subscription plan (Admin only)
```bash
POST /api/plans
Authorization: Bearer {token}
{
  "name": "Premium Plan",
  "description": "Premium features for advanced users",
  "price": 49.99,
  "durationInDays": 30,
  "features": [
    "Unlimited Projects",
    "Priority Support",
    "Advanced Analytics"
  ]
}
```

### 4. Subscribe to a plan
```bash
POST /api/subscriptions
Authorization: Bearer {token}
{
  "subscriptionPlanId": 1,
  "paymentMethod": "Credit Card",
  "paymentDetails": {
    "cardNumber": "**** **** **** 1234",
    "expiryDate": "12/25"
  }
}
```

## Project Structure

```
SubscriptionManagementAPI/
├── Controllers/           # API Controllers
├── Data/                 # DbContext and database configuration
├── DTOs/                 # Data Transfer Objects
├── Enums/                # Enumeration types
├── Interfaces/           # Service interfaces
├── Models/               # Entity models
├── Services/             # Business logic services
├── Program.cs            # Application entry point
└── appsettings.json      # Configuration
```

## Database Models

### User
- Id, FirstName, LastName, Email, PasswordHash, Role, CreatedAt, UpdatedAt, IsActive

### SubscriptionPlan
- Id, Name, Description, Price, DurationInDays, Features, CreatedAt, UpdatedAt, IsActive

### UserSubscription
- Id, UserId, SubscriptionPlanId, StartDate, EndDate, Status, CreatedAt, UpdatedAt, CancelledAt, CancellationReason

### Payment
- Id, UserId, UserSubscriptionId, Amount, Currency, Status, TransactionId, PaymentMethod, PaymentDetails, CreatedAt, ProcessedAt, FailureReason

## Security Features

- **JWT Token Authentication** with configurable expiration
- **Role-based Authorization** (Admin/User)
- **Password Hashing** using BCrypt
- **Input Validation** with Data Annotations
- **HTTPS Enforcement**
- **CORS Configuration**

## Payment Gateway Simulation

The API includes a dummy payment gateway that:
- Simulates 85% success rate for payments
- Generates unique transaction IDs
- Supports payment processing, success/failure responses
- Handles refund processing
- Stores payment history

## Swagger Documentation

The API includes comprehensive Swagger/OpenAPI documentation available at the root URL when running in development mode. It includes:
- Complete endpoint documentation
- Request/response examples
- Authentication configuration
- Model schemas

## Error Handling

All endpoints return standardized API responses:
```json
{
  "success": true/false,
  "message": "Success/Error message",
  "data": {},
  "errors": []
}
```

## Configuration

Key configuration options in `appsettings.json`:
- **ConnectionStrings**: Database connection
- **JWT**: Token configuration (SecretKey, Issuer, Audience)
- **Logging**: Log levels for different components

## Testing

You can test the API using:
- Swagger UI (available at root when running)
- Postman collection
- Any HTTP client

The seeded data includes 3 subscription plans and an admin user for immediate testing.
