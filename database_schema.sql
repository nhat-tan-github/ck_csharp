-- Script tạo database cho hệ thống Quản Lý Phòng Net
-- Sử dụng cho SQL Server

USE master;
GO

-- Tạo database mới
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyPhongNet')
BEGIN
    CREATE DATABASE QuanLyPhongNet;
END
GO

USE QuanLyPhongNet;
GO

-- Tạo bảng __EFMigrationsHistory
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[__EFMigrationsHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END
GO

-- Tạo bảng Categories
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [CategoryID] int IDENTITY(1,1) NOT NULL,
        [CategoryName] nvarchar(100) NOT NULL,
        [UnitLot] nvarchar(50) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryID])
    );
END
GO

-- Tạo bảng GroupUsers
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GroupUsers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[GroupUsers] (
        [GroupUserID] int IDENTITY(1,1) NOT NULL,
        [GroupUserName] nvarchar(100) NOT NULL,
        [TypeName] nvarchar(100) NULL,
        CONSTRAINT [PK_GroupUsers] PRIMARY KEY ([GroupUserID])
    );
END
GO

-- Tạo bảng GroupClients
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GroupClients]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[GroupClients] (
        [GroupClientID] int IDENTITY(1,1) NOT NULL,
        [GroupClientName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        CONSTRAINT [PK_GroupClients] PRIMARY KEY ([GroupClientID])
    );
END
GO

-- Tạo bảng Users
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [UserID] int IDENTITY(1,1) NOT NULL,
        [UserName] nvarchar(100) NOT NULL,
        [Password] nvarchar(100) NOT NULL,
        [Type] nvarchar(50) NULL,
        [GroupUserName] nvarchar(100) NULL,
        [PhoneNumber] nvarchar(20) NULL,
        [Email] nvarchar(100) NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserID])
    );
END
GO

-- Tạo bảng Members
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Members]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Members] (
        [MemberID] int IDENTITY(1,1) NOT NULL,
        [AccountName] nvarchar(100) NOT NULL,
        [Password] nvarchar(100) NOT NULL,
        [GroupUserName] nvarchar(100) NULL,
        [TimeInAccount] time NULL,
        [CurrentMoney] decimal(18,2) NULL DEFAULT 0,
        [Status] nvarchar(50) NULL DEFAULT 'Active',
        CONSTRAINT [PK_Members] PRIMARY KEY ([MemberID])
    );
END
GO

-- Tạo bảng Clients
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Clients]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Clients] (
        [ClientID] int IDENTITY(1,1) NOT NULL,
        [ClientName] nvarchar(100) NOT NULL,
        [GroupClientName] nvarchar(100) NULL,
        [Status] nvarchar(50) NULL DEFAULT 'OFFLINE',
        [Note] nvarchar(500) NULL,
        [LastStartTime] datetime2 NULL,
        [LastEndTime] datetime2 NULL,
        [TotalPlayTime] decimal(18,2) NULL DEFAULT 0,
        [CurrentSessionTime] decimal(18,2) NULL DEFAULT 0,
        [CurrentUserName] nvarchar(100) NULL,
        CONSTRAINT [PK_Clients] PRIMARY KEY ([ClientID])
    );
END
GO

-- Tạo bảng HourPrices
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HourPrices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[HourPrices] (
        [HourPriceID] int IDENTITY(1,1) NOT NULL,
        [CustomerType] nvarchar(100) NOT NULL,
        [MinTotalSpent] decimal(18,2) NULL DEFAULT 0,
        [MinPlayHours] int NULL DEFAULT 0,
        [PricePerHour] decimal(18,2) NOT NULL,
        [Description] nvarchar(500) NULL,
        [IsActive] bit NOT NULL DEFAULT 1,
        [CreatedDate] datetime2 NOT NULL DEFAULT GETDATE(),
        [UpdatedDate] datetime2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_HourPrices] PRIMARY KEY ([HourPriceID])
    );
END
GO

