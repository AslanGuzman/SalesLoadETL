USE [SalesSystemDB]
GO

CREATE OR ALTER VIEW dbo.vw_CustomerFullInfo
AS
SELECT
    c.CustomerID,
    c.FirstName,
    c.LastName,
    c.Email,
    c.Phone,
    ci.CityName,
    co.CountryName
FROM dbo.Customers c
INNER JOIN dbo.Cities ci ON c.CityID = ci.CityID
INNER JOIN dbo.Countries co ON ci.CountryID = co.CountryID
GO

CREATE OR ALTER VIEW dbo.vw_OrderSummary
AS
SELECT
    o.OrderID,
    o.OrderDate,
    o.Status,
    o.CustomerID,
    c.FirstName + ' ' + c.LastName AS CustomerName,
    COUNT(od.DetailID) AS TotalItems,
    SUM(od.TotalPrice) AS OrderTotal
FROM dbo.Orders o
INNER JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
LEFT JOIN dbo.OrderDetails od ON o.OrderID = od.OrderID
GROUP BY o.OrderID, o.OrderDate, o.Status, o.CustomerID, c.FirstName, c.LastName
GO

CREATE OR ALTER VIEW dbo.vw_ProductSales
AS
SELECT
    p.ProductID,
    p.ProductName,
    cat.CategoryName,
    p.Price,
    p.Stock,
    ISNULL(SUM(od.Quantity), 0) AS UnitsSold,
    ISNULL(SUM(od.TotalPrice), 0) AS RevenueGenerated
FROM dbo.Products p
INNER JOIN dbo.Categories cat ON p.CategoryID = cat.CategoryID
LEFT JOIN dbo.OrderDetails od ON p.ProductID = od.ProductID
GROUP BY p.ProductID, p.ProductName, cat.CategoryName, p.Price, p.Stock
GO

CREATE OR ALTER VIEW dbo.vw_SalesByCountry
AS
SELECT
    co.CountryName,
    COUNT(DISTINCT c.CustomerID) AS TotalCustomers,
    COUNT(DISTINCT o.OrderID) AS TotalOrders,
    ISNULL(SUM(od.TotalPrice), 0) AS TotalRevenue
FROM dbo.Countries co
INNER JOIN dbo.Cities ci ON co.CountryID = ci.CountryID
INNER JOIN dbo.Customers c ON ci.CityID = c.CityID
LEFT JOIN dbo.Orders o ON c.CustomerID = o.CustomerID
LEFT JOIN dbo.OrderDetails od ON o.OrderID = od.OrderID
GROUP BY co.CountryName
GO

CREATE OR ALTER VIEW dbo.vw_EtlLastRun
AS
SELECT
    l.EntityName,
    l.TotalRead,
    l.TotalInserted,
    l.TotalDuplicates,
    l.TotalRejected,
    l.ExecutedAt
FROM dbo.ETLLoadLog l
INNER JOIN (
    SELECT EntityName, MAX(ExecutedAt) AS LastRun
    FROM dbo.ETLLoadLog
    GROUP BY EntityName
) last ON l.EntityName = last.EntityName AND l.ExecutedAt = last.LastRun
GO
