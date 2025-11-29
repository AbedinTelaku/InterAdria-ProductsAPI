# InterAdria Products API

A RESTful API for managing products built with .NET 9, Entity Framework Core, and JWT authentication.

---

## How to Run the Project

### Prerequisites

- .NET 9.0 SDK or later
- Terminal/Command Prompt/PowerShell

### Installation & Running

**Option 1: From GitHub**
```bash
git clone https://github.com/AbedinTelaku/InterAdria-ProductsAPI.git
cd InterAdria-ProductsAPI
dotnet restore
dotnet run
```

**Option 2: From ZIP**
```bash
# Extract ZIP file
# Navigate to extracted folder
dotnet restore
dotnet run
```

### Accessing the Application

Once running, the API will be available at:
- HTTPS: https://localhost:7180
- HTTP: http://localhost:5141

Open browser and navigate to https://localhost:7180 to access Swagger UI.

---

## API Endpoint Documentation

### Authentication

**Login**
- Endpoint: `POST /api/auth/login`
- Description: Obtain JWT token for authentication
- Auth Required: No

Request:
```json
{
  "username": "admin",
  "password": "admin123"
}
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "expiresIn": 3600
}
```

**Using the Token:**
1. In Swagger UI: Click "Authorize" button, enter `Bearer <your-token>`
2. In HTTP requests: Add header `Authorization: Bearer <your-token>`

---

### Products (All endpoints require authentication)

**Get All Products**
- Endpoint: `GET /api/products`
- Description: Retrieve list of all products with optional filtering, paging, and sorting

Query Parameters:
- category (string): Filter by category
- minPrice (decimal): Minimum price
- maxPrice (decimal): Maximum price
- pageNumber (int, default: 1): Page number
- pageSize (int, default: 10): Items per page
- sortBy (string): Field to sort by (name, price, category, stockQuantity, createdAt)
- sortDescending (bool, default: false): Sort order

Example:
```
GET /api/products?category=Electronics&minPrice=20&maxPrice=1500&pageNumber=1&pageSize=10&sortBy=price
```

Response:
```json
{
  "data": [
    {
      "id": 1,
      "name": "Laptop Pro 15",
      "category": "Electronics",
      "price": 1299.99,
      "stockQuantity": 25,
      "inStock": true,
      "createdAt": "2025-11-28T20:30:00Z"
    }
  ],
  "totalCount": 5,
  "totalPages": 1,
  "currentPage": 1,
  "pageSize": 10
}
```

---

**Get Product by ID**
- Endpoint: `GET /api/products/{id}`
- Description: Retrieve a single product by ID

Response:
```json
{
  "id": 1,
  "name": "Laptop Pro 15",
  "category": "Electronics",
  "price": 1299.99,
  "stockQuantity": 25,
  "inStock": true,
  "createdAt": "2025-11-28T20:30:00Z"
}
```

---

**Create Product**
- Endpoint: `POST /api/products`
- Description: Create a new product

Request:
```json
{
  "name": "Gaming Keyboard",
  "category": "Electronics",
  "price": 89.99,
  "stockQuantity": 50
}
```

Validation:
- name: Required, max 200 characters
- category: Required, max 100 characters
- price: Required, must be > 0
- stockQuantity: Optional, must be >= 0

Response: 201 Created with created product details

---

**Update Product**
- Endpoint: `PUT /api/products/{id}`
- Description: Update an existing product (supports partial updates)

Request:
```json
{
  "name": "Gaming Keyboard RGB",
  "price": 109.99
}
```

Response: 200 OK with updated product details

---

**Delete Product**
- Endpoint: `DELETE /api/products/{id}`
- Description: Delete a product by ID

Response: 204 No Content

---

### Status Codes

- 200 OK: Successful GET/PUT
- 201 Created: Successful POST
- 204 No Content: Successful DELETE
- 400 Bad Request: Validation errors
- 401 Unauthorized: Missing or invalid token
- 404 Not Found: Resource not found
- 500 Internal Server Error: Server error

---

## Database Initialization

### Database Type
InMemory database (Entity Framework Core)

### Initial Data (Seeded Automatically)

The application automatically seeds 5 products on startup:

| ID | Name | Category | Price | Stock |
|----|------|----------|-------|-------|
| 1 | Laptop Pro 15 | Electronics | $1,299.99 | 25 |
| 2 | Wireless Mouse | Electronics | $29.99 | 150 |
| 3 | Office Chair | Furniture | $249.99 | 0 |
| 4 | Standing Desk | Furniture | $599.99 | 10 |
| 5 | USB-C Cable | Accessories | $15.99 | 200 |

Database is created automatically when the application starts. No manual setup required.

---

## Technology Stack

- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0
- JWT Authentication
- FluentValidation
- Swagger/OpenAPI

---

## Features Implemented

**Core Requirements:**
- Full CRUD operations
- JWT authentication
- Service layer (no business logic in controllers)
- CQRS DTOs (separate for commands and queries)
- Entity Framework Core with InMemory database
- Database seeding

**Optional Features (All Implemented):**
- Global exception handling
- Paging and sorting
- Advanced filtering

---

## Quick Testing Guide

1. Start the application: `dotnet run`
2. Open browser: https://localhost:7180
3. Login via `/api/auth/login` with credentials: admin / admin123
4. Copy the token from response
5. Click "Authorize" in Swagger UI
6. Enter: `Bearer <your-token>`
7. Test all endpoints through Swagger UI

---

**Project Repository:** https://github.com/AbedinTelaku/InterAdria-ProductsAPI

**Contact:** For any questions or clarifications, feel free to reach out.
