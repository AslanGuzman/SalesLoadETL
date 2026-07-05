IF DB_ID('SalesSystemDB') IS NULL
BEGIN
    CREATE DATABASE SalesSystemDB
    ON PRIMARY
    ( NAME = SalesSystem_Primary, FILENAME = 'C:\Data\SalesSystemDB.mdf', SIZE = 10MB, FILEGROWTH = 5MB )
    LOG ON
    ( NAME = SalesSystemDB_log, FILENAME = 'C:\Data\SalesSystemDB_log.ldf', SIZE = 10MB, FILEGROWTH = 5MB )
END
GO

USE [SalesSystemDB]
GO

IF NOT EXISTS (SELECT 1 FROM sys.filegroups WHERE name = 'FG_CURRENT')
BEGIN
    ALTER DATABASE SalesSystemDB ADD FILEGROUP [FG_CURRENT]
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.filegroups WHERE name = 'FG_HISTORY')
BEGIN
    ALTER DATABASE SalesSystemDB ADD FILEGROUP [FG_HISTORY]
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_files WHERE name = 'SalesSystem_Current_Data')
BEGIN
    ALTER DATABASE SalesSystemDB ADD FILE
    ( NAME = SalesSystem_Current_Data, FILENAME = 'C:\Data\CURRENT\SalesSystem_Current_Data.ndf', SIZE = 50MB, FILEGROWTH = 10MB )
    TO FILEGROUP [FG_CURRENT]
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_files WHERE name = 'SalesSystem_History_Data')
BEGIN
    ALTER DATABASE SalesSystemDB ADD FILE
    ( NAME = SalesSystem_History_Data, FILENAME = 'C:\Data\HISTORY\SalesSystem_History_Data.ndf', SIZE = 100MB, FILEGROWTH = 50MB )
    TO FILEGROUP [FG_HISTORY]
END
GO

USE [SalesSystemDB]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('dbo.FK_HistoricalOrderDetails_Products', 'F') IS NOT NULL ALTER TABLE [dbo].[HistoricalOrderDetails] DROP CONSTRAINT [FK_HistoricalOrderDetails_Products]
GO
IF OBJECT_ID('dbo.FK_HistoricalOrderDetails_Orders', 'F') IS NOT NULL ALTER TABLE [dbo].[HistoricalOrderDetails] DROP CONSTRAINT [FK_HistoricalOrderDetails_Orders]
GO
IF OBJECT_ID('dbo.FK_HistoricalOrders_Customers', 'F') IS NOT NULL ALTER TABLE [dbo].[HistoricalOrders] DROP CONSTRAINT [FK_HistoricalOrders_Customers]
GO
IF OBJECT_ID('dbo.FK_OrderDetails_Products', 'F') IS NOT NULL ALTER TABLE [dbo].[OrderDetails] DROP CONSTRAINT [FK_OrderDetails_Products]
GO
IF OBJECT_ID('dbo.FK_OrderDetails_Orders', 'F') IS NOT NULL ALTER TABLE [dbo].[OrderDetails] DROP CONSTRAINT [FK_OrderDetails_Orders]
GO
IF OBJECT_ID('dbo.FK_Orders_Customers', 'F') IS NOT NULL ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [FK_Orders_Customers]
GO
IF OBJECT_ID('dbo.FK_Products_Categories', 'F') IS NOT NULL ALTER TABLE [dbo].[Products] DROP CONSTRAINT [FK_Products_Categories]
GO
IF OBJECT_ID('dbo.FK_Customers_Cities', 'F') IS NOT NULL ALTER TABLE [dbo].[Customers] DROP CONSTRAINT [FK_Customers_Cities]
GO
IF OBJECT_ID('dbo.FK_Cities_Countries', 'F') IS NOT NULL ALTER TABLE [dbo].[Cities] DROP CONSTRAINT [FK_Cities_Countries]
GO

IF OBJECT_ID('dbo.ETLLoadLog', 'U') IS NOT NULL DROP TABLE [dbo].[ETLLoadLog]
GO
IF OBJECT_ID('dbo.HistoricalOrderDetails', 'U') IS NOT NULL DROP TABLE [dbo].[HistoricalOrderDetails]
GO
IF OBJECT_ID('dbo.HistoricalOrders', 'U') IS NOT NULL DROP TABLE [dbo].[HistoricalOrders]
GO
IF OBJECT_ID('dbo.OrderDetails', 'U') IS NOT NULL DROP TABLE [dbo].[OrderDetails]
GO
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE [dbo].[Orders]
GO
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE [dbo].[Products]
GO
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL DROP TABLE [dbo].[Customers]
GO
IF OBJECT_ID('dbo.Cities', 'U') IS NOT NULL DROP TABLE [dbo].[Cities]
GO
IF OBJECT_ID('dbo.Countries', 'U') IS NOT NULL DROP TABLE [dbo].[Countries]
GO
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE [dbo].[Categories]
GO

