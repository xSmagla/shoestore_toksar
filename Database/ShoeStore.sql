-- ЛР 1. Только для нового экземпляра или пустого учебного окружения.
-- Не запускайте поверх рабочей базы. Впишите каталог Images перед первым запуском.
USE master;
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Images nvarchar(900) = N'';
IF LEN(@Images)<3 OR SUBSTRING(@Images,2,2)<>N':\' THROW 50001,N'Укажите полный путь к Images.',1;
IF RIGHT(@Images,1)<>N'\' SET @Images+=N'\';
IF DB_ID(N'ShoeStore_Toxar') IS NOT NULL THROW 50002,N'База уже существует. Изменения отменены.',1;
EXEC(N'CREATE DATABASE [ShoeStore_Toxar]');
EXEC [ShoeStore_Toxar].sys.sp_executesql N'
BEGIN TRANSACTION;
CREATE TABLE dbo.Roles(RoleID int IDENTITY PRIMARY KEY, RoleName nvarchar(50) NOT NULL UNIQUE);
CREATE TABLE dbo.Categories(CategoryID int IDENTITY PRIMARY KEY, CategoryName nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE dbo.Suppliers(SupplierID int IDENTITY PRIMARY KEY, SupplierName nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE dbo.Manufacturers(ManufacturerID int IDENTITY PRIMARY KEY, ManufacturerName nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE dbo.OrderStatuses(StatusID int IDENTITY PRIMARY KEY, StatusName nvarchar(50) NOT NULL UNIQUE);
CREATE TABLE dbo.PickupPoints(PointID int IDENTITY PRIMARY KEY, Address nvarchar(255) NOT NULL);
CREATE TABLE dbo.Users(
 UserID int IDENTITY PRIMARY KEY,
 RoleID int NOT NULL REFERENCES dbo.Roles(RoleID),
 FullName nvarchar(150) NOT NULL, Login nvarchar(100) NOT NULL UNIQUE, Password nvarchar(50) NOT NULL);
CREATE TABLE dbo.Products(
 SKU nvarchar(20) PRIMARY KEY, ProductName nvarchar(150) NOT NULL,
 Unit nvarchar(20) NOT NULL, Price decimal(10,2) NOT NULL,
 CategoryID int NOT NULL REFERENCES dbo.Categories(CategoryID),
 SupplierID int NOT NULL REFERENCES dbo.Suppliers(SupplierID),
 ManufacturerID int NOT NULL REFERENCES dbo.Manufacturers(ManufacturerID),
 Discount int NULL DEFAULT 0, StockQty int NOT NULL, Description nvarchar(max) NULL, Photo nvarchar(1024) NULL);
CREATE TABLE dbo.Orders(
 OrderID int PRIMARY KEY, ClientID int NOT NULL REFERENCES dbo.Users(UserID),
 PointID int NOT NULL REFERENCES dbo.PickupPoints(PointID),
 StatusID int NOT NULL REFERENCES dbo.OrderStatuses(StatusID),
 OrderDate date NOT NULL, DeliveryDate date NOT NULL, PickupCode int NOT NULL);
CREATE TABLE dbo.OrderDetails(
 OrderID int NOT NULL REFERENCES dbo.Orders(OrderID),
 SKU nvarchar(20) NOT NULL REFERENCES dbo.Products(SKU),
 Quantity int NOT NULL, PRIMARY KEY(OrderID, SKU));
COMMIT;';

EXEC [ShoeStore_Toxar].sys.sp_executesql N'BEGIN TRANSACTION;
SET IDENTITY_INSERT dbo.Roles ON;
INSERT dbo.Roles (RoleID,RoleName) VALUES (3,N''Авторизированный клиент'');
INSERT dbo.Roles (RoleID,RoleName) VALUES (1,N''Администратор'');
INSERT dbo.Roles (RoleID,RoleName) VALUES (2,N''Менеджер'');
SET IDENTITY_INSERT dbo.Roles OFF;
SET IDENTITY_INSERT dbo.Categories ON;
INSERT dbo.Categories (CategoryID,CategoryName) VALUES (1,N''Женская обувь'');
INSERT dbo.Categories (CategoryID,CategoryName) VALUES (2,N''Мужская обувь'');
SET IDENTITY_INSERT dbo.Categories OFF;
SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT dbo.Suppliers (SupplierID,SupplierName) VALUES (1,N''Kari'');
INSERT dbo.Suppliers (SupplierID,SupplierName) VALUES (2,N''Обувь для вас'');
SET IDENTITY_INSERT dbo.Suppliers OFF;
SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (5,N''Alessio Nesca'');
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (6,N''CROSBY'');
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (1,N''Kari'');
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (2,N''Marco Tozzi'');
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (4,N''Rieker'');
INSERT dbo.Manufacturers (ManufacturerID,ManufacturerName) VALUES (3,N''Рос'');
SET IDENTITY_INSERT dbo.Manufacturers OFF;
SET IDENTITY_INSERT dbo.OrderStatuses ON;
INSERT dbo.OrderStatuses (StatusID,StatusName) VALUES (1,N''Завершен'');
INSERT dbo.OrderStatuses (StatusID,StatusName) VALUES (2,N''Новый'');
SET IDENTITY_INSERT dbo.OrderStatuses OFF;
SET IDENTITY_INSERT dbo.PickupPoints ON;
INSERT dbo.PickupPoints (PointID,Address) VALUES (1,N''420151, г. Лесной, ул. Вишневая, 32'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (2,N''125061, г. Лесной, ул. Подгорная, 8'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (3,N''630370, г. Лесной, ул. Шоссейная, 24'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (4,N''400562, г. Лесной, ул. Зеленая, 32'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (5,N''614510, г. Лесной, ул. Маяковского, 47'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (6,N''410542, г. Лесной, ул. Светлая, 46'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (7,N''620839, г. Лесной, ул. Цветочная, 8'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (8,N''443890, г. Лесной, ул. Коммунистическая, 1'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (9,N''603379, г. Лесной, ул. Спортивная, 46'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (10,N''603721, г. Лесной, ул. Гоголя, 41'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (11,N''410172, г. Лесной, ул. Северная, 13'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (12,N''614611, г. Лесной, ул. Молодежная, 50'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (13,N''454311, г.Лесной, ул. Новая, 19'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (14,N''660007, г.Лесной, ул. Октябрьская, 19'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (15,N''603036, г. Лесной, ул. Садовая, 4'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (16,N''394060, г.Лесной, ул. Фрунзе, 43'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (17,N''410661, г. Лесной, ул. Школьная, 50'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (18,N''625590, г. Лесной, ул. Коммунистическая, 20'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (19,N''625683, г. Лесной, ул. 8 Марта'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (20,N''450983, г.Лесной, ул. Комсомольская, 26'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (21,N''394782, г. Лесной, ул. Чехова, 3'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (22,N''603002, г. Лесной, ул. Дзержинского, 28'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (23,N''450558, г. Лесной, ул. Набережная, 30'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (24,N''344288, г. Лесной, ул. Чехова, 1'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (25,N''614164, г.Лесной,  ул. Степная, 30'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (26,N''394242, г. Лесной, ул. Коммунистическая, 43'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (27,N''660540, г. Лесной, ул. Солнечная, 25'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (28,N''125837, г. Лесной, ул. Шоссейная, 40'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (29,N''125703, г. Лесной, ул. Партизанская, 49'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (30,N''625283, г. Лесной, ул. Победы, 46'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (31,N''614753, г. Лесной, ул. Полевая, 35'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (32,N''426030, г. Лесной, ул. Маяковского, 44'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (33,N''450375, г. Лесной ул. Клубная, 44'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (34,N''625560, г. Лесной, ул. Некрасова, 12'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (35,N''630201, г. Лесной, ул. Комсомольская, 17'');
INSERT dbo.PickupPoints (PointID,Address) VALUES (36,N''190949, г. Лесной, ул. Мичурина, 26'');
SET IDENTITY_INSERT dbo.PickupPoints OFF;
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''B320R5'',N''Туфли'',N''шт.'',4300.00,1,1,4,2,6,N''Туфли Rieker женские демисезонные, размер 41, цвет коричневый'',@Images+N''9.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''B431R5'',N''Ботинки'',N''шт.'',2700.00,2,2,4,2,5,N''Мужские кожаные ботинки/мужские ботинки'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''C436G5'',N''Ботинки'',N''шт.'',10200.00,1,1,5,15,9,N''Ботинки женские, ARGO, размер 40'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''D268G5'',N''Туфли'',N''шт.'',4399.00,1,2,4,3,12,N''Туфли Rieker женские демисезонные, размер 36, цвет коричневый'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''D329H3'',N''Полуботинки'',N''шт.'',1890.00,1,2,5,4,4,N''Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый'',@Images+N''8.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''D364R4'',N''Туфли'',N''шт.'',12400.00,1,1,1,16,5,N''Туфли Luiza Belly женские Kate-lazo черные из натуральной замши'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''D572U8'',N''Кроссовки'',N''шт.'',4100.00,2,2,3,3,6,N''129615-4 Кроссовки мужские'',@Images+N''6.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''E482R4'',N''Полуботинки'',N''шт.'',1800.00,1,1,1,2,14,N''Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''F427R5'',N''Ботинки'',N''шт.'',11800.00,1,2,4,15,11,N''Ботинки на молнии с декоративной пряжкой FRAU'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''F572H7'',N''Туфли'',N''шт.'',2700.00,1,1,2,2,14,N''Туфли Marco Tozzi женские летние, размер 39, цвет черный'',@Images+N''7.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''F635R4'',N''Ботинки'',N''шт.'',3244.00,1,2,2,2,13,N''Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый'',@Images+N''2.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''G432E4'',N''Туфли'',N''шт.'',2800.00,1,1,1,3,15,N''Туфли kari женские TR-YR-413017, размер 37, цвет: черный'',@Images+N''10.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''G531F4'',N''Ботинки'',N''шт.'',6600.00,1,1,1,12,9,N''Ботинки женские зимние ROMER арт. 893167-01 Черный'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''G783F5'',N''Ботинки'',N''шт.'',5900.00,2,1,3,2,8,N''Мужские ботинки Рос-Обувь кожаные с натуральным мехом'',@Images+N''4.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''H535R5'',N''Ботинки'',N''шт.'',2300.00,1,2,4,2,7,N''Женские Ботинки демисезонные'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''H782T5'',N''Туфли'',N''шт.'',4499.00,2,1,1,4,5,N''Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный'',@Images+N''3.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''J384T6'',N''Ботинки'',N''шт.'',3800.00,2,2,4,2,16,N''B3430/14 Полуботинки мужские Rieker'',@Images+N''5.jpg'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''J542F5'',N''Тапочки'',N''шт.'',500.00,2,1,1,13,0,N''Тапочки мужские Арт.70701-55-67син р.41'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''K345R4'',N''Полуботинки'',N''шт.'',2100.00,2,2,6,2,3,N''407700/01-02 Полуботинки мужские CROSBY'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''K358H6'',N''Тапочки'',N''шт.'',599.00,2,1,4,20,2,N''Тапочки мужские син р.41'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''L754R4'',N''Полуботинки'',N''шт.'',1700.00,1,1,1,2,7,N''Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''M542T5'',N''Кроссовки'',N''шт.'',2800.00,2,2,4,18,3,N''Кроссовки мужские TOFA'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''N457T5'',N''Полуботинки'',N''шт.'',4600.00,1,1,6,3,13,N''Полуботинки Ботинки черные зимние, мех'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''O754F4'',N''Туфли'',N''шт.'',5400.00,1,2,4,4,18,N''Туфли женские демисезонные Rieker артикул 55073-68/37'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''P764G4'',N''Туфли'',N''шт.'',6800.00,1,1,6,15,15,N''Туфли женские, ARGO, размер 38'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''S213E3'',N''Полуботинки'',N''шт.'',2156.00,2,2,6,3,6,N''407700/01-01 Полуботинки мужские CROSBY'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''S326R5'',N''Тапочки'',N''шт.'',9900.00,2,2,6,17,15,N''Мужские кожаные тапочки "Профиль С.Дали"'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''S634B5'',N''Кеды'',N''шт.'',5500.00,2,2,6,3,0,N''Кеды Caprice мужские демисезонные, размер 42, цвет черный'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''T324F5'',N''Сапоги'',N''шт.'',4699.00,1,1,6,2,5,N''Сапоги замша Цвет: синий'',@Images+N''picture.png'');
INSERT dbo.Products (SKU,ProductName,Unit,Price,CategoryID,SupplierID,ManufacturerID,Discount,StockQty,Description,Photo) VALUES (N''А112Т4'',N''Ботинки'',N''шт.'',4990.00,1,1,1,3,6,N''Женские Ботинки демисезонные kari'',@Images+N''1.jpg'');
COMMIT;', N'@Images nvarchar(900)',@Images;
