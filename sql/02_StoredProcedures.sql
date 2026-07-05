USE [SalesSystemDB]
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetOrCreateCountry
    @CountryName VARCHAR(100),
    @CountryID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    SELECT @CountryID = CountryID FROM dbo.Countries WHERE CountryName = @CountryName

    IF @CountryID IS NULL
    BEGIN
        INSERT INTO dbo.Countries (CountryName) VALUES (@CountryName)
        SET @CountryID = SCOPE_IDENTITY()
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetOrCreateCity
    @CityName VARCHAR(100),
    @CountryID INT,
    @CityID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    SELECT @CityID = CityID FROM dbo.Cities WHERE CityName = @CityName AND CountryID = @CountryID

    IF @CityID IS NULL
    BEGIN
        INSERT INTO dbo.Cities (CountryID, CityName) VALUES (@CountryID, @CityName)
        SET @CityID = SCOPE_IDENTITY()
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetOrCreateCategory
    @CategoryName VARCHAR(100),
    @CategoryID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    SELECT @CategoryID = CategoryID FROM dbo.Categories WHERE CategoryName = @CategoryName

    IF @CategoryID IS NULL
    BEGIN
        INSERT INTO dbo.Categories (CategoryName) VALUES (@CategoryName)
        SET @CategoryID = SCOPE_IDENTITY()
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertCustomer
    @CustomerID INT,
    @CityID INT,
    @FirstName VARCHAR(100),
    @LastName VARCHAR(100),
    @Email VARCHAR(150),
    @Phone VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON

    IF EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID = @CustomerID)
    BEGIN
        RAISERROR('DUPLICATE_CUSTOMER', 16, 1)
        RETURN
    END

    INSERT INTO dbo.Customers (CustomerID, CityID, FirstName, LastName, Email, Phone)
    VALUES (@CustomerID, @CityID, @FirstName, @LastName, @Email, @Phone)
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertProduct
    @ProductID INT,
    @CategoryID INT,
    @ProductName VARCHAR(150),
    @Price DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON

    IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductID = @ProductID)
    BEGIN
        RAISERROR('DUPLICATE_PRODUCT', 16, 1)
        RETURN
    END

    INSERT INTO dbo.Products (ProductID, CategoryID, ProductName, Price, Stock)
    VALUES (@ProductID, @CategoryID, @ProductName, @Price, @Stock)
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertOrder
    @OrderID INT,
    @CustomerID INT,
    @OrderDate DATE,
    @Status VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON

    IF EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderID = @OrderID)
    BEGIN
        RAISERROR('DUPLICATE_ORDER', 16, 1)
        RETURN
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID = @CustomerID)
    BEGIN
        RAISERROR('CUSTOMER_NOT_FOUND', 16, 1)
        RETURN
    END

    INSERT INTO dbo.Orders (OrderID, CustomerID, OrderDate, Status)
    VALUES (@OrderID, @CustomerID, @OrderDate, @Status)
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertOrderDetail
    @OrderID INT,
    @ProductID INT,
    @Quantity INT,
    @TotalPrice DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON

    IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderID = @OrderID)
    BEGIN
        RAISERROR('ORDER_NOT_FOUND', 16, 1)
        RETURN
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductID = @ProductID)
    BEGIN
        RAISERROR('PRODUCT_NOT_FOUND', 16, 1)
        RETURN
    END

    IF EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderID = @OrderID AND ProductID = @ProductID)
    BEGIN
        RAISERROR('DUPLICATE_ORDERDETAIL', 16, 1)
        RETURN
    END

    INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, TotalPrice)
    VALUES (@OrderID, @ProductID, @Quantity, @TotalPrice)
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertEtlLog
    @ProcessName VARCHAR(100),
    @EntityName VARCHAR(100),
    @TotalRead INT,
    @TotalInserted INT,
    @TotalDuplicates INT,
    @TotalRejected INT
AS
BEGIN
    SET NOCOUNT ON

    INSERT INTO dbo.ETLLoadLog (ProcessName, EntityName, TotalRead, TotalInserted, TotalDuplicates, TotalRejected)
    VALUES (@ProcessName, @EntityName, @TotalRead, @TotalInserted, @TotalDuplicates, @TotalRejected)
END
GO
