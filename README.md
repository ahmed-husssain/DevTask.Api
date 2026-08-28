# 🚀 DevTask API — Project Management REST API

> A clean, secure, production-ready **Project Management REST API** built with **ASP.NET Core (.NET 8)**, **Entity Framework Core (Code-First)**, **SQL Server**, and **JWT Authentication**. Designed with clean architecture, thin controllers, and interview-ready engineering standards.

---

## 🏛️ System Architecture

```text
 Client / Swagger / Postman / React
                 │
                 ▼ HTTPS
   [ Cloudflare (Edge / DNS / DDoS Proxy) ]
                 │
                 ▼
      [ Render Cloud Hosting ]
                 │
                 ▼
      [ ASP.NET Core (.NET 8 Web API) ]
      ├── Centralized Exception Middleware
      ├── Thin Controllers (Routing & Status Codes)
      ├── Application Service Layer (Business Logic)
      ├── DTO Validation & Envelope Response
      └── EF Core (Data Layer)
                 │
                 ▼
          [ SQL Server Database ]
          ├── Users (Unique Email Index)
          ├── Projects
          ├── Tasks (TaskItems)
          └── Comments
```

---

## 🛠️ Technology Stack

| Component | Technology / Library | Description |
| :--- | :--- | :--- |
| **Framework** | ASP.NET Core 8.0 | High-performance cross-platform Web API framework |
| **Language** | C# 12 (.NET 8) | Strongly typed modern object-oriented language |
| **ORM** | Entity Framework Core 8.0 | Code-First database mapping & LINQ querying |
| **Database** | Microsoft SQL Server | Relational database with foreign key constraints and indexes |
| **Authentication** | JWT (JSON Web Tokens) | Stateless token-based authentication via `Microsoft.AspNetCore.Authentication.JwtBearer` |
| **Password Security** | BCrypt.Net-Next | Cryptographically salted one-way password hashing |
| **API Documentation**| Swagger / Swashbuckle | Interactive OpenAPI 3.0 documentation with JWT Bearer support |
| **Deployment** | Render & Cloudflare | Containerized cloud hosting with edge DNS & proxy protection |

---

## ✨ Core Features

* 🔐 **Authentication & Security:** User registration, login, JWT token issuance, BCrypt password hashing, and role-based access control (`Admin` vs `User`).
* 📁 **Project Management:** Create, update, delete, view, and paginate projects with creator tracking.
* ✅ **Task Tracking:** Nested task creation under projects (`/api/projects/{projectId}/tasks`), status tracking (`Todo`, `InProgress`, `Completed`), priorities (`Low`, `Medium`, `High`), due dates, and assignee linking.
* 💬 **Task Discussions:** Nested comment threads under specific tasks (`/api/tasks/{taskId}/comments`).
* 📊 **Dashboard Analytics:** High-performance SQL count aggregations for active/completed projects and pending/completed tasks (`/api/dashboard`).
* 🛡️ **Global Error Handling:** Centralized middleware returning safe `500` JSON responses without leaking database stack traces.
* 🔍 **Pagination, Filtering & Sorting:** Dynamic LINQ querying with `page`, `pageSize`, `status`, `priority`, and `sortBy` parameters.
* 📋 **DTO Safety & Validation:** Input validation using Data Annotations with unified `400 Bad Request` validation error responses.

---

## 📊 Database Schema & Entity Relationships

```text
  ┌──────────────┐             ┌──────────────┐
  │    Users     │ 1 ────────* │   Projects   │
  ├──────────────┤ (CreatedBy) ├──────────────┤
  │ Id (PK)      │             │ Id (PK)      │
  │ Name         │             │ Name         │
  │ Email (UQ)   │             │ Description  │
  │ PasswordHash │             │ CreatedBy(FK)│
  │ Role         │             │ Status       │
  │ CreatedAt    │             │ Deadline     │
  └──────┬───────┘             └──────┬───────┘
         │ 1                          │ 1
         │ (Assignee)                 │ (Project)
         │                            │
         │ *                          │ *
  ┌──────┴────────────────────────────┴───────┐
  │                 Tasks                     │
  ├───────────────────────────────────────────┤
  │ Id (PK)                                   │
  │ Title                                     │
  │ Description                               │
  │ ProjectId (FK)                            │
  │ AssignedTo (FK, Nullable)                 │
  │ Priority (Low, Medium, High)              │
  │ Status (Todo, InProgress, Completed)      │
  │ DueDate                                   │
  │ CreatedAt                                 │
  └─────────────────────┬─────────────────────┘
                        │ 1 (Task)
                        │
                        │ *
  ┌─────────────────────┴─────────────────────┐
  │                Comments                   │
  ├───────────────────────────────────────────┤
  │ Id (PK)                                   │
  │ TaskId (FK)                               │
  │ UserId (FK)                               │
  │ Message                                   │
  │ CreatedAt                                 │
  └───────────────────────────────────────────┘
```

---

