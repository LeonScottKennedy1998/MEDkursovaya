CREATE DATABASE HoneyShop;
GO

USE HoneyShop;
GO

CREATE TABLE Roles (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    LastName NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    Patronymic NVARCHAR(50) NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
	Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordUser NVARCHAR(100) NOT NULL,
    AddressUser NVARCHAR(200) NOT NULL,
	ResetToken NVARCHAR(200),
	ResetTokenExpiry DATETIME2,
    RoleID INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleID) ON DELETE CASCADE
);
GO

CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Suppliers (
    SupplierID INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(150) NOT NULL,
    ContactName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    AddressS NVARCHAR(200) NOT NULL
);
GO

CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    NameProduct NVARCHAR(100) NOT NULL,
    DescriptionProduct NVARCHAR(500) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    CategoryID INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryID) ON DELETE CASCADE,
    SupplierID INT NOT NULL FOREIGN KEY REFERENCES Suppliers(SupplierID) ON DELETE CASCADE,
    Stock INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL
);
GO

CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID) ON DELETE CASCADE,
    OrderDate DATETIME2 NOT NULL
);
GO

CREATE TABLE OrderDetails (
    OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID) ON DELETE CASCADE,
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID) ON DELETE CASCADE,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    TotalPrice DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE Reviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID) ON DELETE CASCADE,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID) ON DELETE CASCADE,
    Rating INT CHECK (Rating BETWEEN 1 AND 5) NOT NULL,
    ReviewText NVARCHAR(MAX),
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL
);
GO

CREATE TABLE AuditLogs (
    AuditID INT PRIMARY KEY IDENTITY(1,1),
    TableName NVARCHAR(100) NOT NULL,         
    RecordID INT NOT NULL,                    
    Operation NVARCHAR(10) NOT NULL,          
    OldValue NVARCHAR(MAX) NULL,         
    NewValue NVARCHAR(MAX) NULL,              
    ChangedByUserID INT NULL FOREIGN KEY (ChangedByUserID) REFERENCES Users(UserID) ON DELETE SET NULL,             
    ChangedAt DATETIME DEFAULT GETDATE(),
);
GO

CREATE TABLE UserSettings (
    SettingID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID) ON DELETE CASCADE,
    Theme NVARCHAR(20) DEFAULT 'light',
    DateFormatUS NVARCHAR(20) DEFAULT 'dd.MM.yyyy',
    NumberFormat NVARCHAR(10) DEFAULT '1 234,56',
    PageSize INT DEFAULT 20
);
GO


INSERT INTO Roles (RoleName)
VALUES 
    ('Админ'), 
    ('Покупатель'),
	('Менеджер');
GO

INSERT INTO Categories (CategoryName)
VALUES 
    ('Цветочный мёд'),
    ('Гречишный мёд'),
    ('Липовый мёд'),
    ('Мёд с прополисом'),
    ('Мёд с орехами');
GO

INSERT INTO Suppliers (SupplierName, ContactName, Email, Phone, AddressS)
VALUES
('Пасека «Солнечный мёд»', 'Иван Пчеловодов', 'solnechniy@honey.ru', '+7 (900) 123-45-67', 'с. Медовое, ул. Лесная, д. 15'),

('ООО «Липовый цвет»', 'Мария Цветкова', 'lipahoney@company.ru', '+7 (901) 234-56-78', 'г. Рязань, ул. Центральная, д. 42'),

('Фермерское хозяйство «Гречишный хутор»', 'Алексей Гречишников', 'grechka-honey@farm.ru', '+7 (902) 345-67-89', 'д. Берёзки, ул. Полевая, д. 7');
GO
select * from Users

INSERT INTO Users (LastName, FirstName, Patronymic, Email, Username, PasswordUser, AddressUser, RoleID)
VALUES
    ('Иванов', 'Иван', 'Иванович', 'ivan@mail.com', 'ivan_ivanov', 'ivanbolvan', 'ул. Ленина, д. 10', 2),
    ('Петрова', 'Мария', NULL, 'maria@mail.com', 'masha_petrova', 'vashamasha', 'ул. Гагарина, д. 25', 2),
    ('Сидоров', 'Алексей', NULL, 'alexey@mail.com', 'alexey_sidorov', 'lexakartoxa', 'ул. Советская, д. 30', 2),
    ('Сергеев', 'Пётр', 'Сергеевич', 'petr@mail.ru', 'petr_sergeev', 'petyapyatka', 'ул. Плеханова, д.16', 2);
