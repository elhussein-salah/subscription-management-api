# API Examples

## Authentication Examples

### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com",
      "role": "User",
      "createdAt": "2025-08-03T10:00:00Z",
      "isActive": true
    },
    "expiresAt": "2025-08-04T10:00:00Z"
  },
  "errors": []
}
```

### Login User
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com",
      "role": "User",
      "createdAt": "2025-08-03T10:00:00Z",
      "isActive": true
    },
    "expiresAt": "2025-08-04T10:00:00Z"
  },
  "errors": []
}
```

## Subscription Plans Examples

### Get All Plans
```http
GET /api/plans
```

**Response:**
```json
{
  "success": true,
  "message": "Subscription plans retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "Basic Plan",
      "description": "Perfect for individuals and small teams getting started",
      "price": 9.99,
      "durationInDays": 30,
      "features": [
        "5 Projects",
        "10GB Storage",
        "Email Support",
        "Basic Analytics"
      ],
      "createdAt": "2025-08-03T10:00:00Z",
      "updatedAt": "2025-08-03T10:00:00Z",
      "isActive": true
    },
    {
      "id": 2,
      "name": "Pro Plan",
      "description": "Ideal for growing teams and businesses",
      "price": 29.99,
      "durationInDays": 30,
      "features": [
        "25 Projects",
        "100GB Storage",
        "Priority Support",
        "Advanced Analytics",
        "API Access",
        "Custom Integrations"
      ],
      "createdAt": "2025-08-03T10:00:00Z",
      "updatedAt": "2025-08-03T10:00:00Z",
      "isActive": true
    }
  ],
  "errors": []
}
```

### Create Plan (Admin Only)
```http
POST /api/plans
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "name": "Premium Plan",
  "description": "Premium features for power users",
  "price": 49.99,
  "durationInDays": 30,
  "features": [
    "Unlimited Projects",
    "500GB Storage",
    "24/7 Phone Support",
    "Premium Analytics",
    "Full API Access",
    "White-label Options"
  ]
}
```

**Response:**
```json
{
  "success": true,
  "message": "Subscription plan created successfully",
  "data": {
    "id": 4,
    "name": "Premium Plan",
    "description": "Premium features for power users",
    "price": 49.99,
    "durationInDays": 30,
    "features": [
      "Unlimited Projects",
      "500GB Storage",
      "24/7 Phone Support",
      "Premium Analytics",
      "Full API Access",
      "White-label Options"
    ],
    "createdAt": "2025-08-03T10:00:00Z",
    "updatedAt": "2025-08-03T10:00:00Z",
    "isActive": true
  },
  "errors": []
}
```

### Update Plan (Admin Only)
```http
PUT /api/plans/1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "name": "Basic Plan Updated",
  "price": 12.99,
  "features": [
    "5 Projects",
    "15GB Storage",
    "Email Support",
    "Basic Analytics",
    "Mobile App Access"
  ]
}
```

## User Subscriptions Examples

### Subscribe to Plan
```http
POST /api/subscriptions
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "subscriptionPlanId": 2,
  "paymentMethod": "Credit Card",
  "paymentDetails": {
    "cardNumber": "**** **** **** 1234",
    "expiryDate": "12/25",
    "cvv": "***",
    "cardholderName": "John Doe"
  }
}
```

**Response:**
```json
{
  "success": true,
  "message": "Subscription created successfully",
  "data": {
    "id": 1,
    "userId": 1,
    "subscriptionPlanId": 2,
    "subscriptionPlanName": "Pro Plan",
    "price": 29.99,
    "startDate": "2025-08-03T10:00:00Z",
    "endDate": "2025-09-02T10:00:00Z",
    "status": "Active",
    "createdAt": "2025-08-03T10:00:00Z",
    "cancelledAt": null,
    "cancellationReason": "",
    "features": [
      "25 Projects",
      "100GB Storage",
      "Priority Support",
      "Advanced Analytics",
      "API Access",
      "Custom Integrations"
    ]
  },
  "errors": []
}
```

### Get My Subscriptions
```http
GET /api/subscriptions/my-subscriptions
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Get My Active Subscriptions
```http
GET /api/subscriptions/my-active-subscriptions
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Cancel Subscription
```http
POST /api/subscriptions/subscription/1/cancel
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "reason": "No longer needed"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Subscription cancelled successfully",
  "data": null,
  "errors": []
}
```

## Payment Examples

### Process Payment
```http
POST /api/payments/process
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "amount": 29.99,
  "currency": "USD",
  "paymentMethod": "Credit Card",
  "paymentDetails": {
    "cardNumber": "**** **** **** 1234",
    "expiryDate": "12/25",
    "cvv": "***",
    "cardholderName": "John Doe"
  }
}
```

**Success Response:**
```json
{
  "success": true,
  "message": "Payment processed successfully",
  "data": {
    "success": true,
    "transactionId": "TXN_20250803_A1B2C3D4",
    "status": "Success",
    "message": "Payment processed successfully",
    "processedAt": "2025-08-03T10:00:00Z"
  },
  "errors": []
}
```

**Failure Response:**
```json
{
  "success": false,
  "message": "Payment failed: Insufficient funds or card declined",
  "data": {
    "success": false,
    "transactionId": "TXN_20250803_E5F6G7H8",
    "status": "Failed",
    "message": "Payment failed: Insufficient funds or card declined",
    "processedAt": "2025-08-03T10:00:00Z"
  },
  "errors": ["Payment failed: Insufficient funds or card declined"]
}
```

### Get My Payments
```http
GET /api/payments/my-payments
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response:**
```json
{
  "success": true,
  "message": "Payments retrieved successfully",
  "data": [
    {
      "id": 1,
      "userId": 1,
      "userSubscriptionId": 1,
      "amount": 29.99,
      "currency": "USD",
      "status": "Success",
      "transactionId": "TXN_20250803_A1B2C3D4",
      "paymentMethod": "Credit Card",
      "createdAt": "2025-08-03T10:00:00Z",
      "processedAt": "2025-08-03T10:00:00Z",
      "failureReason": ""
    }
  ],
  "errors": []
}
```

## Error Responses

### Validation Error
```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": [
    "Email is required",
    "Password must be at least 6 characters long"
  ]
}
```

### Unauthorized
```json
{
  "success": false,
  "message": "Invalid email or password",
  "data": null,
  "errors": []
}
```

### Forbidden
```json
{
  "success": false,
  "message": "Access denied. Admin role required",
  "data": null,
  "errors": []
}
```

### Not Found
```json
{
  "success": false,
  "message": "Subscription plan not found",
  "data": null,
  "errors": []
}
```