-- Tạo bảng Foods
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Foods]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Foods] (
        [FoodID] int IDENTITY(1,1) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [CategoryName] nvarchar(100) NULL, 
        [PriceUnit] decimal(18,2) NOT NULL,
        [UnitLot] nvarchar(50) NULL,
        [InventoryNumber] int NULL DEFAULT 0,
        CONSTRAINT [PK_Foods] PRIMARY KEY ([FoodID])
    );
END
GO

-- Tạo bảng Drinks
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Drinks]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Drinks] (
        [DrinkID] int IDENTITY(1,1) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [CategoryName] nvarchar(100) NULL,
        [PriceUnit] decimal(18,2) NOT NULL,
        [UnitLot] nvarchar(50) NULL,
        [InventoryNumber] int NULL DEFAULT 0,
        CONSTRAINT [PK_Drinks] PRIMARY KEY ([DrinkID])
    );
END
GO

-- Tạo bảng Cards
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cards]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cards] (
        [CardID] int IDENTITY(1,1) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [CategoryName] nvarchar(100) NULL,
        [PriceUnit] decimal(18,2) NOT NULL,
        [UnitLot] nvarchar(50) NULL,
        [InventoryNumber] int NULL DEFAULT 0,
        CONSTRAINT [PK_Cards] PRIMARY KEY ([CardID])
    );
END
GO

-- Tạo bảng GameSessions
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GameSessions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[GameSessions] (
        [SessionID] int IDENTITY(1,1) NOT NULL,
        [ClientID] int NOT NULL,
        [ClientName] nvarchar(100) NOT NULL,
        [UserName] nvarchar(100) NULL,
        [StartTime] datetime2 NOT NULL,
        [EndTime] datetime2 NULL,
        [Status] nvarchar(50) NOT NULL DEFAULT 'ACTIVE',
        [TotalAmount] decimal(18,2) NULL DEFAULT 0,
        [HourlyRate] decimal(18,2) NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_GameSessions] PRIMARY KEY ([SessionID])
    );
END
GO

-- Tạo bảng Bills
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Bills]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Bills] (
        [BillID] int IDENTITY(1,1) NOT NULL,
        [UserName] nvarchar(100) NOT NULL,
        [FoundedDate] datetime2 NOT NULL DEFAULT GETDATE(),
        [PriceTotal] decimal(18,2) NOT NULL DEFAULT 0,
        [ClientID] int NULL,
        [Status] nvarchar(50) NOT NULL DEFAULT 'Pending',
        [StartTime] datetime2 NULL,
        [EndTime] datetime2 NULL,
        [PlayTimeHours] decimal(18,2) NULL DEFAULT 0,
        [HourlyRate] decimal(18,2) NULL DEFAULT 0,
        [ServiceTotal] decimal(18,2) NULL DEFAULT 0,
        [PaymentMethod] nvarchar(50) NULL DEFAULT 'Cash',
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_Bills] PRIMARY KEY ([BillID])
    );
END
GO

-- Tạo bảng BillDetails
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BillDetails]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[BillDetails] (
        [BillDetailID] int IDENTITY(1,1) NOT NULL,
        [BillID] int NOT NULL,
        [ProductType] nvarchar(50) NOT NULL,
        [ProductID] int NOT NULL,
        [Quantity] int NOT NULL DEFAULT 1,
        [UnitPrice] decimal(18,2) NOT NULL,
        [TotalPrice] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_BillDetails] PRIMARY KEY ([BillDetailID])
    );
END
GO

-- Tạo bảng CustomerLevels
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CustomerLevels]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CustomerLevels] (
        [CustomerLevelID] int IDENTITY(1,1) NOT NULL,
        [LevelName] nvarchar(100) NOT NULL,
        [MinSpent] decimal(18,2) NOT NULL DEFAULT 0,
        [DiscountPercent] decimal(5,2) NOT NULL DEFAULT 0,
        [Description] nvarchar(500) NULL,
        [IsActive] bit NOT NULL DEFAULT 1,
        CONSTRAINT [PK_CustomerLevels] PRIMARY KEY ([CustomerLevelID])
    );
