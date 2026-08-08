create database WatchInventoryDatabase;
use WatchInventoryDatabase;

CREATE TABLE [USER] (
    Id INT PRIMARY KEY IDENTITY(1,1),
   Username VARCHAR(255) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(255) NOT NULL
);

INSERT INTO [USER] (Name, Username, Password, Role)
VALUES ('Shehroz Malik', 'Shehroz', '123', 'Admin');


CREATE TABLE Supplier (
    SupId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(255),
    Phone VARCHAR(255),
    Address VARCHAR(255),
    Email VARCHAR(255),
    Brandname VARCHAR(255) UNIQUE NOT NULL
);
select * from Supplier
select * from 


CREATE TABLE Employee (
    EmployeeID INT PRIMARY KEY REFERENCES [USER](Id),   -- same ID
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
select * from Employee
select * from employee









---------------------------------------------
-- 3. Product Table
---------------------------------------------
CREATE TABLE Product (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(255) UNIQUE NOT NULL,
    Category VARCHAR(255),
    CostPrice DECIMAL(10, 2),
    SalePrice DECIMAL(10, 2),
    Quantity INT,
    Brandname VARCHAR(255),
    FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);

---------------------------------------------
-- 4. Customer Table
---------------------------------------------
CREATE TABLE Customer (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    Type VARCHAR(50),
    Phone VARCHAR(255),
    Address VARCHAR(255),
    Shopname VARCHAR(255) UNIQUE NOT NULL,
    CONSTRAINT CHK_CustomerType CHECK (Type IN ('regular', 'walking'))
);

---------------------------------------------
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
-- 8. DamagedStock Table
---------------------------------------------
CREATE TABLE DamagedStock (
    DamgeID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT,
    Qty INT,
    Date DATETIME,
    Reason VARCHAR(255),
    FOREIGN KEY (ProductID) REFERENCES Product(ProductId)
);

---------------------------------------------
-- 9. Sale Table
---------------------------------------------
CREATE TABLE Sale (
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    Shopname VARCHAR(255),
    UserID INT,
    SaleDate DATETIME,
    TotalAmount DECIMAL(10, 2),
    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname),
    FOREIGN KEY (UserID) REFERENCES [USER](Id)
);

---------------------------------------------
-- 10. SaleItem Table
---------------------------------------------
CREATE TABLE SaleItem (
    SaleItemID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT,
    ProductID INT,
    Quantity INT,
    SALEITEMTOTAL DECIMAL(10, 2),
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
-- 16. PaymentRecive Table  (moved up)
---------------------------------------------
CREATE TABLE PaymentRecive (
    PRID INT PRIMARY KEY IDENTITY(1,1),
    Shopname VARCHAR(255),
    Amount DECIMAL(10, 2),
    Date DATETIME,
    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname)
);

---------------------------------------------
-- 17. PaymentGiven Table  (moved up)
---------------------------------------------
CREATE TABLE PaymentGiven (
    PGID INT PRIMARY KEY IDENTITY(1,1),
    Brandname VARCHAR(255),
    Amount DECIMAL(10, 2),
    Date DATETIME,
    FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);

---------------------------------------------
-- 13. Cashflow Table (now safe — referenced tables exist)
---------------------------------------------
CREATE TABLE Cashflow (
    CashflowID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    Cashin DECIMAL(10, 2),
    Cashout DECIMAL(10, 2),
    PRID INT,
    PGID INT,
    FOREIGN KEY (PRID) REFERENCES PaymentRecive(PRID),
    FOREIGN KEY (PGID) REFERENCES PaymentGiven(PGID),
    FOREIGN KEY (UserID) REFERENCES [USER](Id)
);

---------------------------------------------
-- 14. SupplierAccount Table
---------------------------------------------
CREATE TABLE SupplierAccount (
    SR_no INT PRIMARY KEY IDENTITY(1,1),
    Brandname VARCHAR(255),
    Amount INT,
    PaymentDate DATE,
    BalanceAfter DECIMAL(10,2),
    FOREIGN KEY (Brandname) REFERENCES Supplier(Brandname)
);

---------------------------------------------
-- 15. CustomerAccount Table
---------------------------------------------
CREATE TABLE CustomerAccount (
    SR_no INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT,
    PaymentDate DATE,
    Amount INT,
    BalanceAfter DECIMAL(10, 2),
    Shopname VARCHAR(255),
    FOREIGN KEY (SaleID) REFERENCES Sale(SaleID),
    FOREIGN KEY (Shopname) REFERENCES Customer(Shopname)
);


select * from Employee