## 📡 REST API Endpoints Catalog

### 1. Authentication
| Method | Endpoint | Access | Description | Status Code |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Public | Register new user account | `201 Created` / `409 Conflict` |
| `POST` | `/api/auth/login` | Public | Login and receive JWT Bearer token | `200 OK` / `401 Unauthorized` |
| `GET` | `/api/auth/me` | Authenticated | Retrieve current user profile | `200 OK` / `401 Unauthorized` |

### 2. Projects
| Method | Endpoint | Access | Description | Status Code |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/projects?page=1&pageSize=10` | Authenticated | List all projects (Paginated) | `200 OK` |
| `GET` | `/api/projects/{id}` | Authenticated | Get project details by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/projects` | Admin | Create a new project | `201 Created` / `403 Forbidden` |
| `PUT` | `/api/projects/{id}` | Admin | Update project status / details | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/projects/{id}` | Admin | Delete a project and its tasks | `200 OK` / `404 Not Found` |

### 3. Tasks
| Method | Endpoint | Access | Description | Status Code |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/tasks?status=Todo&priority=High` | Authenticated | Filter & paginate tasks | `200 OK` |
| `GET` | `/api/tasks/{id}` | Authenticated | Get task by ID with comment count | `200 OK` / `404 Not Found` |
| `POST` | `/api/projects/{projectId}/tasks` | Authenticated | Create a task under a project | `201 Created` / `404 Not Found` |
| `PUT` | `/api/tasks/{id}` | Authenticated | Update task status or assignee | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Admin | Delete a task | `200 OK` / `403 Forbidden` |

### 4. Comments
| Method | Endpoint | Access | Description | Status Code |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/tasks/{taskId}/comments` | Authenticated | List all comments for a task | `200 OK` |
| `POST` | `/api/tasks/{taskId}/comments` | Authenticated | Add a comment to a task | `201 Created` / `404 Not Found` |

### 5. Dashboard
| Method | Endpoint | Access | Description | Status Code |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/dashboard` | Authenticated | Summary statistics & metrics | `200 OK` |

---

## ⚡ Quick Start / Local Setup Guide

### 1. Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) or SQL Server Express / LocalDB
- [EF Core CLI Tools](https://learn.microsoft.com/ef/core/cli/dotnet):
  ```powershell
  dotnet tool install --global dotnet-ef
  ```

### 2. Clone & Configure
```powershell
# Clone the repository
git clone https://github.com/your-username/DevTask.Api.git
cd DevTask.Api/TaskManagment.Api

# Restore NuGet dependencies
dotnet restore
```

### 3. Update Database via EF Core Migrations
```powershell
dotnet ef database update
```

### 4. Run the API
```powershell
dotnet run
```

### 5. Open Swagger UI
Open your browser and navigate to:
```text
https://localhost:7080/swagger
```

---

## 🧪 Testing with Swagger / HTTP File

1. **Register User:** Execute `POST /api/auth/register` with `Admin` role.
2. **Login:** Execute `POST /api/auth/login` and copy the returned `token`.
3. **Authorize Swagger:** Click the green **Authorize 🔒** button at the top of Swagger UI and paste your JWT token.
4. **Execute Endpoints:** You can now create projects, manage tasks, post comments, and view dashboard analytics!
5. **Visual Studio 1-Click Test:** Open [TaskManagment.Api.http](file:///c:/Users/FairCom/source/repos/TaskManagment.Api/TaskManagment.Api/TaskManagment.Api.http) to execute all pre-configured test scenarios with 1 click.

---

## 🎓 Junior .NET Developer Interview Cheatsheet

### Q1: Why did we separate Controllers, Services, and EF Core?
> **Answer:** To follow the **Single Responsibility Principle (SRP)** and avoid **Fat Controllers**. Controllers only deal with HTTP (status codes, routing), while Services encapsulate business logic and database interactions. This allows easy unit testing via mocking interfaces (`IProjectService`).

### Q2: Why use `AsNoTracking()` in read-only queries?
> **Answer:** In EF Core, change tracking creates internal snapshots of entity state. When reading data just for display or DTO responses, `AsNoTracking()` bypasses snapshot creation, reducing memory allocation and speeding up query execution by 30–50%.

### Q3: Why did we use `DeleteBehavior.Restrict` instead of `Cascade` on User relationships?
> **Answer:** In SQL Server, having multiple tables (`Projects`, `Tasks`, `Comments`) link back to `Users` with cascade delete causes a *"Multiple cascade paths"* error. Using `Restrict` avoids this SQL constraint error and protects data from accidental cascading deletion if a user account is deleted.

### Q4: How are production secrets managed during deployment?
> **Answer:** We never hardcode secrets in Git. In development, we use `appsettings.Development.json`. In production on Render, ASP.NET Core automatically reads environment variables (`ConnectionStrings__DefaultConnection` and `Jwt__Key`) via `IConfiguration`.

---

## 📄 License
This project is open-source and available under the [MIT License](LICENSE).