END
GO

-- Thêm dữ liệu mẫu

-- Thêm Categories
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Thức ăn nhanh')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Thức ăn nhanh', 'Phần');
END
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Nước uống')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Nước uống', 'Chai/Lon');
END
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Thẻ game')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Thẻ game', 'Thẻ');
END

-- Thêm GroupUsers
IF NOT EXISTS (SELECT * FROM GroupUsers WHERE GroupUserName = 'Administrator')
BEGIN
    INSERT INTO GroupUsers (GroupUserName, TypeName) VALUES ('Administrator', 'Quản trị viên');
END
IF NOT EXISTS (SELECT * FROM GroupUsers WHERE GroupUserName = 'Manager')
BEGIN
    INSERT INTO GroupUsers (GroupUserName, TypeName) VALUES ('Manager', 'Quản lý');
END
IF NOT EXISTS (SELECT * FROM GroupUsers WHERE GroupUserName = 'Staff')
BEGIN
    INSERT INTO GroupUsers (GroupUserName, TypeName) VALUES ('Staff', 'Nhân viên');
END

-- Thêm GroupClients
IF NOT EXISTS (SELECT * FROM GroupClients WHERE GroupClientName = 'VIP')
BEGIN
    INSERT INTO GroupClients (GroupClientName, Description) VALUES ('VIP', 'Máy tính cao cấp');
END
IF NOT EXISTS (SELECT * FROM GroupClients WHERE GroupClientName = 'Standard')
BEGIN
    INSERT INTO GroupClients (GroupClientName, Description) VALUES ('Standard', 'Máy tính tiêu chuẩn');
END
IF NOT EXISTS (SELECT * FROM GroupClients WHERE GroupClientName = 'Economy')
BEGIN
    INSERT INTO GroupClients (GroupClientName, Description) VALUES ('Economy', 'Máy tính giá rẻ');
END

-- Thêm Users
IF NOT EXISTS (SELECT * FROM Users WHERE UserName = 'admin')
BEGIN
    INSERT INTO Users (UserName, Password, Type, GroupUserName, PhoneNumber, Email) 
    VALUES ('admin', '123456', 'Administrator', 'Administrator', '0123456789', 'admin@netroom.com');
END

-- Thêm HourPrices
IF NOT EXISTS (SELECT * FROM HourPrices WHERE CustomerType = 'Standard')
BEGIN
    INSERT INTO HourPrices (CustomerType, MinTotalSpent, MinPlayHours, PricePerHour, Description, IsActive) 
    VALUES ('Standard', 0, 0, 10000, 'Giá giờ tiêu chuẩn', 1);
END
IF NOT EXISTS (SELECT * FROM HourPrices WHERE CustomerType = 'VIP')
BEGIN
    INSERT INTO HourPrices (CustomerType, MinTotalSpent, MinPlayHours, PricePerHour, Description, IsActive) 
    VALUES ('VIP', 50000, 2, 15000, 'Giá giờ VIP', 1);
END

-- Thêm Foods
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Mì tôm')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Mì tôm', 'Thức ăn nhanh', 15000, 'Gói', 100);
END
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Bánh mì')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Bánh mì', 'Thức ăn nhanh', 20000, 'Cái', 50);
END

-- Thêm Drinks
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Coca Cola')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Coca Cola', 'Nước uống', 15000, 'Lon', 200);
END
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Nước lọc')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Nước lọc', 'Nước uống', 10000, 'Chai', 150);
END

-- Thêm Cards
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ Steam')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ Steam', 'Thẻ game', 100000, 'Thẻ', 50);
END
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ Garena')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ Garena', 'Thẻ game', 50000, 'Thẻ', 100);
END

-- Thêm CustomerLevels
IF NOT EXISTS (SELECT * FROM CustomerLevels WHERE LevelName = 'Khách mới')
BEGIN
    INSERT INTO CustomerLevels (LevelName, MinSpent, DiscountPercent, Description, IsActive) 
    VALUES ('Khách mới', 0, 0, 'Khách hàng mới chưa có giảm giá', 1);