GO

INSERT INTO Products (NameProduct, DescriptionProduct, Price, CategoryID, SupplierID, Stock, ImageUrl)
VALUES
    ('Солнечная Луга 500гр', 
     'Этот мёд — настоящий подарок цветочных полей, насыщенный ароматами луговых трав и летнего солнца. Его тонкий вкус с легкими цветочными нотами перенесёт вас в самые живописные уголки природы. Идеален для чаепития и как натуральное лакомство.', 
     450.00, 1,1, 50, '/media/catalog/chvetoch.png'),

    ('Золотой Янтарь Гречихи 300гр', 
     'Настоящий тёмный, густой мёд с ярким, насыщенным вкусом и ароматом гречихи. Его богатая текстура и терпкие, слегка ореховые нотки сделают его фаворитом среди гурманов. Богат железом и идеален для укрепления здоровья в зимний период.', 
     320.00, 2,2, 30, '/media/catalog/grechishnyy.png'),

    ('Липовый Рой 1кг', 
     'Мёд, собранный с липовых деревьев, славится своим неповторимым ароматом и целебными свойствами. Прозрачный, почти золотистый на вид, он восхищает тонким цветочным вкусом с нотками свежести. Прекрасно подходит для профилактики простуд и укрепления иммунитета.', 
     900.00, 3,3, 20, '/media/catalog/lipa.jpeg'),

    ('Целебная Сила 500гр', 
     'Мёд, обогащённый целебными свойствами прополиса, — это ваш верный союзник в борьбе с простудными заболеваниями и для укрепления иммунитета. Богатый антиоксидантами и витаминами, он обладает ярким вкусом и тягучей текстурой. Идеален для оздоровления всей семьи.', 
     500.00, 4,2, 25, '/media/catalog/propolis.jpeg'),

    ('Золотые Орехи 750гр', 
     'Необычайное сочетание нежного мёда и хрустящих орехов создаёт идеальный баланс сладости и текстуры. Этот мёд — настоящая энергия в банке, заряжающая бодростью на весь день. Прекрасно сочетается с сырами, выпечкой и свежими фруктами.', 
     600.00, 5,2, 15, '/media/catalog/orehi.jpeg'),

    ('Королевский Эликсир 750гр', 
     'Этот мёд с добавлением маточного молочка — настоящее сокровище для вашего здоровья. Обладая необычайно мягким вкусом и кремовой текстурой, он насыщает организм витаминами и полезными микроэлементами. Прекрасный выбор для тех, кто ищет натуральное средство для улучшения самочувствия.', 
     700.00, 1,1, 10, '/media/catalog/chvetoch1.jpeg'),

    ('Тайны Леса 500гр', 
     'Собранный с деревьев и кустарников диких лесов, этот мёд пропитан духом природы. Его насыщенный вкус с тонкими древесными нотками и густая текстура сделают его прекрасным дополнением к любому завтраку или чаю. Полон минералов и питательных веществ.', 
     650.00, 2,1, 18, '/media/catalog/grechishnyy1.jpg'),

    ('Ягодный Бум 500гр', 
     'Яркое сочетание сладкого мёда и натуральных ягод превратит каждый ваш день в праздник вкуса. Этот мёд отличается свежестью и фруктовыми нотками, делая его отличным дополнением к утренним кашам, йогуртам и десертам.', 
     550.00, 3,3, 22, '/media/catalog/lipa1.jpg'),

    ('Акациевый Шёлк 650гр', 
     'Лёгкий и прозрачный мёд из цветов акации — это истинная жемчужина среди сортов мёда. Его мягкий, деликатный вкус понравится даже самым требовательным гурманам. Отлично подходит для диетического питания и улучшения пищеварения.', 
     750.00, 4,2, 12, '/media/catalog/propolis1.jpg');
GO

INSERT INTO Orders (UserID, OrderDate)
VALUES
    (1, '2024-09-25'), 
    (2, '2024-09-26'),  
    (3, '2024-09-27'), 
    (4, '2024-09-28');
GO

