CREATE DATABASE CommandBuilderDB;
GO

USE CommandBuilderDB;
GO

CREATE TABLE Students
(
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Age INT NOT NULL
);
GO

INSERT INTO Students (FullName, Age)
VALUES
    ('Amina Hassan', 20),
    ('Ahmed Ali', 22),
    ('Maryan Omar', 21);
GO

SELECT * FROM Students;
GO