END
IF NOT EXISTS (SELECT * FROM CustomerLevels WHERE LevelName = 'Khách thân thiết')
BEGIN
    INSERT INTO CustomerLevels (LevelName, MinSpent, DiscountPercent, Description, IsActive) 
    VALUES ('Khách thân thiết', 100000, 5, 'Khách hàng đã tiêu trên 100k - giảm 5%', 1);
END
IF NOT EXISTS (SELECT * FROM CustomerLevels WHERE LevelName = 'Khách VIP')
BEGIN
    INSERT INTO CustomerLevels (LevelName, MinSpent, DiscountPercent, Description, IsActive) 
    VALUES ('Khách VIP', 500000, 10, 'Khách hàng đã tiêu trên 500k - giảm 10%', 1);
END
IF NOT EXISTS (SELECT * FROM CustomerLevels WHERE LevelName = 'Khách VIP+')
BEGIN
    INSERT INTO CustomerLevels (LevelName, MinSpent, DiscountPercent, Description, IsActive) 
    VALUES ('Khách VIP+', 1000000, 15, 'Khách hàng đã tiêu trên 1 triệu - giảm 15%', 1);
END

-- Thêm Clients
IF NOT EXISTS (SELECT * FROM Clients WHERE ClientName = 'PC001')
BEGIN
    INSERT INTO Clients (ClientName, GroupClientName, Status, Note) 
    VALUES ('PC001', 'VIP', 'OFFLINE', 'Máy tính VIP số 1');
END
IF NOT EXISTS (SELECT * FROM Clients WHERE ClientName = 'PC002')
BEGIN
    INSERT INTO Clients (ClientName, GroupClientName, Status, Note) 
    VALUES ('PC002', 'Standard', 'OFFLINE', 'Máy tính tiêu chuẩn số 2');
END
IF NOT EXISTS (SELECT * FROM Clients WHERE ClientName = 'PC003')
BEGIN
    INSERT INTO Clients (ClientName, GroupClientName, Status, Note) 
    VALUES ('PC003', 'Economy', 'OFFLINE', 'Máy tính giá rẻ số 3');
END

-- Tạo Foreign Keys
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Bills_Clients')
BEGIN
    ALTER TABLE [dbo].[Bills] ADD CONSTRAINT [FK_Bills_Clients] 
    FOREIGN KEY ([ClientID]) REFERENCES [dbo].[Clients] ([ClientID]);
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_BillDetails_Bills')
BEGIN
    ALTER TABLE [dbo].[BillDetails] ADD CONSTRAINT [FK_BillDetails_Bills] 
    FOREIGN KEY ([BillID]) REFERENCES [dbo].[Bills] ([BillID]);
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_GameSessions_Clients')
BEGIN
    ALTER TABLE [dbo].[GameSessions] ADD CONSTRAINT [FK_GameSessions_Clients] 
    FOREIGN KEY ([ClientID]) REFERENCES [dbo].[Clients] ([ClientID]);
END

-- Tạo Indexes để tối ưu hiệu suất
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bills_FoundedDate')
BEGIN
    CREATE INDEX [IX_Bills_FoundedDate] ON [dbo].[Bills] ([FoundedDate]);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GameSessions_ClientID')
BEGIN
    CREATE INDEX [IX_GameSessions_ClientID] ON [dbo].[GameSessions] ([ClientID]);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GameSessions_StartTime')
BEGIN
    CREATE INDEX [IX_GameSessions_StartTime] ON [dbo].[GameSessions] ([StartTime]);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Clients_Status')
BEGIN
    CREATE INDEX [IX_Clients_Status] ON [dbo].[Clients] ([Status]);
END

-- Thêm dữ liệu mẫu cho Categories
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Đồ ăn')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Đồ ăn', 'Món');
END
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Nước uống')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Nước uống', 'Lon/Chai');
END
IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = 'Thẻ game')
BEGIN
    INSERT INTO Categories (CategoryName, UnitLot) VALUES ('Thẻ game', 'Thẻ');
