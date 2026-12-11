USE [master];

GO

IF DB_ID(N'2311558779') IS NULL

    EXEC(N'CREATE DATABASE [2311558779]');

GO

USE [2311558779];

GO

SET XACT_ABORT ON;

DECLARE @ExistingTables int = (

    SELECT COUNT(*)

    FROM sys.tables

    WHERE schema_id = SCHEMA_ID(N'dbo')

      AND name IN (N'Drinks', N'Toppings', N'Customers', N'Orders', N'OrderLines')

);

IF @ExistingTables NOT IN (0, 5)

    THROW 50001, N'Bộ bảng Rót Trà chưa đầy đủ. Hãy kiểm tra database trước khi chạy lại.', 1;

IF @ExistingTables = 0

BEGIN

    BEGIN TRANSACTION;

    CREATE TABLE dbo.Drinks (

        Id int IDENTITY PRIMARY KEY, Name nvarchar(120) NOT NULL, [Group] nvarchar(16) NOT NULL,

        Price int NOT NULL CHECK (Price > 0), Description nvarchar(400) NOT NULL,

        Image nvarchar(120) NOT NULL, Alt nvarchar(160) NOT NULL,

        Position nvarchar(16) NOT NULL, Extra bit NOT NULL

    );

    CREATE TABLE dbo.Toppings (

        Id int IDENTITY PRIMARY KEY, Code nvarchar(40) NOT NULL UNIQUE, Name nvarchar(100) NOT NULL,

        Price int NOT NULL CHECK (Price > 0)

    );

    CREATE TABLE dbo.Customers (

        Id int IDENTITY PRIMARY KEY, Email nvarchar(160) NOT NULL UNIQUE,

        Salt varbinary(16) NOT NULL, PasswordHash varbinary(32) NOT NULL

    );

    CREATE TABLE dbo.Orders (

        Id int IDENTITY PRIMARY KEY, CustomerId int NOT NULL REFERENCES dbo.Customers(Id),

        RequestKey uniqueidentifier NOT NULL, CreatedUtc datetime2 NOT NULL, Total int NOT NULL CHECK (Total > 0),

        UNIQUE (CustomerId, RequestKey)

    );

    CREATE TABLE dbo.OrderLines (

        Id int IDENTITY PRIMARY KEY, OrderId int NOT NULL REFERENCES dbo.Orders(Id),

        DrinkId int NOT NULL REFERENCES dbo.Drinks(Id), Name nvarchar(120) NOT NULL,

        UnitPrice int NOT NULL CHECK (UnitPrice > 0), Quantity int NOT NULL CHECK (Quantity BETWEEN 1 AND 20),

        ToppingsJson nvarchar(1200) NOT NULL

    );

    INSERT dbo.Drinks (Name,[Group],Price,Description,Image,Alt,Position,Extra) VALUES
    (N'Ô long sữa trân châu', N'milk', 49000, N'Ô long hương rang, sữa dịu, đi cùng trân châu đen.', N'oolong.jpg', N'Ảnh minh họa Ô long sữa trân châu', N'50% 50%', 0),
    (N'Matcha sữa tươi', N'matcha', 55000, N'Matcha có vị đắng nhẹ, cân bằng với sữa tươi và đá.', N'matcha.jpg', N'Ảnh minh họa Matcha sữa tươi', N'50% 50%', 0),
    (N'Trà chanh vàng', N'fruit', 39000, N'Trà nhài mát, vị chua thanh từ chanh vàng.', N'chanh.jpg', N'Ảnh minh họa Trà chanh vàng', N'50% 50%', 0),
    (N'Hồng trà sữa', N'milk', 43000, N'Hồng trà thơm, hậu ngọt nhẹ và vị sữa tròn.', N'hong-tra.jpg', N'Ảnh minh họa Hồng trà sữa', N'50% 50%', 0),
    (N'Matcha dâu', N'matcha', 59000, N'Matcha đậm và sữa tươi xếp lớp với mứt dâu.', N'matcha-dau.jpg', N'Ảnh minh họa Matcha dâu', N'50% 50%', 0),
    (N'Trà dâu sữa', N'milk', 52000, N'Trà nền nhẹ với sữa và vị dâu chua ngọt.', N'dau.jpg', N'Ảnh minh họa Trà dâu sữa', N'50% 50%', 0),
    (N'Hồng trà sữa nướng', N'milk', 47000, N'Hồng trà pha sữa, thêm đường nâu nấu đến màu hổ phách.', N'sua.jpg', N'Ảnh minh họa Hồng trà sữa nướng', N'50% 50%', 0),
    (N'Trà chanh bạc hà', N'fruit', 42000, N'Trà chanh vị sáng, thêm lá bạc hà và đá.', N'chanh-bac-ha.jpg', N'Ảnh minh họa Trà chanh bạc hà', N'50% 50%', 0),
    (N'Matcha kem sữa', N'matcha', 57000, N'Matcha lạnh, điểm một lớp kem sữa béo nhẹ.', N'matcha-sua.jpg', N'Ảnh minh họa Matcha kem sữa', N'50% 50%', 0);

    INSERT dbo.Toppings (Code,Name,Price) VALUES
    (N'tran-chau-den', N'Trân châu đen', 8000),
    (N'thach-tra', N'Thạch trà', 7000),
    (N'kem-sua', N'Kem sữa', 10000),
    (N'thach-dua', N'Thạch dừa', 7000),
    (N'pudding', N'Pudding trứng', 9000),
    (N'tran-chau-trang', N'Trân châu trắng', 8000);

    COMMIT TRANSACTION;

END;

