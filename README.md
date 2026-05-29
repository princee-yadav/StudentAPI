# Student Management Web API

A secure ASP.NET Core Web API project built using ADO.NET, SQL Server, Stored Procedures, JWT Authentication, Role-Based Authorization, and Dependency Injection.

This project demonstrates enterprise-level backend development concepts including CRUD operations, authentication, repository pattern, and secure API access.

---

# Technologies Used

* ASP.NET Core Web API
* ADO.NET
* SQL Server
* Stored Procedures
* JWT Authentication
* Role-Based Authorization
* Dependency Injection
* Repository Pattern
* Swagger UI

---

# Features

## Student Marks Management

* Get all student marks
* Get student marks by Student ID
* Add student marks
* Update student marks
* Delete student marks

---

## Authentication & Authorization

* JWT Token generation
* Database-based login validation
* Role-based authorization
* Protected API endpoints

Roles supported:

* Admin
* User

---

# Database Structure

## Tables

### Students

Stores student information.

### Subjects

Stores subject details.

### Marks

Stores marks obtained by students.

### Users

Stores allowed login users with roles.

---

# Stored Procedures Used

* sp_GetStudentMarks
* sp_GetStudentMarksByID
* sp_AddStudentMarks
* sp_UpdateStudentMarks
* sp_DeleteStudentMarks
* sp_ValidateUser

---

# Project Architecture

```text
Controller
   ↓
Repository Interface
   ↓
Repository Implementation
   ↓
ADO.NET
   ↓
SQL Server
```

---

# API Endpoints

## Authentication

### Login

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

---

## Student APIs

### Get All Student Marks

```http
GET /api/Student/GetStudentMarks
```

Authorization:

* Admin
* User

---

### Get Student Marks By ID

```http
GET /api/Student/GetStudentMarksByID/{id}
```

Authorization:

* Admin
* User

---

### Add Student Marks

```http
POST /api/Student/AddStudentMarks
```

Authorization:

* Admin
* User

---

### Update Student Marks

```http
PUT /api/Student/UpdateStudentMarks
```

Authorization:

* Admin
* User

---

### Delete Student Marks

```http
DELETE /api/Student/DeleteStudentMarks/{id}
```

Authorization:

* Admin only

---

# JWT Authentication

After successful login, a JWT token is generated.

Use the token in Swagger or Postman:

```text
Authorization: Bearer YOUR_TOKEN
```

---

# Dependency Injection

Repository pattern and dependency injection are implemented using:

```csharp
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
```

---

# NuGet Packages Used

```powershell
Install-Package Microsoft.Data.SqlClient

Install-Package Microsoft.AspNetCore.Authentication.JwtBearer
```

---

# Security Features

* JWT Authentication
* Role-Based Authorization
* Parameterized SQL Queries
* Protected API Endpoints

---

# Future Improvements

* Async/Await implementation
* Password Hashing using BCrypt
* Refresh Tokens
* Logging
* Exception Middleware
* Entity Framework Core
* Unit Testing
* Clean Architecture
* Docker Support

---

# Author

Developed as a practice project to learn:

* ASP.NET Core Web API
* ADO.NET
* SQL Server
* JWT Authentication
* Dependency Injection
* Enterprise API Architecture
