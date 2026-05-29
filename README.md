# Student Management Web API

A production-style ASP.NET Core Web API project built using ADO.NET, SQL Server, JWT Authentication, Refresh Tokens, Dependency Injection, Repository Pattern, Middleware, Async/Await, and Rate Limiting.

This project demonstrates enterprise backend development concepts and clean architecture practices using ASP.NET Core.

---

# Technologies Used

* ASP.NET Core Web API
* ADO.NET
* SQL Server
* Stored Procedures
* JWT Authentication
* Refresh Tokens
* Role-Based Authorization
* Dependency Injection
* Repository Pattern
* Service Layer Pattern
* Middleware
* Async/Await
* Rate Limiting
* Swagger UI

---

# Features

## Student Marks Management

* Get all student marks
* Get student marks by ID
* Add student marks
* Update student marks
* Delete student marks

---

## Authentication & Authorization

* JWT Token Authentication
* Refresh Token Authentication
* Refresh Token Rotation
* Database-based user validation
* Role-based authorization

Supported Roles:

* Admin
* User

---

# Advanced Backend Features

## Middleware

### Logging Middleware

Logs:

* Request method
* Request URL
* Response status code
* Timestamp

Features:

* Automatically creates Logs folder
* Creates daily log files
* Stores all logs of same day in one file

Example:

```text
Logs/
   2026-05-29.txt
```

---

### Exception Middleware

Handles all unhandled exceptions globally.

Features:

* Centralized exception handling
* Prevents application crash
* Returns standardized API response
* Logs exception details

---

## Async/Await Implementation

All database operations are implemented asynchronously using:

* OpenAsync()
* ExecuteReaderAsync()
* ExecuteNonQueryAsync()

Benefits:

* Better scalability
* Better thread utilization
* Improved API performance

---

## Rate Limiting

Implemented using:

* AspNetCoreRateLimit

Features:

* Prevents API abuse
* Protects against excessive requests
* Returns HTTP 429 status code

---

# Project Architecture

```text
Controllers
   ↓
Services
   ↓
Repositories
   ↓
SQL Server
```

---

# Folder Structure

```text
StudentAPIDemo
│
├── Controllers
│   ├── AuthController.cs
│   └── StudentController.cs
│
├── Interfaces
│   ├── IAuthRepository.cs
│   ├── IStudentRepository.cs
│   └── ITokenService.cs
│
├── Repository
│   ├── AuthRepository.cs
│   └── StudentRepository.cs
│
├── Services
│   └── TokenService.cs
│
├── Middleware
│   ├── LoggingMiddleware.cs
│   └── ExceptionMiddleware.cs
│
├── Models
│
├── Logs
│
├── Program.cs
│
└── appsettings.json
```

---

# Database Tables

## Students

Stores student details.

## Subjects

Stores subject information.

## Marks

Stores obtained marks for students.

## Users

Stores application users and roles.

## RefreshTokens

Stores refresh tokens for secure authentication.

---

# Stored Procedures Used

## Student Procedures

* sp_GetStudentMarks
* sp_GetStudentMarksByID
* sp_AddStudentMarks
* sp_UpdateStudentMarks
* sp_DeleteStudentMarks

---

## Authentication Procedures

* sp_ValidateUser
* sp_SaveRefreshToken
* sp_ValidateRefreshToken
* sp_DeactivateRefreshToken

---

# API Endpoints

---

# Authentication APIs

## Login

```http
POST /api/Auth/Login
```

Request Body:

```json
{
  "username": "admin",
  "password": "admin123"
}
```

Response:

```json
{
  "accessToken": "JWT_TOKEN",
  "refreshToken": "REFRESH_TOKEN"
}
```

---

## Refresh Token

```http
POST /api/Auth/RefreshToken
```

Request Body:

```json
{
  "refreshToken": "YOUR_REFRESH_TOKEN"
}
```

---

# Student APIs

## Get All Student Marks

```http
GET /api/Student/GetStudentMarks
```

Access:

* Admin
* User

---

## Get Student Marks By ID

```http
GET /api/Student/GetStudentMarksByID/{id}
```

Access:

* Admin
* User

---

## Add Student Marks

```http
POST /api/Student/AddStudentMarks
```

Access:

* Admin
* User

---

## Update Student Marks

```http
PUT /api/Student/UpdateStudentMarks
```

Access:

* Admin
* User

---

## Delete Student Marks

```http
DELETE /api/Student/DeleteStudentMarks/{id}
```

Access:

* Admin only

---

# JWT Authentication

After successful login:

* JWT Access Token is generated
* Refresh Token is generated
* Refresh Token is stored in database

Access token must be sent in Authorization header:

```text
Authorization: Bearer YOUR_ACCESS_TOKEN
```

---

# Refresh Token Flow

```text
Login
   ↓
Access Token + Refresh Token Generated
   ↓
Access Token Expires
   ↓
Client Sends Refresh Token
   ↓
New Access Token Generated
   ↓
Old Refresh Token Deactivated
   ↓
New Refresh Token Generated
```

---

# Dependency Injection

Implemented using built-in ASP.NET Core DI container.

Example:

```csharp
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();

builder.Services.AddScoped<ITokenService, TokenService>();
```

---

# Middleware Registration

```csharp
app.UseMiddleware<LoggingMiddleware>();

app.UseMiddleware<ExceptionMiddleware>();
```

---

# NuGet Packages Used

```powershell
Install-Package Microsoft.Data.SqlClient

Install-Package Microsoft.AspNetCore.Authentication.JwtBearer

Install-Package AspNetCoreRateLimit
```

---

# Security Features

* JWT Authentication
* Refresh Tokens
* Refresh Token Rotation
* Role-Based Authorization
* Rate Limiting
* Parameterized SQL Queries
* Global Exception Handling

---

# Future Improvements

* Password Hashing using BCrypt
* Serilog Integration
* Database Logging
* Docker Support
* Unit Testing
* Clean Architecture
* CQRS Pattern
* MediatR
* Redis Caching
* API Versioning

---

# Learning Concepts Covered

This project demonstrates:

* ASP.NET Core Web API
* CRUD Operations
* ADO.NET
* SQL Server Stored Procedures
* JWT Authentication
* Refresh Tokens
* Role-Based Authorization
* Dependency Injection
* Repository Pattern
* Service Layer Pattern
* Middleware
* Logging
* Exception Handling
* Async/Await
* Rate Limiting
* Enterprise API Architecture

---

# Author

Developed as a practice project for learning enterprise-level ASP.NET Core backend development.
