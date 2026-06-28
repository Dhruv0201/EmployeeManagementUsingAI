# Employee Management Application

A simple full-stack Employee Management system with JWT-based authentication and a CRUD module for managing employees.

## Tech Stack

**Backend**
- .NET 10 (ASP.NET Core Web API)
- Entity Framework Core
- SQL Server 2022
- JWT Authentication
- Repository Pattern

**Frontend**
- Angular 20 (Standalone Components)
- Reactive Forms
- Angular Router with Route Guards
- HttpClient

## Features

- Login with JWT authentication
- Route guard protecting the dashboard
- Employee CRUD (Create, Read, Update, Delete)
- Search employees by name
- Logout

## Screenshots

### Login Page
<img width="1895" height="882" alt="image" src="https://github.com/user-attachments/assets/ff6adfe5-f0e7-43b9-ace9-99bf6f29acf2" />


### Employee List
<img width="1912" height="915" alt="image" src="https://github.com/user-attachments/assets/d684fa7a-b0de-42c6-8139-ddd838d384ba" />


### Edit Employee
<img width="1920" height="925" alt="image" src="https://github.com/user-attachments/assets/371b32d8-3dba-408c-b002-ff7c496eafa6" />


## Project Structure

```
Solution
│
├── EmployeeManagement.API        # .NET 10 Web API backend
└── employee-management-ui        # Angular 20 frontend
```

## Getting Started

### Backend

1. Open the solution in Visual Studio 2022.
2. Update the `DefaultConnection` string in `appsettings.json` to point to your SQL Server instance.
3. Run EF Core migrations:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
4. Run the API (`https://localhost:7143`).

### Frontend

1. Navigate to `employee-management-ui`.
2. Install dependencies:
   ```
   npm install
   ```
3. Run the app:
   ```
   ng serve
   ```
4. Open `http://localhost:4200`.

## API Endpoints

| Method | Endpoint              | Description           |
|--------|------------------------|------------------------|
| POST   | /api/auth/login        | Authenticate user      |
| GET    | /api/employees          | List employees (supports `?search=`) |
| GET    | /api/employees/{id}     | Get employee by ID     |
| POST   | /api/employees           | Create new employee    |
| PUT    | /api/employees/{id}     | Update employee        |
| DELETE | /api/employees/{id}     | Delete employee        |

## Tests

- Backend: xUnit tests for repositories and controllers (`EmployeeManagement.API.Tests`)
- Frontend: Jasmine/Karma tests for services and guards (`ng test`)
