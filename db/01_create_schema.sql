CREATE DATABASE TaskFlow;
GO
USE TaskFlow;
GO

-- Users
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

-- Tasks
CREATE TABLE dbo.Tasks (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tasks PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Tasks_Status DEFAULT 'Pending',
    AssignedUserId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Tasks_CreatedAt DEFAULT SYSUTCDATETIME(),
    AdditionalDataJson NVARCHAR(MAX) NULL,

    CONSTRAINT FK_Tasks_Users FOREIGN KEY (AssignedUserId) REFERENCES dbo.Users(Id),

    CONSTRAINT CK_Tasks_Status CHECK (Status IN ('Pending','InProgress','Done')),
    CONSTRAINT CK_Tasks_AdditionalDataJson CHECK (AdditionalDataJson IS NULL OR ISJSON(AdditionalDataJson) = 1)
);
GO

-- Índice
CREATE INDEX IX_Tasks_AssignedUserId_CreatedAt
ON dbo.Tasks (AssignedUserId, CreatedAt DESC);
GO
