-- Создание базы данных
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SmartShoppingDB')
BEGIN
    CREATE DATABASE SmartShoppingDB;
END
GO

USE SmartShoppingDB;
GO

-- Таблица настроек бюджета
IF OBJECT_ID('dbo.BudgetSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BudgetSettings (
        Id INT PRIMARY KEY CHECK (Id = 1),
        TotalLimit DECIMAL(18, 2) NOT NULL DEFAULT 5000.00
    );

    INSERT INTO dbo.BudgetSettings (Id, TotalLimit) VALUES (1, 5000.00);
END
GO

-- Таблица списка покупок
IF OBJECT_ID('dbo.ShoppingItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShoppingItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Price DECIMAL(18, 2) NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,
        IsBought BIT NOT NULL DEFAULT 0
    );
END
GO
