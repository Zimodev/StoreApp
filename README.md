# StoreApp

StoreApp is an ASP.NET Core Web API built using Clean Architecture, CQRS, MediatR, and Entity Framework Core.

It demonstrates a layered and scalable architecture with separation of concerns across Domain, Application, Infrastructure, and API layers.

---

## 🚀 Features

- Clean Architecture
- CQRS with MediatR
- Repository & Unit of Work patterns
- FluentValidation pipeline behavior
- Entity Framework Core with SQL Server
- Swagger / OpenAPI documentation
- Scalable modular structure

---

## 🏗 Architecture

Client → API Controllers → MediatR (CQRS) → Application Layer (Handlers, DTOs, Validation) → Domain Layer → Infrastructure Layer → SQL Server

---

## 📁 Project Structure

- StoreApp.Api → Web API entry point, controllers, DI, Swagger
- StoreApp.Application → CQRS handlers, DTOs, validation, business logic
- StoreApp.Domain → Entities and repository contracts
- StoreApp.Infrastructure → EF Core, DbContext, repositories, migrations

---

## 🧰 Tech Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- MediatR
- FluentValidation
- AutoMapper
- Swagger / OpenAPI

---

## ⚙️ Prerequisites

- .NET SDK 10 installed
- SQL Server installed and running
- EF Core tools installed:
  dotnet tool install --global dotnet-ef

---

## ▶️ Setup & Run

### 1. Clone repository
git clone <repo-url>
cd StoreApp

### 2. Restore packages
dotnet restore StoreApp.sln

### 3. Configure database
Update connection string in:
StoreApp.Api/appsettings.json

Example:
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=StoreAppDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

### 4. Apply migrations
dotnet ef database update --project StoreApp.Infrastructure --startup-project StoreApp.Api

### 5. Run project
dotnet run --project StoreApp.Api

### 6. Open Swagger
https://localhost:{port}/swagger

---

## 📌 API Endpoints

### Categories
POST /api/categories
GET /api/categories

### Customers
POST /api/customers
GET /api/customers
GET /api/customers/{id}
PUT /api/customers/{id}
DELETE /api/customers/{id}

### Products
POST /api/products
GET /api/products
GET /api/products/{id}
PUT /api/products/{id}
DELETE /api/products/{id}

### Orders
POST /api/orders
GET /api/orders
GET /api/orders/{id}

---

## 📌 Validation Rules

- Customer email must be valid and unique
- Product price must be greater than 0
- Product stock cannot be negative
- Category name max 150 characters
- Order must contain at least one item

---

## 🧠 Notes

- Sensitive data should not be committed to the repository. Use User Secrets or environment variables for configuration.
- Entity Framework Core migrations are included in the repository for easy setup and database creation.
- This project is intended for learning purposes and portfolio demonstration, not production use.