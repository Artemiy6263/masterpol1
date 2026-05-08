-- Скрипт создания БД komis на случай, если bacpac не получается импортировать.
-- Реверс-инжиниринг по model.xml из komis.bacpac.
-- Запускать в SSMS на пустой базе komis (CREATE DATABASE komis; USE komis; затем этот скрипт).

USE [komis];
GO

IF OBJECT_ID('dbo.partner_products', 'U') IS NOT NULL DROP TABLE dbo.partner_products;
IF OBJECT_ID('dbo.address',          'U') IS NOT NULL DROP TABLE dbo.address;
IF OBJECT_ID('dbo.products',         'U') IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID('dbo.material_type_id', 'U') IS NOT NULL DROP TABLE dbo.material_type_id;
IF OBJECT_ID('dbo.product_type',     'U') IS NOT NULL DROP TABLE dbo.product_type;
IF OBJECT_ID('dbo.partners_type',    'U') IS NOT NULL DROP TABLE dbo.partners_type;
IF OBJECT_ID('dbo.material_type',    'U') IS NOT NULL DROP TABLE dbo.material_type;
IF OBJECT_ID('dbo.partners',         'U') IS NOT NULL DROP TABLE dbo.partners;
IF OBJECT_ID('dbo.partner_name',     'U') IS NOT NULL DROP TABLE dbo.partner_name;
GO

CREATE TABLE dbo.partner_name (
    id   INT NOT NULL PRIMARY KEY,
    name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.material_type (
    id            INT NOT NULL PRIMARY KEY,
    type          NVARCHAR(100) NOT NULL,
    procent_braka DECIMAL(10, 4) NOT NULL
);

CREATE TABLE dbo.partners_type (
    id   INT NOT NULL PRIMARY KEY,
    name NVARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE dbo.product_type (
    id            INT NOT NULL PRIMARY KEY,
    type_products NVARCHAR(100) NOT NULL UNIQUE,
    koef_type     DECIMAL(10, 2) NOT NULL
);

CREATE TABLE dbo.material_type_id (
    id            INT NOT NULL PRIMARY KEY,
    type_products NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.partners (
    id_partner   INT NOT NULL PRIMARY KEY,
    name_partner NVARCHAR(100) NOT NULL UNIQUE,
    director     NVARCHAR(150) NOT NULL,
    email        NVARCHAR(100) NOT NULL,
    phone        NVARCHAR(30)  NOT NULL,
    yuraddress   NVARCHAR(255) NOT NULL,
    inn          CHAR(10)      NOT NULL,
    rating       INT           NOT NULL
);

CREATE TABLE dbo.products (
    id                INT NOT NULL PRIMARY KEY,
    type_id           INT NOT NULL,
    product_name      NVARCHAR(255) NOT NULL,
    articul           INT NOT NULL,
    min_price_partner DECIMAL(10, 2) NOT NULL
);

CREATE TABLE dbo.address (
    id           INT NOT NULL PRIMARY KEY,
    phyz_address NVARCHAR(20)  NOT NULL,
    oblast       NVARCHAR(100) NOT NULL,
    city         NVARCHAR(100) NOT NULL,
    ulica        NVARCHAR(100) NOT NULL,
    nomer        NVARCHAR(20)  NOT NULL
);

CREATE TABLE dbo.partner_products (
    id           INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    product_id   INT NOT NULL,
    partner_id   INT NOT NULL,
    kol_vo       INT NOT NULL,
    date_prodazh DATE NOT NULL
);

GO

ALTER TABLE dbo.partner_products
    ADD CONSTRAINT FK_partner_products_partner
        FOREIGN KEY (partner_id) REFERENCES dbo.partners(id_partner);
ALTER TABLE dbo.partner_products
    ADD CONSTRAINT FK_partner_products_product
        FOREIGN KEY (product_id) REFERENCES dbo.products(id);

GO

-- Минимальный демонстрационный набор данных, чтобы интерфейс не был пустым.
INSERT INTO dbo.partner_name (id, name) VALUES
    (1, N'База'),
    (2, N'Перспектива'),
    (3, N'Стройка центр');

INSERT INTO dbo.partners_type (id, name) VALUES
    (1, N'ЗАО'),
    (2, N'ООО'),
    (3, N'ПАО'),
    (4, N'ОАО');

INSERT INTO dbo.partners (id_partner, name_partner, director, email, phone, yuraddress, inn, rating) VALUES
    (1, N'База Строитель',  N'Иванов Иван Иванович',  N'baza@example.com',     N'493 123 45 67',
     N'652050, г. Кемерово, ул. Ленина, 1', N'2222455179', 7),
    (2, N'Перспектива',     N'Петров Пётр Петрович', N'persp@example.com',    N'499 987 65 43',
     N'690000, г. Владивосток, ул. Светланская, 5', N'5552455179', 9),
    (3, N'Стройка центр',   N'Сидоров Сидор Сидорович', N'centr@example.com', N'391 765 43 21',
     N'660000, г. Красноярск, ул. Мира, 7', N'7775478623', 6);

INSERT INTO dbo.material_type_id (id, type_products) VALUES
    (1, N'Ламинат'),
    (2, N'Линолеум'),
    (3, N'Паркетная доска');

INSERT INTO dbo.products (id, type_id, product_name, articul, min_price_partner) VALUES
    (1, 1, N'Ламинат «Дуб серый» 32 класс',     1234567, 4456.90),
    (2, 1, N'Ламинат «Бук светлый» 33 класс',   1234568, 5345.50),
    (3, 2, N'Линолеум «Венге» 3 м',             1234569, 1980.00),
    (4, 3, N'Паркетная доска «Дуб коньяк»',     1234570, 6789.50);

INSERT INTO dbo.partner_products (product_id, partner_id, kol_vo, date_prodazh) VALUES
    (1, 1, 15500, '2024-03-23'),
    (2, 1,  5500, '2023-12-18'),
    (3, 2, 60000, '2024-01-12'),
    (4, 3,  8000, '2024-05-04'),
    (1, 3,  2200, '2024-06-10');
GO
