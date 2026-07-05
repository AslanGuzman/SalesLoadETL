USE [SalesSystemDB]
GO

SELECT 'Categories' AS TableName, COUNT(*) AS TotalRows FROM dbo.Categories
UNION ALL
SELECT 'Countries', COUNT(*) FROM dbo.Countries
UNION ALL
SELECT 'Cities', COUNT(*) FROM dbo.Cities
UNION ALL
SELECT 'Customers', COUNT(*) FROM dbo.Customers
UNION ALL
SELECT 'Products', COUNT(*) FROM dbo.Products
UNION ALL
SELECT 'Orders', COUNT(*) FROM dbo.Orders
UNION ALL
SELECT 'OrderDetails', COUNT(*) FROM dbo.OrderDetails
GO

SELECT o.OrderID, o.CustomerID
FROM dbo.Orders o
LEFT JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
WHERE c.CustomerID IS NULL
GO

SELECT od.DetailID, od.OrderID, od.ProductID
FROM dbo.OrderDetails od
LEFT JOIN dbo.Orders o ON od.OrderID = o.OrderID
LEFT JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.OrderID IS NULL OR p.ProductID IS NULL
GO

SELECT CustomerID, COUNT(*) AS Occurrences
FROM dbo.Customers
GROUP BY CustomerID
HAVING COUNT(*) > 1
GO

SELECT c.CustomerID, c.FirstName, c.LastName, ci.CityName, co.CountryName
FROM dbo.Customers c
LEFT JOIN dbo.Cities ci ON c.CityID = ci.CityID
LEFT JOIN dbo.Countries co ON ci.CountryID = co.CountryID
WHERE ci.CityID IS NULL OR co.CountryID IS NULL
GO

SELECT p.ProductID, p.ProductName, p.CategoryID
FROM dbo.Products p
LEFT JOIN dbo.Categories cat ON p.CategoryID = cat.CategoryID
WHERE cat.CategoryID IS NULL
GO

SELECT TOP 20 *
FROM dbo.vw_OrderSummary
ORDER BY OrderTotal DESC
GO

SELECT * FROM dbo.vw_EtlLastRun
GO
