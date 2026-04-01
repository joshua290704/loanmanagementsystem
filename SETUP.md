# Loan Management System - Setup Guide

## Quick Start

This guide will help you set up the Loan Management System on your local machine.

## Prerequisites

Before you begin, ensure you have the following installed:

1. **.NET 8.0 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **Node.js 18+** - [Download here](https://nodejs.org/)
3. **SQL Server** (Express or full version) - [Download here](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
4. **Git** - [Download here](https://git-scm.com/)

## Step 1: Clone the Repository

```bash
git clone <repository-url>
cd loanmanagementsystem
```

## Step 2: Backend Setup

### 2.1 Navigate to Backend Directory
```bash
cd LoanManagementSystemBackend
```

### 2.2 Restore Dependencies
```bash
dotnet restore
```

### 2.3 Configure Database Connection

Open `appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME\\SQLEXPRESS;Database=LoanManagementSystem;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

**Replace `YOUR_SERVER_NAME` with your SQL Server instance name.**

### 2.4 Create Database

You have two options:

**Option A: Use Entity Framework Migrations**
```bash
dotnet ef database update
```

**Option B: Run SQL Script Manually**
1. Open SQL Server Management Studio
2. Connect to your server
3. Execute the `database-schema.sql` script

### 2.5 Run the Backend API

```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7147`
- HTTP: `http://localhost:5147`

## Step 3: Frontend Setup

### 3.1 Navigate to Frontend Directory
```bash
cd ../LoanManaggementSystemFrontend
```

### 3.2 Install Dependencies
```bash
npm install
```

### 3.3 Run the Angular Development Server
```bash
ng serve
```

The frontend will be available at `http://localhost:4200`

## Step 4: Access the Application

### Default Admin Login
- **URL**: `http://localhost:4200/login`
- **Email**: `admin@loanmanagement.com`
- **Password**: `password`

### First-Time Setup

1. **Login as Admin** using the default credentials
2. **Create Users**: Navigate to Admin → Users to create customers and loan officers
3. **Approve Users**: Approve newly created users
4. **Test Workflow**: Create test loan applications and verify the complete loan process

## Step 5: Testing the System

### Test Customer Workflow
1. Register as a new customer
2. Wait for admin approval
3. Login and apply for a loan
4. Track loan status

### Test Officer Workflow
1. Register as a loan officer
2. Wait for admin approval
3. Login to view assigned loans
4. Verify loan applications

### Test Admin Workflow
1. Login as admin
2. Manage users (approve/reject)
3. Assign officers to loans
4. Monitor system statistics

## Troubleshooting

### Common Issues

**1. Database Connection Error**
```
Error: A network-related or instance-specific error occurred while establishing a connection to SQL Server
```
**Solution**: 
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure TCP/IP is enabled in SQL Server Configuration Manager

**2. CORS Error**
```
Error: CORS policy: No 'Access-Control-Allow-Origin' header is present
```
**Solution**: 
- Ensure backend is running
- Check CORS configuration in Program.cs
- Verify frontend API URL in environment.ts

**3. JWT Token Issues**
```
Error: 401 Unauthorized
```
**Solution**: 
- Check JWT configuration in appsettings.json
- Verify user is approved and enabled
- Clear browser localStorage

**4. Frontend Build Errors**
```
Error: Cannot find module
```
**Solution**: 
- Run `npm install` in frontend directory
- Check Node.js version (should be 18+)
- Delete node_modules and reinstall

### Port Conflicts

If ports are already in use:

**Backend**: Change launchSettings.json
```json
{
  "profiles": {
    "https": {
      "applicationUrl": "https://localhost:7148"
    }
  }
}
```

**Frontend**: Use different port
```bash
ng serve --port 4201
```

## Development Tips

### Backend Development
- Use Swagger UI at `https://localhost:7147/swagger` for API testing
- Check `Logs` folder for application logs
- Use SQL Server Profiler for database debugging

### Frontend Development
- Use browser developer tools for debugging
- Check Network tab for API calls
- Use Angular CLI for component generation: `ng generate component component-name`

## Production Deployment

### Backend
1. Build the application: `dotnet build -c Release`
2. Configure production database
3. Set up IIS or use Docker
4. Configure HTTPS certificates
5. Set up proper logging and monitoring

### Frontend
1. Build for production: `ng build --configuration production`
2. Configure web server (IIS, Nginx, Apache)
3. Set up proper routing
4. Configure HTTPS
5. Set up CDN for static assets

## Support

For additional support:
1. Check the main README.md file
2. Review the API documentation in Swagger
3. Check browser console for JavaScript errors
4. Verify backend logs for API errors

## Security Considerations

1. **Change default passwords** immediately after first login
2. **Use HTTPS** in production
3. **Validate all inputs** on both client and server
4. **Implement rate limiting** for API endpoints
5. **Regular security updates** for all dependencies
6. **Backup database** regularly
7. **Monitor access logs** for suspicious activity
