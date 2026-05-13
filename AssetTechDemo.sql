-- ============================================
-- AssetTech Demo - Full Database Setup Script
-- Creates the database, Assets table, and sample data
-- ============================================

-- 1. Create the database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AssetTechDemo')
BEGIN
    CREATE DATABASE AssetTechDemo;
END
GO

-- 2. Switch to the database
USE AssetTechDemo;
GO

-- 3. Drop the Assets table if it exists
IF OBJECT_ID('dbo.Assets', 'U') IS NOT NULL
    DROP TABLE dbo.Assets;
GO

-- 4. Create the Assets table
CREATE TABLE dbo.Assets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Region NVARCHAR(50) NOT NULL
);
GO

-- 5. Insert sample data
INSERT INTO dbo.Assets (Name, Category, Region) VALUES
('Dell Latitude 5520', 'Electronics', 'East'),
('Ford F-150 Utility Truck', 'Vehicle', 'South'),
('Office Desk - Standing', 'Furniture', 'West'),
('HP LaserJet Pro M404dn', 'Electronics', 'North'),
('Caterpillar Mini Excavator', 'Heavy Equipment', 'South'),
('Lenovo ThinkPad T14', 'Electronics', 'East'),
('Warehouse Pallet Jack', 'Equipment', 'Central'),
('Conference Room Projector', 'Electronics', 'West'),
('Safety Helmet - Type 1', 'Safety', 'North'),
('Forklift - Toyota 8FGCU25', 'Vehicle', 'Central'),
('test1', 'Electronincs', 'West'),
('test', 'electronics', 'East');
GO

