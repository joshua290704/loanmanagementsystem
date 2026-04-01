# Loan Management System

A comprehensive, secure, and robust loan management system that supports multi-user functionality with role-based access control.

## Features

### User Roles
1. **Admin** - System administration and oversight
2. **Customer** - Loan applicants and borrowers
3. **Loan Officer/Field Officer** - Loan verification and processing

### Admin Functionalities
- ✅ APPROVE/REJECT/VIEW Customers
- ✅ APPROVE/REJECT/VIEW Loan Officers
- ✅ Assign Loan Officers for background verification
- ✅ VIEW Loan requests
- ✅ VIEW/UPDATE/DELETE Background verification lists
- ✅ Assign Loan Officers for loan verification
- ✅ VIEW/UPDATE/DELETE Loan verification lists
- ✅ VIEW/UPDATE Help reports
- ✅ ADD/VIEW/UPDATE feedback questions
- ✅ VIEW customer feedback

### Customer Functionalities
- ✅ Apply for Loans
- ✅ VIEW loan request lists
- ✅ VIEW Help section
- ✅ ADD feedback

### Loan Officer/Field Officer Functionalities
- ✅ VIEW assigned Loan requests
- ✅ UPDATE Loan Verification details
- ✅ VIEW Help reports

## Technology Stack

### Backend
- **.NET Core 8.0** - Web API framework
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Database
- **JWT Authentication** - Secure token-based authentication
- **BCrypt** - Password hashing
- **Swagger** - API documentation

### Frontend
- **Angular 17** - Modern web framework
- **TypeScript** - Type-safe JavaScript
- **RxJS** - Reactive programming
- **Angular Router** - Client-side routing
- **HTTP Client** - API communication

## Project Structure

```
LoanManagementSystem/
├── LoanManagementSystemBackend/     # .NET Core Web API
│   ├── Controllers/                 # API Controllers
│   ├── Models/                     # Data Models
│   ├── Repositories/               # Data Access Layer
│   ├── Services/                   # Business Logic
│   ├── ViewModels/                 # Data Transfer Objects
│   └── Data/                       # Database Context
├── LoanManaggementSystemFrontend/  # Angular Frontend
│   ├── src/app/
│   │   ├── components/             # Angular Components
│   │   ├── services/               # Angular Services
│   │   ├── guards/                 # Route Guards
│   │   ├── interceptors/          # HTTP Interceptors
│   │   └── models/                 # Frontend Models
├── database-schema.sql              # Database Schema
└── README.md                       # This file
```

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+ and npm
- SQL Server (Express or full version)
- Angular CLI

### Backend Setup

1. Navigate to the backend directory:
```bash
cd LoanManagementSystemBackend
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Update the database connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LoanManagementSystem;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

4. Create and migrate the database:
```bash
dotnet ef database update
```

Or run the SQL script manually:
```bash
sqlcmd -S YOUR_SERVER_NAME -i database-schema.sql
```

5. Run the backend API:
```bash
dotnet run
```

The API will be available at `https://localhost:7147` and `http://localhost:5147`

### Frontend Setup

1. Navigate to the frontend directory:
```bash
cd LoanManaggementSystemFrontend
```

2. Install dependencies:
```bash
npm install
```

3. Run the Angular development server:
```bash
ng serve
```

The frontend will be available at `http://localhost:4200`

## Default Login Credentials

### Admin User
- **Email**: admin@loanmanagement.com
- **Password**: password

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `PUT /api/auth/change-password` - Change password

### Admin Endpoints
- `GET /api/admin/dashboard/stats` - Dashboard statistics
- `GET /api/admin/users` - Get all users
- `PUT /api/admin/users/{id}/approve` - Approve user
- `PUT /api/admin/users/{id}/reject` - Reject user
- `GET /api/admin/loans` - Get all loans
- `POST /api/admin/assign-officer` - Assign loan officer
- And many more...

### Customer Endpoints
- `GET /api/customer/profile` - Get customer profile
- `POST /api/customer/apply-loan` - Apply for loan
- `GET /api/customer/my-loans` - Get customer's loans
- `POST /api/customer/feedback` - Submit feedback
- And more...

### Officer Endpoints
- `GET /api/officer/assigned-loans` - Get assigned loans
- `PUT /api/officer/verify-loan/{id}` - Verify loan
- `GET /api/officer/dashboard/stats` - Dashboard statistics

## Security Features

- **JWT Token Authentication** - Secure token-based authentication
- **Password Hashing** - BCrypt for secure password storage
- **Role-Based Authorization** - Role-specific access control
- **CORS Configuration** - Cross-origin resource sharing
- **Input Validation** - Data validation and sanitization
- **SQL Injection Protection** - Parameterized queries via EF Core

## Database Schema

The system uses the following main tables:
- **Users** - User accounts and roles
- **Loans** - Loan applications and status
- **Verifications** - Background and loan verifications
- **Feedback** - Customer feedback
- **FeedbackQuestions** - Feedback form questions
- **Help** - Help content for different user types

## Development

### Running Tests
```bash
# Backend
dotnet test

# Frontend
ng test
```

### Building for Production
```bash
# Backend
dotnet build -c Release

# Frontend
ng build --configuration production
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For any issues or questions, please contact the development team or create an issue in the repository.
