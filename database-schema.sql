-- Loan Management System Database Schema

-- Users Table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'Customer', -- Admin, Customer, Officer
    IsApproved BIT NOT NULL DEFAULT 0,
    IsEnabled BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Loans Table
CREATE TABLE Loans (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Rejected
    AssignedOfficerId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (CustomerId) REFERENCES Users(Id),
    FOREIGN KEY (AssignedOfficerId) REFERENCES Users(Id)
);

-- Verifications Table
CREATE TABLE Verifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    OfficerId INT NOT NULL,
    Remarks NVARCHAR(MAX) NOT NULL,
    VerificationType NVARCHAR(50) NOT NULL DEFAULT 'Loan', -- Background, Loan
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Rejected
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (LoanId) REFERENCES Loans(Id),
    FOREIGN KEY (OfficerId) REFERENCES Users(Id)
);

-- Help Table
CREATE TABLE Help (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Content NVARCHAR(MAX) NOT NULL,
    Type NVARCHAR(50) NOT NULL DEFAULT 'general', -- admin, customer, officer, general
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Feedback Questions Table
CREATE TABLE FeedbackQuestions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    QuestionText NVARCHAR(MAX) NOT NULL,
    [Order] INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Feedback Table
CREATE TABLE Feedback (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Insert Default Admin User
INSERT INTO Users (Name, Email, PasswordHash, Role, IsApproved) 
VALUES ('Admin', 'admin@loanmanagement.com', '$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.', 'Admin', 1);

-- Insert Default Help Content
INSERT INTO Help (Content, Type) VALUES 
('Welcome to Loan Management System. For any assistance, please contact support.', 'general'),
('Admin Dashboard: Manage users, loans, and system settings.', 'admin'),
('Customer Portal: Apply for loans and track your applications.', 'customer'),
('Officer Portal: Review loan applications and submit verification reports.', 'officer');

-- Insert Default Feedback Questions
INSERT INTO FeedbackQuestions (QuestionText, [Order]) VALUES 
('How satisfied are you with our loan application process?', 1),
('How would you rate the customer service provided?', 2),
('How likely are you to recommend our services to others?', 3);