CREATE DATABASE demo;
GO

USE demo;
GO

CREATE TABLE Customers (
    id          INT PRIMARY KEY,
    name        NVARCHAR(100) NOT NULL,
    inn         NVARCHAR(12),
    addres      NVARCHAR(255),
    phone       NVARCHAR(20),
    salesman    BIT NOT NULL DEFAULT 0,
    buyer       BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Products (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    code        NVARCHAR(20) UNIQUE,
    name        NVARCHAR(100) NOT NULL,
    unit        NVARCHAR(20) NOT NULL,
    price       DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE Materials (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    code        NVARCHAR(20) UNIQUE,
    name        NVARCHAR(100) NOT NULL,
    unit        NVARCHAR(20) NOT NULL,
    price       DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE Orders (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    customer_id     INT NOT NULL,
    number          INT NOT NULL,
    order_date      DATE NOT NULL,
    CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (customer_id) REFERENCES Customers(id)
);
GO

CREATE TABLE Order_Items (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    order_id        INT NOT NULL,
    product_id      INT NOT NULL,
    quantity        INT NOT NULL,
    price           DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (order_id) REFERENCES Orders(id),
    CONSTRAINT FK_OrderItems_Products
        FOREIGN KEY (product_id) REFERENCES Products(id)
);
GO

CREATE TABLE Specifications (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    product_id      INT NOT NULL,
    material_id     INT NOT NULL,
    quantity        DECIMAL(10,3) NOT NULL,
    CONSTRAINT FK_Specifications_Products
        FOREIGN KEY (product_id) REFERENCES Products(id),
    CONSTRAINT FK_Specifications_Materials
        FOREIGN KEY (material_id) REFERENCES Materials(id)
);
GO

CREATE TABLE Productions (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    number          INT NOT NULL,
    prod_date       DATE NOT NULL,
    product_id      INT NOT NULL,
    quantity        DECIMAL(10,3) NOT NULL,
    unit            NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Productions_Products
        FOREIGN KEY (product_id) REFERENCES Products(id)
);
GO

INSERT INTO Customers (id, name, inn, addres, phone, salesman, buyer) VALUES
(1,  N'ООО "Поставка"',         N'',            N'г.Пятигорск',                    N'+79198634592', 1, 1),
(2,  N'ООО "Кинотеатр Квант"',  N'26320045123', N'г. Железноводск, ул. Мира, 123', N'+79884581555', 1, 0),
(3,  N'ООО "Ромашка"',          N'4140784214',  N'г. Омск, ул. Строителей, 294',   N'+79882584546', 0, 1),
(8,  N'ООО "Новый JDTO"',       N'26320045111', N'г. Железноводсу',                N'+79884581555', 1, 0),
(9,  N'ООО "Ипподром"',         N'5874045632',  N'г. Уфа, ул. Набережная,  37',    N'+79627486389', 1, 1),
(10, N'ООО "Ассоль"',           N'2629011278',  N'г. Калуга, ул. Пушкина, 94',     N'+79184572398', 0, 1);
GO

INSERT INTO Products (code, name, unit, price) VALUES
(N'НФ-00000001', N'Кефир 2,5% 900г.',                N'шт', 80.00),
(N'НФ-00000002', N'Кефир 3,2% 900г.',                N'шт', 82.00),
(N'НФ-00000003', N'Молоко 2,5% 900г.',               N'шт', 70.00),
(N'НФ-00000007', N'Молоко 3,2% 900г.',               N'шт', 76.00),
(N'НФ-00000006', N'Сметана классическая 15% 540г.',   N'шт', 89.00),
(N'НФ-00000008', N'Сметана классическая 20% 540г.',   N'шт', 92.00);
GO

INSERT INTO Materials (code, name, unit, price) VALUES
(N'НФ-00000004', N'Молоко нормализованное', N'кг', 34.00),
(N'НФ-00000005', N'Закваска сметанная',     N'кг', 45.00);
GO

INSERT INTO Specifications (product_id, material_id, quantity) VALUES
((SELECT id FROM Products WHERE code = N'НФ-00000006'),
 (SELECT id FROM Materials WHERE code = N'НФ-00000004'), 0.900),
((SELECT id FROM Products WHERE code = N'НФ-00000006'),
 (SELECT id FROM Materials WHERE code = N'НФ-00000005'), 0.070);
GO

INSERT INTO Orders (customer_id, number, order_date) VALUES
(10, 2, '2025-06-06');
DECLARE @orderId INT = SCOPE_IDENTITY();
INSERT INTO Order_Items (order_id, product_id, quantity, price) VALUES
(@orderId, (SELECT id FROM Products WHERE code = N'НФ-00000001'), 12, 80.00),
(@orderId, (SELECT id FROM Products WHERE code = N'НФ-00000002'),  9, 82.00),
(@orderId, (SELECT id FROM Products WHERE code = N'НФ-00000003'), 10, 79.00);
GO

INSERT INTO Orders (customer_id, number, order_date) VALUES
(3, 3, '2025-06-10');
DECLARE @orderId2 INT = SCOPE_IDENTITY();
INSERT INTO Order_Items (order_id, product_id, quantity, price) VALUES
(@orderId2, (SELECT id FROM Products WHERE code = N'НФ-00000006'), 5, 89.00);
GO

INSERT INTO Productions (number, prod_date, product_id, quantity, unit) VALUES
(1, '2025-06-09',
 (SELECT id FROM Products WHERE code = N'НФ-00000006'),
 1, N'шт');
GO
