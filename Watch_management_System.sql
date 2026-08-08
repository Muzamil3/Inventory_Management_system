
Use Watch_management_System
---------------------------------------------
-- 1. USER Table
---------------------------------------------
CREATE TABLE [USER] (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(255) NOT NULL, 
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(255) NOT NULL
);
INSERT INTO [USER] (Username, Password, Role)
--VALUES ('Shehroz', '123', 'Admin');
VALUES ('Empl', '1234', 'Employee');

---------------------------------------------
-- 2. Supplier Table
---------------------------------------------
CREATE TABLE Supplier (
    SupId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(255),
    Phone VARCHAR(255),
    Address VARCHAR(255),
    Email VARCHAR(255),
    Brandname VARCHAR(255) UNIQUE NOT NULL
);

---------------------------------------------
-- 3. Product Table
---------------------------------------------
CREATE TABLE Product (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(255),
    Category VARCHAR(255),
    CostPrice DECIMAL(10, 2),
    SalePrice DECIMAL(10, 2),
    Quantity INT,
    Brandname VARCHAR(255),

    FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);

---------------------------------------------
-- 4. Customer Table (NO BrandNameC)
---------------------------------------------
CREATE TABLE Customer (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    fName varchar(50),
    lName varchar(50),
    Phone VARCHAR(255),
    Address VARCHAR(255),
    Shopname VARCHAR(255) UNIQUE NOT NULL,

    
);
INSERT INTO Customer (fName, lName, Phone, Address, Shopname)
VALUES ('Walk-in', 'In', '0000000000', 'N/A', 'Walk-in');
-- 7. Employee Table
---------------------------------------------
CREATE TABLE Employee (
    EmployeeID INT PRIMARY KEY REFERENCES [USER](Id),
    Name VARCHAR(100) NOT NULL,
    FatherName VARCHAR(100),
    CNIC VARCHAR(15),
    Phone VARCHAR(15) NOT NULL,
    Email VARCHAR(100),
    Address VARCHAR(255),
    JoinDate DATE NOT NULL,
    LeavingDate DATE,
    Salary DECIMAL(10,2),
    Status VARCHAR(10) NOT NULL DEFAULT 'Active'
);

---------------------------------------------
-- 9. Sale Table (Uses Shopname instead of BrandNameC)
---------------------------------------------
CREATE TABLE Sale (
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    Shopname VARCHAR(255),   -- FK From Customer
    UserID INT,
    SaleDate DATETIME,
    TotalAmount DECIMAL(10, 2),

    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname),
    --FOREIGN KEY (UserID) REFERENCES [USER](Id)
);

---------------------------------------------
-- 10. SaleItem Table
---------------------------------------------
CREATE TABLE SaleItem (
    SaleItemID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT,
    ProductID INT,
    Quantity INT,
    SalePrice DECIMAL(10, 2),

    FOREIGN KEY (SaleID) REFERENCES Sale(SaleID),
    FOREIGN KEY (ProductID) REFERENCES Product(ProductId)
);

---------------------------------------------
-- 11. Return Table
---------------------------------------------
CREATE TABLE [Return] (
    ReturnID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT,
    UserID INT,
    ReturnDate DATETIME,
    ReasonType VARCHAR(255),

    FOREIGN KEY (SaleID) REFERENCES Sale(SaleID),
    FOREIGN KEY (UserID) REFERENCES [USER](Id)
);

---------------------------------------------
-- 12. ReturnItem Table
---------------------------------------------
CREATE TABLE ReturnItem (
    ReturnItemID INT PRIMARY KEY IDENTITY(1,1),
    ReturnID INT,
    ProductID INT,
    ReturnQty INT,
    FOREIGN KEY (ReturnID) REFERENCES [Return](ReturnID),
    FOREIGN KEY (ProductID) REFERENCES Product(ProductId)
);

---------------------------------------------
-- 13. Cashflow Table
---------------------------------------------
CREATE TABLE Cashflow (
    CashflowID INT IDENTITY(1,1) PRIMARY KEY,
    TxnDate DATETIME NOT NULL DEFAULT GETDATE(),
    CashIn DECIMAL(10,2) DEFAULT 0,
    CashOut DECIMAL(10,2) DEFAULT 0,
    Total_Cash DECIMAL(10,2) NOT NULL,   -- running cash balance
    Remarks VARCHAR(255),
);

---------------------------------------------
-- 16. PaymentRecive Table
---------------------------------------------
CREATE TABLE PaymentRecive (
    PRID INT PRIMARY KEY IDENTITY(1,1),
    Shopname VARCHAR(255),
    Amount DECIMAL(10, 2),
    Description varchar(150),
    Date DATETIME,

    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname)
);
---------------------------------------------
-- 17. PaymentGiven Table
---------------------------------------------
CREATE TABLE PaymentGiven (
    PGID INT PRIMARY KEY IDENTITY(1,1),
    Brandname VARCHAR(255),
    Amount DECIMAL(10, 2),
    Date DATETIME,
    Description VArchar(150),
    FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);
CREATE TABLE SupplierAccount (
    AccountID INT IDENTITY(1,1) PRIMARY KEY,

    Brandname VARCHAR(255) NOT NULL,   -- FK from Supplier
    PurchaseID INT NULL,               -- optional (purchase record)

    TxnDate DATETIME NOT NULL DEFAULT GETDATE(),

    Debit DECIMAL(10,2) NULL,           -- Purchase Amount
    Credit DECIMAL(10,2) NULL,          -- Payment Given

    Balance DECIMAL(10,2) NOT NULL,     -- Running Balance

    Remarks VARCHAR(255) NULL,

    CONSTRAINT FK_SupplierAccount_Supplier
        FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);
CREATE TABLE CustomerAccount (
    AccountID INT IDENTITY(1,1) PRIMARY KEY,

    Shopname VARCHAR(255) NOT NULL,
    SaleID INT NULL,

    TxnDate DATETIME NOT NULL DEFAULT GETDATE(),

    Debit DECIMAL(10,2) DEFAULT 0,   -- Sale Amount
    Credit DECIMAL(10,2) DEFAULT 0,  -- Payment Received

    Balance DECIMAL(10,2) NOT NULL,  -- Running Balance

    Remarks VARCHAR(255),

    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname),
    FOREIGN KEY (SaleID) REFERENCES Sale(SaleID)
);