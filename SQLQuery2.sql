
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 12/16/2026 15:24:15
-- Generated from EDMX file: C:\Users\zeyne\source\repos\RestaurantWeb\RestaurantWeb\Models\RestaurantModel.edmx
-- --------------------------------------------------

-- --------------------------------------------------
-- KORUMA: Bu script tablolari silip bastan olusturur (tum veri gider).
-- Veritabaninda tablolar zaten varsa hicbir sey calistirilmaz.
-- Sadece BOS bir veritabanini sifirdan kurmak icin kullanin.
-- --------------------------------------------------
IF OBJECT_ID(N'[dbo].[Products]', 'U') IS NOT NULL
   OR OBJECT_ID(N'[dbo].[RestaurantTables]', 'U') IS NOT NULL
   OR OBJECT_ID(N'[dbo].[Customers]', 'U') IS NOT NULL
BEGIN
    RAISERROR(N'Tablolar zaten var: veri silinmesin diye script durduruldu. Hicbir sey degismedi.', 16, 1);
    SET NOEXEC ON;
END
GO

SET QUOTED_IDENTIFIER OFF;
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_CustomerOrder]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [FK_CustomerOrder];
GO
IF OBJECT_ID(N'[dbo].[FK_ProductOrder]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [FK_ProductOrder];
GO
IF OBJECT_ID(N'[dbo].[FK_CustomerReservation]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Reservations] DROP CONSTRAINT [FK_CustomerReservation];
GO
IF OBJECT_ID(N'[dbo].[FK_RestaurantTableReservation]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Reservations] DROP CONSTRAINT [FK_RestaurantTableReservation];
GO

-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[Admins]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Admins];
GO
IF OBJECT_ID(N'[dbo].[Customers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Customers];
GO
IF OBJECT_ID(N'[dbo].[Products]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Products];
GO
IF OBJECT_ID(N'[dbo].[Orders]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Orders];
GO
IF OBJECT_ID(N'[dbo].[RestaurantTables]', 'U') IS NOT NULL
    DROP TABLE [dbo].[RestaurantTables];
GO
IF OBJECT_ID(N'[dbo].[Reservations]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Reservations];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Admins'
CREATE TABLE [dbo].[Admins] (
    [AdminID] int IDENTITY(1,1) NOT NULL,
    [Username] nvarchar(40)  NOT NULL,
    [Password] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'Customers'
CREATE TABLE [dbo].[Customers] (
    [CustomerID] int IDENTITY(1,1) NOT NULL,
    [CustomerName] nvarchar(60)  NOT NULL,
    [City] nvarchar(60)  NULL,
    [Phone] nvarchar(15)  NULL,
    [Email] nvarchar(120)  NOT NULL,
    [PasswordHash] nvarchar(255)  NOT NULL
);
GO

-- Creating table 'Products'
CREATE TABLE [dbo].[Products] (
    [ProductID] int IDENTITY(1,1) NOT NULL,
    [ProductName] nvarchar(80)  NOT NULL,
    [Price] decimal(10,2)  NOT NULL,
    [ImagePath] nvarchar(260)  NULL,
    [Category] nvarchar(60)  NULL,
    [Description] nvarchar(500)  NULL,
    [Ingredients] nvarchar(300)  NULL,
    [WeightGrams] int  NULL,
    [StockQuantity] int  NOT NULL,
    [IsAvailable] bit  NOT NULL
);
GO

-- Creating table 'Orders'
CREATE TABLE [dbo].[Orders] (
    [OrderID] int IDENTITY(1,1) NOT NULL,
    [Quantity] int  NOT NULL,
    [Address] nvarchar(150)  NULL,
    [IsGift] bit  NOT NULL,
    [Status] nvarchar(20)  NOT NULL,
    [CustomerID] int  NOT NULL,
    [ProductID] int  NOT NULL
);
GO

-- Creating table 'RestaurantTables'
CREATE TABLE [dbo].[RestaurantTables] (
    [TableID] int IDENTITY(1,1) NOT NULL,
    [TableNumber] nvarchar(20)  NOT NULL,
    [Capacity] int  NOT NULL,
    [Location] nvarchar(50)  NULL,
    [IsAvailable] bit  NOT NULL
);
GO

-- Creating table 'Reservations'
CREATE TABLE [dbo].[Reservations] (
    [ReservationID] int IDENTITY(1,1) NOT NULL,
    [ReservationDate] datetime  NOT NULL,
    [TimeSlot] nvarchar(20)  NOT NULL,
    [GuestCount] int  NOT NULL,
    [Notes] nvarchar(250)  NULL,
    [Status] nvarchar(20)  NOT NULL,
    [CustomerID] int  NOT NULL,
    [TableID] int  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [AdminID] in table 'Admins'
ALTER TABLE [dbo].[Admins]
ADD CONSTRAINT [PK_Admins]
    PRIMARY KEY CLUSTERED ([AdminID] ASC);
GO

-- Creating primary key on [CustomerID] in table 'Customers'
ALTER TABLE [dbo].[Customers]
ADD CONSTRAINT [PK_Customers]
    PRIMARY KEY CLUSTERED ([CustomerID] ASC);
GO

-- Creating primary key on [ProductID] in table 'Products'
ALTER TABLE [dbo].[Products]
ADD CONSTRAINT [PK_Products]
    PRIMARY KEY CLUSTERED ([ProductID] ASC);
GO

-- Creating primary key on [OrderID] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [PK_Orders]
    PRIMARY KEY CLUSTERED ([OrderID] ASC);
GO

-- Creating primary key on [TableID] in table 'RestaurantTables'
ALTER TABLE [dbo].[RestaurantTables]
ADD CONSTRAINT [PK_RestaurantTables]
    PRIMARY KEY CLUSTERED ([TableID] ASC);
GO

-- Creating primary key on [ReservationID] in table 'Reservations'
ALTER TABLE [dbo].[Reservations]
ADD CONSTRAINT [PK_Reservations]
    PRIMARY KEY CLUSTERED ([ReservationID] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [CustomerID] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [FK_CustomerOrder]
    FOREIGN KEY ([CustomerID])
    REFERENCES [dbo].[Customers]
        ([CustomerID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_CustomerOrder'
CREATE INDEX [IX_FK_CustomerOrder]
ON [dbo].[Orders]
    ([CustomerID]);
GO

-- Creating foreign key on [ProductID] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [FK_ProductOrder]
    FOREIGN KEY ([ProductID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_ProductOrder'
CREATE INDEX [IX_FK_ProductOrder]
ON [dbo].[Orders]
    ([ProductID]);
GO

-- Creating foreign key on [CustomerID] in table 'Reservations'
ALTER TABLE [dbo].[Reservations]
ADD CONSTRAINT [FK_CustomerReservation]
    FOREIGN KEY ([CustomerID])
    REFERENCES [dbo].[Customers]
        ([CustomerID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_CustomerReservation'
CREATE INDEX [IX_FK_CustomerReservation]
ON [dbo].[Reservations]
    ([CustomerID]);
GO

-- Creating foreign key on [TableID] in table 'Reservations'
ALTER TABLE [dbo].[Reservations]
ADD CONSTRAINT [FK_RestaurantTableReservation]
    FOREIGN KEY ([TableID])
    REFERENCES [dbo].[RestaurantTables]
        ([TableID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_RestaurantTableReservation'
CREATE INDEX [IX_FK_RestaurantTableReservation]
ON [dbo].[Reservations]
    ([TableID]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------
SET NOEXEC OFF;
GO
