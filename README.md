# Support Ticket Management System

A simple Support Ticket Management System built using **ASP.NET Core Web API, React.js, Entity Framework Core and Microsoft SQL Server**.

The application supports user registration, login, JWT authentication, role-based authorization and ticket management.

## Tech Stack

**Backend**
- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- ASP.NET Core Identity
- JWT Authentication

**Frontend**
- React.js
- Vite
- JavaScript
- CSS

**Database**
- Microsoft SQL Server

**Testing**
- NUnit

## Project Structure

```text
SupportTicket/
│
├── SupportTicket.API/
│   ├── Controllers/
│   ├── Helpers/
│   ├── Interfaces/
│   ├── Models/
│   ├── Services/
│   ├── Migrations/
│   ├── appsettings.json
│   └── Program.cs
│
├── SupportTicket.Tests/
│   └── UnitTest1.cs
│
├── Frontend/
│   ├── public/
│   ├── src/
│   ├── package.json
│   └── vite.config.js
│
└── README.md
```

## Prerequisites

Install the following before running the application:

1. .NET 10 SDK
2. Microsoft SQL Server
3. SQL Server Management Studio (SSMS)
4. Visual Studio 2026
5. Node.js and npm
6. Git

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/DarkraiBeast/Support-Ticket-Management.git
```

Navigate to the project directory:

```bash
cd SupportTicket
```

### 2. Configure SQL Server

Open `appsettings.json` inside `SupportTicket.API`.

Update the connection string according to your SQL Server configuration.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SupportTicket;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Note:** Change the server name and port according to your local SQL Server configuration.

### 3. Create the Database

Open the Package Manager Console in Visual Studio.

Set `SupportTicket.API` as the Default Project.

Run:

```powershell
Update-Database
```

Alternatively, using the .NET CLI:

```bash
dotnet ef database update
```

Entity Framework Core will create the database and tables using the existing migrations.

If migrations need to be created for a fresh schema:

```powershell
Add-Migration InitialCreate
Update-Database
```

### 4. Run the Backend API

Open the solution in Visual Studio.

Set `SupportTicket.API` as the startup project.

Run the application using HTTPS.

Swagger documentation should be available at:

```text
https://localhost:<api-port>/swagger
```

Use the actual HTTPS port displayed when the API starts.

### 5. Run the React Frontend (VS Code)

Open a terminal inside the Frontend directory.

Install dependencies:

```bash
npm install
```

Start the development server:

```bash
npm run dev
```

Open the local URL displayed in the terminal, usually:

```text
http://localhost:5173
```

Make sure the backend API is running before using the frontend.

## Authentication

The application supports JWT-based authentication.

Features:
- User registration using name, email and password.
- Login using email and password.
- Password hashing using ASP.NET Core Identity.
- JWT token generation.
- Protected API endpoints.
- Frontend logout functionality.

Public registration always creates a User account. Users cannot register themselves as Admin.

## Authorization

Two roles are supported:

| Feature | User | Admin |
|---|---|---|
| Create ticket | Yes | Not required |
| View tickets | Own tickets | All tickets |
| View ticket details | Own tickets | Any ticket |
| Edit title and description | Own Open tickets | Not required |
| Change ticket status | No | Yes |
| Delete tickets | No | No |

All permissions are validated on the backend.

Ticket ownership is determined using the authenticated user's identity, not an owner ID provided by the frontend.

## Admin Seed Instructions

An Admin account is created automatically through the application's database seeding process.

Demo Admin credentials:

```text
Email: admin@supportticket.local
Password: Admin@123456
Role: Admin
```

The Admin account is seeded when the application starts, if it does not already exist.

For local development, the Admin password should be configured using .NET User Secrets rather than committed to the repository.

To configure the secret:

```bash
dotnet user-secrets init
```

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@supportticket.local"
dotnet user-secrets set "SeedAdmin:Password" "Admin@123456"
```

Use these demo credentials only in your local development environment.

## Application Screenshots

### Login Page
![Login Page]
<img width="1919" height="990" alt="image" src="https://github.com/user-attachments/assets/2881d925-ffeb-4df0-82d3-8e049b619857" />


### User Dashboard
![User Dashboard]
<img width="1919" height="991" alt="image" src="https://github.com/user-attachments/assets/985c43eb-4c91-4fae-b278-4c20b3cf666a" />

### Admin Dashboard
![Admin Dashboard]
<img width="1919" height="982" alt="image" src="https://github.com/user-attachments/assets/191ededa-401c-4fde-a6f3-84762e3c9db5" />

### Admin access to update tickets
![Admin status change]
<img width="1919" height="996" alt="image" src="https://github.com/user-attachments/assets/09c55c71-41af-48b2-b4bc-23de44c743e8" />

### Create Ticket
![Create Ticket]
<img width="1919" height="997" alt="image" src="https://github.com/user-attachments/assets/3762c60a-5506-4cc9-a988-95de10d1bf5a" />



## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Authenticate and receive JWT |
| GET | `/api/auth/GetcurrentUser` | Get current authenticated user |
| GET | `/api/auth/admin-test` | Test Admin-only access |

### Tickets

The ticket endpoints support creating tickets, retrieving tickets, viewing ticket details, updating ticket information and changing ticket status.

Refer to Swagger/OpenAPI for the implemented ticket routes and request/response models.

## Automated Tests

The backend test project uses NUnit.

To run tests:

```bash
dotnet test
```

Or use Test Explorer to run the Nunit tests

## Architecture Decisions

- **Separate frontend and backend:** React handles the user interface, while ASP.NET Core Web API handles business logic and data processing.
- **Entity Framework Core:** Used for database access and migrations.
- **ASP.NET Core Identity:** Handles user management, password hashing and roles.
- **JWT Authentication:** Secures API requests.
- **Role-based authorization:** Controls access based on User and Admin roles.
- **Backend validation:** Ensures ticket ownership and permissions cannot be bypassed through frontend changes.

## Development Time

Approximate development time: **12 hours**.

## Current Limitations

The following features are intentionally excluded from the current scope:

- Refresh tokens.
- Email verification.
- Password reset.
- External login providers.

## Future Improvements

- Email notifications for ticket updates.
- Ticket search and filtering.
- Pagination.
- Ticket priority management.
- Dashboard analytics.

