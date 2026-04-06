IF DB_ID(''StudentManagementSystemDb'') IS NULL
BEGIN
    CREATE DATABASE StudentManagementSystemDb;
END
GO

USE StudentManagementSystemDb;
GO

IF OBJECT_ID(''dbo.Students'', ''U'') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        Age INT NOT NULL,
        Course NVARCHAR(100) NOT NULL,
        CreatedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Email, Age, Course, CreatedDate)
    VALUES
        (''Aarav Kumar'', ''aarav.kumar@example.com'', 22, ''Information Technology'', SYSUTCDATETIME()),
        (''Diya Sharma'', ''diya.sharma@example.com'', 20, ''Electronics'', SYSUTCDATETIME());
END
GO