-- ЧТОБ НЕ ПУТАТЬСЯ НА БУДУЩЕЕ
INSERT INTO OrderDetails (OrderID, ProductID, Quantity, TotalPrice)
VALUES
    (1, 1, 2, 900.00),  -- 2 банки цветочного мёда
    (2, 2, 1, 320.00),  -- 1 банка гречишного мёда
    (3, 3, 1, 900.00),  -- 1 кг липового мёда
    (4, 5, 1, 600.00);  -- 1 банка мёда с орехами
GO

-- CRUD

-- CREATE
INSERT INTO Categories (CategoryName) VALUES ('Тестовый мед');

-- READ
SELECT * FROM Categories;

-- UPDATE
UPDATE Categories SET CategoryName = 'Новый тестовый мед' WHERE CategoryName = 'Тестовый мед';

-- DELETE
DELETE FROM Categories WHERE CategoryName = 'Новый тестовый мед';


SELECT * FROM Users;
GO

SELECT * FROM Products;
GO

SELECT * FROM Categories;
GO

SELECT * FROM Orders;
GO

SELECT * FROM Reviews;
GO


-- Представления
CREATE VIEW vw_SalesByProduct AS
SELECT 
    p.NameProduct,
    SUM(od.Quantity) AS TotalQuantity,
    SUM(od.TotalPrice) AS TotalSales
FROM OrderDetails od
JOIN Products p ON od.ProductID = p.ProductID
GROUP BY p.NameProduct;
GO

SELECT * FROM vw_SalesByProduct;
GO


CREATE OR ALTER VIEW vw_UserOrders AS
SELECT 
    u.Username,
    o.OrderID,
    o.OrderDate,
    STRING_AGG(p.NameProduct + ' (' + CAST(od.Quantity AS NVARCHAR(5)) + ' шт.)', ', ') AS ProductsList,
    SUM(od.TotalPrice) AS OrderTotal
FROM Orders o
JOIN Users u ON o.UserID = u.UserID
JOIN OrderDetails od ON o.OrderID = od.OrderID
JOIN Products p ON od.ProductID = p.ProductID
GROUP BY u.Username, o.OrderID, o.OrderDate;
GO

SELECT * FROM vw_UserOrders;
GO


-- Хранимые процедуры

-- 1. Общая сумма заказов пользователя
CREATE OR ALTER PROCEDURE GetUserTotalOrders
    @UserID INT
AS
BEGIN
    SELECT u.Username, SUM(od.TotalPrice) AS TotalSpent
    FROM Users u
    JOIN Orders o ON u.UserID = o.UserID
    JOIN OrderDetails od ON o.OrderID = od.OrderID
    WHERE u.UserID = @UserID
    GROUP BY u.Username;
END;
GO

EXEC GetUserTotalOrders @UserID = 8;
GO


-- 2. Массовое обновление остатков
CREATE OR ALTER PROCEDURE UpdateStock
    @ProductID INT,
    @Quantity INT
AS
BEGIN
    UPDATE Products
    SET Stock = Stock - @Quantity
    WHERE ProductID = @ProductID;
END;
GO

EXEC UpdateStock @ProductID = 9, @Quantity = 3;
GO

-- 3. Добавление отзыва (с валидацией)
CREATE OR ALTER PROCEDURE AddReview
    @UserID INT,
    @ProductID INT,
    @Rating INT,
    @ReviewText NVARCHAR(MAX)
AS
BEGIN
    IF @Rating < 1 OR @Rating > 5
    BEGIN
        RAISERROR('Рейтинг должен быть от 1 до 5', 16, 1);
        RETURN;
    END;

    INSERT INTO Reviews (UserID, ProductID, Rating, ReviewText)
    VALUES (@UserID, @ProductID, @Rating, @ReviewText);
END;
GO

EXEC AddReview 
    @UserID = 8, 
    @ProductID = 1, 
    @Rating = 4, 
    @ReviewText = N'Отличный продукт!';
GO

-- Триггеры

