CREATE DATABASE GuardiasDb;
GO

USE GuardiasDb;
GO

CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

CREATE UNIQUE INDEX IX_Users_Username
ON Users (Username);
GO

INSERT INTO Users
(
    Username,
    PasswordHash,
    FullName,
    Role,
    IsActive
)
VALUES
(
    'admin',
    '1234',
    'Administrador del Sistema',
    'Admin',
    1
);
GO