END

-- Thêm dữ liệu mẫu cho Foods
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Mì tôm')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Mì tôm', 'Đồ ăn', 15000, 'Gói', 50);
END
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Bánh mì')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Bánh mì', 'Đồ ăn', 20000, 'Cái', 30);
END
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Xúc xích')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Xúc xích', 'Đồ ăn', 25000, 'Cái', 25);
END
IF NOT EXISTS (SELECT * FROM Foods WHERE Name = 'Khoai tây chiên')
BEGIN
    INSERT INTO Foods (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Khoai tây chiên', 'Đồ ăn', 30000, 'Phần', 20);
END

-- Thêm dữ liệu mẫu cho Drinks
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Coca Cola')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Coca Cola', 'Nước uống', 15000, 'Lon', 100);
END
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Pepsi')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Pepsi', 'Nước uống', 15000, 'Lon', 80);
END
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Nước suối')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Nước suối', 'Nước uống', 10000, 'Chai', 120);
END
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Trà sữa')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Trà sữa', 'Nước uống', 25000, 'Ly', 15);
END
IF NOT EXISTS (SELECT * FROM Drinks WHERE Name = 'Cà phê')
BEGIN
    INSERT INTO Drinks (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Cà phê', 'Nước uống', 20000, 'Ly', 20);
END

-- Thêm dữ liệu mẫu cho Cards
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ VTC 50k')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ VTC 50k', 'Thẻ game', 50000, 'Thẻ', 50);
END
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ VTC 100k')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ VTC 100k', 'Thẻ game', 100000, 'Thẻ', 30);
END
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ Garena 50k')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ Garena 50k', 'Thẻ game', 50000, 'Thẻ', 40);
END
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ Garena 100k')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ Garena 100k', 'Thẻ game', 100000, 'Thẻ', 25);
END
IF NOT EXISTS (SELECT * FROM Cards WHERE Name = 'Thẻ Steam 20$')
BEGIN
    INSERT INTO Cards (Name, CategoryName, PriceUnit, UnitLot, InventoryNumber) 
    VALUES ('Thẻ Steam 20$', 'Thẻ game', 500000, 'Thẻ', 15);
END

-- Thêm dữ liệu mẫu cho HourPrices
IF NOT EXISTS (SELECT * FROM HourPrices WHERE CustomerType = 'Giờ thường')
BEGIN
    INSERT INTO HourPrices (CustomerType, MinTotalSpent, MinPlayHours, PricePerHour, Description, IsActive, CreatedDate, UpdatedDate) 
    VALUES ('Giờ thường', 0, 0, 10000, 'Giá giờ chơi thông thường', 1, GETDATE(), GETDATE());
END
IF NOT EXISTS (SELECT * FROM HourPrices WHERE CustomerType = 'Giờ cao điểm')
BEGIN
    INSERT INTO HourPrices (CustomerType, MinTotalSpent, MinPlayHours, PricePerHour, Description, IsActive, CreatedDate, UpdatedDate) 
    VALUES ('Giờ cao điểm', 0, 0, 15000, 'Giá giờ chơi cao điểm (18h-22h)', 1, GETDATE(), GETDATE());
END
IF NOT EXISTS (SELECT * FROM HourPrices WHERE CustomerType = 'Giờ khuyến mãi')
BEGIN
    INSERT INTO HourPrices (CustomerType, MinTotalSpent, MinPlayHours, PricePerHour, Description, IsActive, CreatedDate, UpdatedDate) 
    VALUES ('Giờ khuyến mãi', 0, 0, 8000, 'Giá giờ chơi khuyến mãi (22h-6h)', 1, GETDATE(), GETDATE());
END

PRINT 'Database schema và dữ liệu mẫu đã được tạo thành công!';
PRINT 'Bạn có thể chạy ứng dụng QuanLyPhongNet ngay bây giờ.';
GO