CREATE OR ALTER TRIGGER trg_Users_Audit
ON Users
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Users',
        i.UserID,
        'INSERT',
        CONCAT(
        'LastName=', ISNULL(i.LastName,''), 
        ', FirstName=', ISNULL(i.FirstName,''), 
        ', Patronymic=', ISNULL(i.Patronymic,''), 
        ', Email=', ISNULL(i.Email,''), 
        ', Username=', ISNULL(i.Username,''), 
        ', AddressUser=', ISNULL(i.AddressUser,''), 
        ', RoleID=', ISNULL(CAST(i.RoleID AS NVARCHAR(10)),'')),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.UserID = d.UserID
    WHERE d.UserID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Users',
        i.UserID,
        'UPDATE',
        CONCAT(
        'LastName=', ISNULL(d.LastName,''), 
        ', FirstName=', ISNULL(d.FirstName,''), 
        ', Patronymic=', ISNULL(d.Patronymic,''), 
        ', Email=', ISNULL(d.Email,''), 
        ', Username=', ISNULL(d.Username,''), 
        ', AddressUser=', ISNULL(d.AddressUser,''),
        ', RoleID=', ISNULL(CAST(d.RoleID AS NVARCHAR(10)),'')),
        CONCAT(
        'LastName=', ISNULL(i.LastName,''), 
        ', FirstName=', ISNULL(i.FirstName,''), 
        ', Patronymic=', ISNULL(i.Patronymic,''), 
        ', Email=', ISNULL(i.Email,''), 
        ', Username=', ISNULL(i.Username,''), 
        ', AddressUser=', ISNULL(i.AddressUser,''), 
        ', RoleID=', ISNULL(CAST(i.RoleID AS NVARCHAR(10)),'')),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.UserID = d.UserID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Users',
        d.UserID,
        'DELETE',
        CONCAT(
        'LastName=', ISNULL(d.LastName,''), 
        ', FirstName=', ISNULL(d.FirstName,''), 
        ', Patronymic=', ISNULL(d.Patronymic,''), 
        ', Email=', ISNULL(d.Email,''), 
        ', Username=', ISNULL(d.Username,''), 
        ', AddressUser=', ISNULL(d.AddressUser,''), 
        ', RoleID=', ISNULL(CAST(d.RoleID AS NVARCHAR(10)),'')),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.UserID = d.UserID
    WHERE i.UserID IS NULL;
END;
GO


CREATE OR ALTER TRIGGER trg_Roles_Audit
ON Roles
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Roles',
        i.RoleID,
        'INSERT',
        CONCAT(
		'RoleName=', ISNULL(i.RoleName, '')),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.RoleID = d.RoleID
    WHERE d.RoleID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Roles',
        i.RoleID,
        'UPDATE',
        CONCAT(
		'RoleName=', ISNULL(d.RoleName, '')),
        CONCAT(
		'RoleName=', ISNULL(i.RoleName, '')),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.RoleID = d.RoleID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Roles',
        d.RoleID,
        'DELETE',
        CONCAT(
		'RoleName=', ISNULL(d.RoleName, '')),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.RoleID = d.RoleID
    WHERE i.RoleID IS NULL;
END;
GO

CREATE OR ALTER TRIGGER trg_Categories_Audit
ON Categories
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Categories',
        i.CategoryID,
        'INSERT',
        CONCAT(
		'CategoryName=', ISNULL(i.CategoryName, '')),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.CategoryID = d.CategoryID
    WHERE d.CategoryID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Categories',
        i.CategoryID,
        'UPDATE',
        CONCAT(
		'CategoryName=', ISNULL(d.CategoryName, '')),
        CONCAT(
		'CategoryName=', ISNULL(i.CategoryName, '')),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.CategoryID = d.CategoryID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Categories',
        d.CategoryID,
        'DELETE',
        CONCAT(
		'CategoryName=', ISNULL(d.CategoryName, '')),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.CategoryID = d.CategoryID
    WHERE i.CategoryID IS NULL;
END;
GO


