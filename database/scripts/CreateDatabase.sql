
IF DB_ID('BizERPDb') IS NULL
    CREATE DATABASE BizERPDb;
GO

USE BizERPDb;
GO

IF OBJECT_ID('dbo.Roles') IS NULL
BEGIN
    CREATE TABLE Roles
    (
        Id int IDENTITY PRIMARY KEY,
        Name nvarchar(50) NOT NULL UNIQUE,
        Description nvarchar(250)
    );

    CREATE TABLE Users
    (
        Id int IDENTITY PRIMARY KEY,
        FirstName nvarchar(100) NOT NULL,
        LastName nvarchar(100) NOT NULL,
        Email nvarchar(256) NOT NULL UNIQUE,
        PasswordHash nvarchar(500) NOT NULL,
        Phone nvarchar(50),
        RoleId int NOT NULL,
        IsActive bit NOT NULL DEFAULT 1,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Users_Roles
            FOREIGN KEY(RoleId) REFERENCES Roles(Id)
    );

    CREATE TABLE Employees
    (
        Id int IDENTITY PRIMARY KEY,
        EmployeeCode nvarchar(50) NOT NULL UNIQUE,
        FirstName nvarchar(100) NOT NULL,
        LastName nvarchar(100) NOT NULL,
        Email nvarchar(256) NOT NULL UNIQUE,
        Phone nvarchar(50),
        Department nvarchar(100),
        Position nvarchar(100),
        HireDate datetime2 NOT NULL,
        Salary decimal(18,2) NOT NULL,
        IsActive bit NOT NULL DEFAULT 1,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL
    );

    CREATE TABLE Customers
    (
        Id int IDENTITY PRIMARY KEY,
        CustomerCode nvarchar(50) NOT NULL UNIQUE,
        Name nvarchar(200) NOT NULL,
        Email nvarchar(256),
        Phone nvarchar(50),
        Address nvarchar(300),
        City nvarchar(100),
        State nvarchar(100),
        Country nvarchar(100),
        PostalCode nvarchar(30),
        IsActive bit NOT NULL DEFAULT 1,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL
    );

    CREATE TABLE Suppliers
    (
        Id int IDENTITY PRIMARY KEY,
        SupplierCode nvarchar(50) NOT NULL UNIQUE,
        Name nvarchar(200) NOT NULL,
        Email nvarchar(256),
        Phone nvarchar(50),
        Address nvarchar(300),
        City nvarchar(100),
        State nvarchar(100),
        Country nvarchar(100),
        PostalCode nvarchar(30),
        IsActive bit NOT NULL DEFAULT 1,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL
    );

    CREATE TABLE Categories
    (
        Id int IDENTITY PRIMARY KEY,
        Name nvarchar(150) NOT NULL,
        Description nvarchar(300),
        IsActive bit NOT NULL DEFAULT 1
    );

    CREATE TABLE Products
    (
        Id int IDENTITY PRIMARY KEY,
        SKU nvarchar(80) NOT NULL UNIQUE,
        Name nvarchar(200) NOT NULL,
        Description nvarchar(500),
        CategoryId int NOT NULL,
        CostPrice decimal(18,2) NOT NULL,
        SellingPrice decimal(18,2) NOT NULL,
        QuantityInStock decimal(18,3) NOT NULL,
        ReorderLevel decimal(18,3) NOT NULL,
        Unit nvarchar(30) NOT NULL,
        IsActive bit NOT NULL DEFAULT 1,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Products_Categories
            FOREIGN KEY(CategoryId) REFERENCES Categories(Id)
    );

    CREATE TABLE Warehouses
    (
        Id int IDENTITY PRIMARY KEY,
        Code nvarchar(50) NOT NULL UNIQUE,
        Name nvarchar(150) NOT NULL,
        Location nvarchar(300),
        IsActive bit NOT NULL DEFAULT 1
    );

    CREATE TABLE InventoryStocks
    (
        Id int IDENTITY PRIMARY KEY,
        ProductId int NOT NULL,
        WarehouseId int NOT NULL,
        Quantity decimal(18,3) NOT NULL,
        ReservedQuantity decimal(18,3) NOT NULL,
        UpdatedAt datetime2 NOT NULL,
        CONSTRAINT UQ_InventoryStocks
            UNIQUE(ProductId, WarehouseId),
        CONSTRAINT FK_InventoryStocks_Product
            FOREIGN KEY(ProductId) REFERENCES Products(Id),
        CONSTRAINT FK_InventoryStocks_Warehouse
            FOREIGN KEY(WarehouseId) REFERENCES Warehouses(Id)
    );

    CREATE TABLE InventoryTransactions
    (
        Id int IDENTITY PRIMARY KEY,
        ProductId int NOT NULL,
        WarehouseId int NOT NULL,
        TransactionType int NOT NULL,
        Quantity decimal(18,3) NOT NULL,
        ReferenceType nvarchar(50),
        ReferenceId int,
        Notes nvarchar(500),
        CreatedAt datetime2 NOT NULL,
        CreatedBy int,
        CONSTRAINT FK_InvTx_Product
            FOREIGN KEY(ProductId) REFERENCES Products(Id),
        CONSTRAINT FK_InvTx_Warehouse
            FOREIGN KEY(WarehouseId) REFERENCES Warehouses(Id)
    );

    CREATE TABLE SalesOrders
    (
        Id int IDENTITY PRIMARY KEY,
        OrderNumber nvarchar(80) NOT NULL UNIQUE,
        CustomerId int NOT NULL,
        OrderDate datetime2 NOT NULL,
        Status int NOT NULL,
        SubTotal decimal(18,2) NOT NULL,
        TaxAmount decimal(18,2) NOT NULL,
        DiscountAmount decimal(18,2) NOT NULL,
        TotalAmount decimal(18,2) NOT NULL,
        CreatedBy int,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Sales_Customer
            FOREIGN KEY(CustomerId) REFERENCES Customers(Id)
    );

    CREATE TABLE SalesOrderItems
    (
        Id int IDENTITY PRIMARY KEY,
        SalesOrderId int NOT NULL,
        ProductId int NOT NULL,
        Quantity decimal(18,3) NOT NULL,
        UnitPrice decimal(18,2) NOT NULL,
        Discount decimal(18,2) NOT NULL,
        Tax decimal(18,2) NOT NULL,
        Total decimal(18,2) NOT NULL,
        CONSTRAINT FK_SalesItems_Order
            FOREIGN KEY(SalesOrderId) REFERENCES SalesOrders(Id),
        CONSTRAINT FK_SalesItems_Product
            FOREIGN KEY(ProductId) REFERENCES Products(Id)
    );

    CREATE TABLE PurchaseOrders
    (
        Id int IDENTITY PRIMARY KEY,
        PurchaseOrderNumber nvarchar(80) NOT NULL UNIQUE,
        SupplierId int NOT NULL,
        OrderDate datetime2 NOT NULL,
        ExpectedDate datetime2 NULL,
        Status int NOT NULL,
        SubTotal decimal(18,2) NOT NULL,
        TaxAmount decimal(18,2) NOT NULL,
        DiscountAmount decimal(18,2) NOT NULL,
        TotalAmount decimal(18,2) NOT NULL,
        CreatedBy int,
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Purchase_Supplier
            FOREIGN KEY(SupplierId) REFERENCES Suppliers(Id)
    );

    CREATE TABLE PurchaseOrderItems
    (
        Id int IDENTITY PRIMARY KEY,
        PurchaseOrderId int NOT NULL,
        ProductId int NOT NULL,
        Quantity decimal(18,3) NOT NULL,
        UnitCost decimal(18,2) NOT NULL,
        Discount decimal(18,2) NOT NULL,
        Tax decimal(18,2) NOT NULL,
        Total decimal(18,2) NOT NULL,
        CONSTRAINT FK_PurchaseItems_Order
            FOREIGN KEY(PurchaseOrderId) REFERENCES PurchaseOrders(Id),
        CONSTRAINT FK_PurchaseItems_Product
            FOREIGN KEY(ProductId) REFERENCES Products(Id)
    );

    CREATE INDEX IX_InventoryTransactions_ProductId
        ON InventoryTransactions(ProductId);

    CREATE INDEX IX_InventoryTransactions_CreatedAt
        ON InventoryTransactions(CreatedAt);

    CREATE INDEX IX_Employees_Email
        ON Employees(Email);

    CREATE INDEX IX_Products_Name
        ON Products(Name);
END
GO
