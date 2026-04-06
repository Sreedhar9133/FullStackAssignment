# Student Management System

ASP.NET Core Web API interview assignment for Zest India IT Pvt Ltd. This project implements a layered Student Management System with JWT authentication, SQL Server persistence, global exception handling, logging, and Swagger documentation.

## Tech Stack

- ASP.NET Core Web API (.NET 9)
- SQL Server
- ADO.NET with `Microsoft.Data.SqlClient`
- JWT Bearer Authentication
- Swagger / OpenAPI
- Built-in logging

## Solution Structure

- `StudentManagementSystem.Api` - controllers, middleware, configuration, startup
- `StudentManagementSystem.Application` - DTOs, interfaces, services, exceptions, options
- `StudentManagementSystem.Domain` - domain entities
- `StudentManagementSystem.Infrastructure` - SQL repository and JWT token service
- `Database` - SQL script to create the database and seed sample students

## Features

- Login endpoint to generate JWT token
- Protected student endpoints
- Get all students
- Add new student
- Update student
- Delete student
- Global exception middleware with consistent JSON responses
- Swagger UI with JWT authorization support

## Default Login

- Username: `admin`
- Password: `Admin@123`

## SQL Server Setup

1. Create the database by running `Database/StudentManagementSystem.sql`.
2. Update the connection string in `StudentManagementSystem.Api/appsettings.json` if your SQL Server instance is different.

Default connection string:

```json
"DefaultConnection": "Server=localhost;Database=StudentManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Run the Project

1. Restore packages:

```powershell
dotnet restore .\StudentManagementSystem.sln
```

2. Build the solution:

```powershell
dotnet build .\StudentManagementSystem.sln
```

3. Run the API:

```powershell
dotnet run --project .\StudentManagementSystem.Api
```

4. Open Swagger:

- `http://localhost:5000/swagger`

## API Endpoints

- `POST /api/auth/login`
- `GET /api/students`
- `POST /api/students`
- `PUT /api/students/{id}`
- `DELETE /api/students/{id}`

Use the JWT token returned from login in the `Authorize` button inside Swagger.

## Notes

- Student endpoints require a valid JWT token.
- Email is unique in the database.
- Responses are wrapped in a consistent JSON structure for success and error cases.