CREATE OR ALTER TRIGGER trg_Suppliers_Audit
ON Suppliers
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Suppliers',
        i.SupplierID,
        'INSERT',
        CONCAT(
		'SupplierName=', ISNULL(i.SupplierName,''), 
		', ContactName=', ISNULL(i.ContactName,''), 
		', Email=', ISNULL(i.Email,''), 
		', Phone=', ISNULL(i.Phone,''), 
		', AddressS=', ISNULL(i.AddressS, '')),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.SupplierID = d.SupplierID
    WHERE d.SupplierID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Suppliers',
        i.SupplierID,
        'UPDATE',
        CONCAT(
		'SupplierName=', ISNULL(d.SupplierName,''), 
		', ContactName=', ISNULL(d.ContactName,''), 
		', Email=', ISNULL(d.Email,''), 
		', Phone=', ISNULL(d.Phone,''),
		', AddressS=', ISNULL(d.AddressS, '')),
        CONCAT(
		'SupplierName=', ISNULL(i.SupplierName,''), 
		', ContactName=', ISNULL(i.ContactName,''), 
		', Email=', ISNULL(i.Email,''), 
		', Phone=', ISNULL(i.Phone,''), 
		', AddressS=', ISNULL(i.AddressS ,'')),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.SupplierID = d.SupplierID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Suppliers',
        d.SupplierID,
        'DELETE',
        CONCAT('SupplierName=', ISNULL(d.SupplierName,''), 
		', ContactName=', ISNULL(d.ContactName,''), 
		', Email=', ISNULL(d.Email,''), 
		', Phone=', ISNULL(d.Phone,''), 
		', AddressS=', ISNULL(d.AddressS,'')),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.SupplierID = d.SupplierID
    WHERE i.SupplierID IS NULL;
END;
GO

CREATE OR ALTER TRIGGER trg_Products_Audit
ON Products
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Products',
        i.ProductID,
        'INSERT',
        CONCAT(
            'NameProduct=', ISNULL(i.NameProduct,''), 
			', DescriptionProduct=', ISNULL(i.DescriptionProduct,''),
            ', Price=', ISNULL(CAST(i.Price AS NVARCHAR(20)),''), 
            ', Stock=', ISNULL(CAST(i.Stock AS NVARCHAR(20)),''), 
			', ImageUrl=', ISNULL(i.ImageUrl,''),
            ', CategoryID=', ISNULL(CAST(i.CategoryID AS NVARCHAR(10)),''), 
            ', SupplierID=', ISNULL(CAST(i.SupplierID AS NVARCHAR(10)),'')
        ),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.ProductID = d.ProductID
    WHERE d.ProductID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Products',
        i.ProductID,
        'UPDATE',
        CONCAT(
            'NameProduct=', ISNULL(d.NameProduct,''), 
			', DescriptionProduct=', ISNULL(d.DescriptionProduct,''),
            ', Price=', ISNULL(CAST(d.Price AS NVARCHAR(20)),''), 
            ', Stock=', ISNULL(CAST(d.Stock AS NVARCHAR(20)),''), 
			', ImageUrl=', ISNULL(d.ImageUrl,''),
            ', CategoryID=', ISNULL(CAST(d.CategoryID AS NVARCHAR(10)),''), 
            ', SupplierID=', ISNULL(CAST(d.SupplierID AS NVARCHAR(10)),'')
        ),
        CONCAT(
            'NameProduct=', ISNULL(i.NameProduct,''), 
			', DescriptionProduct=', ISNULL(i.DescriptionProduct,''),
            ', Price=', ISNULL(CAST(i.Price AS NVARCHAR(20)),''), 
            ', Stock=', ISNULL(CAST(i.Stock AS NVARCHAR(20)),''), 
			', ImageUrl=', ISNULL(i.ImageUrl,''),
            ', CategoryID=', ISNULL(CAST(i.CategoryID AS NVARCHAR(10)),''), 
            ', SupplierID=', ISNULL(CAST(i.SupplierID AS NVARCHAR(10)),'')
        ),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.ProductID = d.ProductID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Products',
        d.ProductID,
        'DELETE',
        CONCAT(
            'NameProduct=', ISNULL(d.NameProduct,''), 
			', DescriptionProduct=', ISNULL(d.DescriptionProduct,''),
            ', Price=', ISNULL(CAST(d.Price AS NVARCHAR(20)),''), 
            ', Stock=', ISNULL(CAST(d.Stock AS NVARCHAR(20)),''), 
			', ImageUrl=', ISNULL(d.ImageUrl,''),
            ', CategoryID=', ISNULL(CAST(d.CategoryID AS NVARCHAR(10)),''), 
            ', SupplierID=', ISNULL(CAST(d.SupplierID AS NVARCHAR(10)),'')
        ),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.ProductID = d.ProductID
    WHERE i.ProductID IS NULL;
END;
GO

