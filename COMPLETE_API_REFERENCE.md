# 📚 Complete API Reference - Subscription Management API

## 🔍 Overview

This API provides comprehensive subscription and membership management capabilities with JWT authentication, role-based authorization, and payment processing.

**Base URL:** `http://localhost:5103`  
**Documentation:** `http://localhost:5103/swagger`

## 🔐 Authentication

### JWT Token Usage
All protected endpoints require a Bearer token in the Authorization header:
```
Authorization: Bearer <your_jwt_token_here>
```

### Default Accounts
- **Admin:** admin@example.com / admin123
- **Test User:** john@example.com / password123

---

## 📍 Endpoints Reference

### 🔑 Authentication Endpoints

#### Register User
```http
POST /api/auth/register
Content-Type: application/json
```
**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com", 
  "password": "password123"
}
```
**Response (201):** Returns JWT token and user details

#### Login User  
```http
POST /api/auth/login
Content-Type: application/json
```
**Request Body:**
```json
{
  "email": "john@example.com",
  "password": "password123"
}
```
**Response (200):** Returns JWT token and user details

---

### 📋 Subscription Plans Endpoints

#### Get All Plans
```http
GET /api/plans
Authorization: Bearer <token>
```
**Response (200):** Array of all subscription plans

#### Get Plan by ID
```http
GET /api/plans/{id}
Authorization: Bearer <token>
```
**Response (200):** Specific plan details

#### Create Plan (Admin Only)
```http
POST /api/plans
Authorization: Bearer <admin_token>
Content-Type: application/json
```
**Request Body:**
```json
{
  "name": "Premium Plan",
  "description": "Best value with all premium features",
  "price": 49.99,
  "durationInDays": 30,
  "features": [
    "Unlimited Projects",
    "Priority Support", 
    "Advanced Analytics"
  ]
}
```
**Response (201):** Created plan details

#### Update Plan (Admin Only)
```http
PUT /api/plans/{id}
Authorization: Bearer <admin_token>
Content-Type: application/json
```
**Request Body:** Same as create plan
**Response (200):** Updated plan details

#### Delete Plan (Admin Only)
```http
DELETE /api/plans/{id}
Authorization: Bearer <admin_token>
```
**Response (200):** Confirmation message

---

### 👤 User Subscriptions Endpoints

#### Get My Subscriptions
```http
GET /api/subscriptions/my-subscriptions
Authorization: Bearer <token>
```
**Response (200):** Array of user's subscriptions

#### Get My Active Subscriptions
```http
GET /api/subscriptions/my-active-subscriptions
Authorization: Bearer <token>
```
**Response (200):** Array of active subscriptions only

#### Get Subscription Details
```http
GET /api/subscriptions/subscription/{id}
Authorization: Bearer <token>
```
**Response (200):** Specific subscription details

#### Create Subscription
```http
POST /api/subscriptions
Authorization: Bearer <token>
Content-Type: application/json
```
**Request Body:**
```json
{
  "subscriptionPlanId": 1,
  "paymentMethod": "credit_card"
}
```
**Response (201):** Created subscription details

#### Cancel Subscription
```http
POST /api/subscriptions/subscription/{id}/cancel
Authorization: Bearer <token>
Content-Type: application/json
```
**Request Body:**
```json
{
  "reason": "No longer needed"
}
```
**Response (200):** Cancellation confirmation

---

### 💳 Payment Endpoints

#### Process Payment
```http
POST /api/payments/process
Authorization: Bearer <token>
Content-Type: application/json
```
**Request Body:**
```json
{
  "subscriptionId": 1,
  "paymentMethod": "credit_card",
  "amount": 9.99
}
```
**Response (200):** Payment processing result

#### Get My Payment History
```http
GET /api/payments/my-payments
Authorization: Bearer <token>
```
**Response (200):** Array of user's payment records

#### Get Payment Details
```http
GET /api/payments/{id}
Authorization: Bearer <token>
```
**Response (200):** Specific payment details

#### Get User Payments (Admin Only)
```http
GET /api/payments/user/{userId}
Authorization: Bearer <admin_token>
```
**Response (200):** Array of payments for specific user

#### Process Refund (Admin Only)
```http
POST /api/payments/{id}/refund
Authorization: Bearer <admin_token>
Content-Type: application/json
```
**Request Body:**
```json
{
  "reason": "Customer request",
  "amount": 9.99
}
```
**Response (200):** Refund processing result

---

## 🎯 Response Format

### Success Response
```json
{
  "success": true,
  "message": "Operation completed successfully",
  "data": {
    // Response data here
  },
  "errors": []
}
```

### Error Response
```json
{
  "success": false,
  "message": "Error description",
  "data": null,
  "errors": [
    "Specific error messages"
  ]
}
```

---

## 🚨 HTTP Status Codes

| Code | Status | Description |
|------|--------|-------------|
| 200 | OK | Successful operation |
| 201 | Created | Resource created successfully |
| 400 | Bad Request | Invalid request data |
| 401 | Unauthorized | Authentication required |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource not found |
| 500 | Internal Error | Server error |

---

## 🔒 Security Features

### JWT Authentication
- Tokens expire in 24 hours
- Include user ID, email, name, and role
- Signed with secure secret key

### Role-Based Authorization
- **User Role:** Can manage own subscriptions and payments
- **Admin Role:** Full access to all endpoints and user management

### Data Validation
- Email format validation
- Password strength requirements
- Input sanitization and validation

---

## 💰 Payment Gateway

### Dummy Payment Simulation
- 85% success rate for testing
- Generates unique transaction IDs
- Supports various payment methods
- Tracks payment history and status

### Supported Payment Methods
- Credit Card
- Debit Card
- Bank Transfer
- Digital Wallet

---

## 📱 Quick Start Examples

### 1. Register and Login
```bash
# Register
curl -X POST "http://localhost:5103/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Test","lastName":"User","email":"test@example.com","password":"password123"}'

# Login
curl -X POST "http://localhost:5103/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"password123"}'
```

### 2. Get Plans and Subscribe
```bash
# Get plans
curl -X GET "http://localhost:5103/api/plans" \
  -H "Authorization: Bearer YOUR_TOKEN"

# Subscribe to plan
curl -X POST "http://localhost:5103/api/subscriptions" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"subscriptionPlanId":1,"paymentMethod":"credit_card"}'
```

### 3. Process Payment
```bash
# Process payment
curl -X POST "http://localhost:5103/api/payments/process" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"subscriptionId":1,"paymentMethod":"credit_card","amount":9.99}'
```

---

## 🛠️ Development Notes

- Uses Entity Framework Core with InMemory database for testing
- Swagger UI available for interactive testing
- Comprehensive error handling and logging
- RESTful API design principles
- Clean architecture implementation

---

## 📞 Support

For questions or issues:
1. Check the Swagger documentation at `/swagger`
2. Review error messages in API responses
3. Verify JWT token validity and permissions
4. Ensure correct request format and required fields