CREATE TABLE [dbo].[Categories](
    [CategoryID] [int] IDENTITY(1,1) NOT NULL,
    [CategoryName] [varchar](100) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryID] ASC),
    CONSTRAINT [UQ_Categories_CategoryName] UNIQUE NONCLUSTERED ([CategoryName] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[Countries](
    [CountryID] [int] IDENTITY(1,1) NOT NULL,
    [CountryName] [varchar](100) NOT NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY CLUSTERED ([CountryID] ASC),
    CONSTRAINT [UQ_Countries_CountryName] UNIQUE NONCLUSTERED ([CountryName] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[Cities](
    [CityID] [int] IDENTITY(1,1) NOT NULL,
    [CountryID] [int] NOT NULL,
    [CityName] [varchar](100) NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY CLUSTERED ([CityID] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[Customers](
    [CustomerID] [int] NOT NULL,
    [CityID] [int] NOT NULL,
    [FirstName] [varchar](100) NOT NULL,
    [LastName] [varchar](100) NOT NULL,
    [Email] [varchar](150) NULL,
    [Phone] [varchar](50) NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerID] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[Products](
    [ProductID] [int] NOT NULL,
    [CategoryID] [int] NOT NULL,
    [ProductName] [varchar](150) NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    [Stock] [int] NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ProductID] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[Orders](
    [OrderID] [int] NOT NULL,
    [CustomerID] [int] NOT NULL,
    [OrderDate] [date] NOT NULL,
    [Status] [varchar](50) NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([OrderID] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[OrderDetails](
    [DetailID] [int] IDENTITY(1,1) NOT NULL,
    [OrderID] [int] NOT NULL,
    [ProductID] [int] NOT NULL,
    [Quantity] [int] NOT NULL,
    [TotalPrice] [decimal](18, 2) NOT NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY CLUSTERED ([DetailID] ASC)
) ON [FG_CURRENT]
GO

CREATE TABLE [dbo].[HistoricalOrders](
    [OrderID] [int] NOT NULL,
    [CustomerID] [int] NOT NULL,
    [OrderDate] [date] NOT NULL,
    [Status] [varchar](50) NOT NULL,
    CONSTRAINT [PK_HistoricalOrders] PRIMARY KEY CLUSTERED ([OrderID] ASC)
) ON [FG_HISTORY]
GO

CREATE TABLE [dbo].[HistoricalOrderDetails](
    [DetailID] [int] NOT NULL,
    [OrderID] [int] NOT NULL,
    [ProductID] [int] NOT NULL,
    [Quantity] [int] NOT NULL,
    [TotalPrice] [decimal](18, 2) NOT NULL,
    CONSTRAINT [PK_HistoricalOrderDetails] PRIMARY KEY CLUSTERED ([DetailID] ASC)
) ON [FG_HISTORY]
GO

CREATE TABLE [dbo].[ETLLoadLog](
    [LogID] [int] IDENTITY(1,1) NOT NULL,
    [ProcessName] [varchar](100) NOT NULL,
    [EntityName] [varchar](100) NOT NULL,
    [TotalRead] [int] NOT NULL,
    [TotalInserted] [int] NOT NULL,
    [TotalDuplicates] [int] NOT NULL,
    [TotalRejected] [int] NOT NULL,
    [ExecutedAt] [datetime] NOT NULL CONSTRAINT [DF_ETLLoadLog_ExecutedAt] DEFAULT (GETDATE()),
    CONSTRAINT [PK_ETLLoadLog] PRIMARY KEY CLUSTERED ([LogID] ASC)
) ON [FG_CURRENT]
GO

ALTER TABLE [dbo].[Cities] WITH CHECK ADD CONSTRAINT [FK_Cities_Countries] FOREIGN KEY([CountryID])
REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[Cities] CHECK CONSTRAINT [FK_Cities_Countries]
GO

ALTER TABLE [dbo].[Customers] WITH CHECK ADD CONSTRAINT [FK_Customers_Cities] FOREIGN KEY([CityID])
REFERENCES [dbo].[Cities] ([CityID])
GO
ALTER TABLE [dbo].[Customers] CHECK CONSTRAINT [FK_Customers_Cities]
GO

ALTER TABLE [dbo].[Products] WITH CHECK ADD CONSTRAINT [FK_Products_Categories] FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Categories] ([CategoryID])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Categories]
GO

ALTER TABLE [dbo].[Orders] WITH CHECK ADD CONSTRAINT [FK_Orders_Customers] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[Customers] ([CustomerID])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Customers]
GO

ALTER TABLE [dbo].[OrderDetails] WITH CHECK ADD CONSTRAINT [FK_OrderDetails_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [FK_OrderDetails_Orders]
GO

ALTER TABLE [dbo].[OrderDetails] WITH CHECK ADD CONSTRAINT [FK_OrderDetails_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [FK_OrderDetails_Products]
GO

ALTER TABLE [dbo].[HistoricalOrders] WITH CHECK ADD CONSTRAINT [FK_HistoricalOrders_Customers] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[Customers] ([CustomerID])
GO
ALTER TABLE [dbo].[HistoricalOrders] CHECK CONSTRAINT [FK_HistoricalOrders_Customers]
GO

ALTER TABLE [dbo].[HistoricalOrderDetails] WITH CHECK ADD CONSTRAINT [FK_HistoricalOrderDetails_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[HistoricalOrders] ([OrderID])
GO
ALTER TABLE [dbo].[HistoricalOrderDetails] CHECK CONSTRAINT [FK_HistoricalOrderDetails_Orders]
GO

ALTER TABLE [dbo].[HistoricalOrderDetails] WITH CHECK ADD CONSTRAINT [FK_HistoricalOrderDetails_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[HistoricalOrderDetails] CHECK CONSTRAINT [FK_HistoricalOrderDetails_Products]
GO