-- Триггер для Orders
CREATE OR ALTER TRIGGER trg_Orders_Audit
ON Orders
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'Orders',
        i.OrderID,
        'INSERT',
        CONCAT(
            'UserID=', ISNULL(CAST(i.UserID AS NVARCHAR(10)), ''),
            ', OrderDate=', ISNULL(CONVERT(NVARCHAR(30), i.OrderDate, 126), '')
        ),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.OrderID = d.OrderID
    WHERE d.OrderID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'Orders',
        i.OrderID,
        'UPDATE',
        CONCAT(
            'UserID=', ISNULL(CAST(d.UserID AS NVARCHAR(10)), ''),
            ', OrderDate=', ISNULL(CONVERT(NVARCHAR(30), d.OrderDate, 126), '')
        ),
        CONCAT(
            'UserID=', ISNULL(CAST(i.UserID AS NVARCHAR(10)), ''),
            ', OrderDate=', ISNULL(CONVERT(NVARCHAR(30), i.OrderDate, 126), '')
        ),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.OrderID = d.OrderID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'Orders',
        d.OrderID,
        'DELETE',
        CONCAT(
            'UserID=', ISNULL(CAST(d.UserID AS NVARCHAR(10)), ''),
            ', OrderDate=', ISNULL(CONVERT(NVARCHAR(30), d.OrderDate, 126), '')
        ),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.OrderID = d.OrderID
    WHERE i.OrderID IS NULL;
END;
GO

-- Триггер для OrderDetails
CREATE OR ALTER TRIGGER trg_OrderDetails_Audit
ON OrderDetails
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy INT = CAST(SESSION_CONTEXT(N'UserID') AS INT);

    -- INSERT
    INSERT INTO AuditLogs (TableName, RecordID, Operation, NewValue, ChangedByUserID)
    SELECT 
        'OrderDetails',
        i.OrderDetailID,
        'INSERT',
        CONCAT(
            'OrderID=', ISNULL(CAST(i.OrderID AS NVARCHAR(10)), ''),
            ', ProductID=', ISNULL(CAST(i.ProductID AS NVARCHAR(10)), ''),
            ', Quantity=', ISNULL(CAST(i.Quantity AS NVARCHAR(10)), ''),
            ', TotalPrice=', ISNULL(CAST(i.TotalPrice AS NVARCHAR(20)), '')
        ),
        @ChangedBy
    FROM inserted i
    LEFT JOIN deleted d ON i.OrderDetailID = d.OrderDetailID
    WHERE d.OrderDetailID IS NULL;

    -- UPDATE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, NewValue, ChangedByUserID)
    SELECT 
        'OrderDetails',
        i.OrderDetailID,
        'UPDATE',
        CONCAT(
            'OrderID=', ISNULL(CAST(d.OrderID AS NVARCHAR(10)), ''),
            ', ProductID=', ISNULL(CAST(d.ProductID AS NVARCHAR(10)), ''),
            ', Quantity=', ISNULL(CAST(d.Quantity AS NVARCHAR(10)), ''),
            ', TotalPrice=', ISNULL(CAST(d.TotalPrice AS NVARCHAR(20)), '')
        ),
        CONCAT(
            'OrderID=', ISNULL(CAST(i.OrderID AS NVARCHAR(10)), ''),
            ', ProductID=', ISNULL(CAST(i.ProductID AS NVARCHAR(10)), ''),
            ', Quantity=', ISNULL(CAST(i.Quantity AS NVARCHAR(10)), ''),
            ', TotalPrice=', ISNULL(CAST(i.TotalPrice AS NVARCHAR(20)), '')
        ),
        @ChangedBy
    FROM inserted i
    JOIN deleted d ON i.OrderDetailID = d.OrderDetailID;

    -- DELETE
    INSERT INTO AuditLogs (TableName, RecordID, Operation, OldValue, ChangedByUserID)
    SELECT 
        'OrderDetails',
        d.OrderDetailID,
        'DELETE',
        CONCAT(
            'OrderID=', ISNULL(CAST(d.OrderID AS NVARCHAR(10)), ''),
            ', ProductID=', ISNULL(CAST(d.ProductID AS NVARCHAR(10)), ''),
            ', Quantity=', ISNULL(CAST(d.Quantity AS NVARCHAR(10)), ''),
            ', TotalPrice=', ISNULL(CAST(d.TotalPrice AS NVARCHAR(20)), '')
        ),
        @ChangedBy
    FROM deleted d
    LEFT JOIN inserted i ON i.OrderDetailID = d.OrderDetailID
    WHERE i.OrderDetailID IS NULL;
END;
GO



SELECT * FROM AuditLogs;
GO
