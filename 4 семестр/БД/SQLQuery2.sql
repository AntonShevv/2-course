use master  
create database S_MyBase on primary
( name = N'S_MyBase_mdf', filename = N'C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\БД\S_MyBase_mdf.mdf', 
   size = 10240Kb, maxsize=UNLIMITED, filegrowth=1024Kb),
( name = N'S_MyBase_ndf', filename = N'C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\БД\S_MyBase_mdf.ndf', 
   size = 10240KB, maxsize=1Gb, filegrowth=25%),
filegroup FG1
( name = N'S_MyBase_fg1_1', filename = N'C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\БД\S_MyBase_fg1_1-1.ndf', 
   size = 10240Kb, maxsize=1Gb, filegrowth=25%),
( name = N'S_MyBase_fg1_2', filename = N'C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\БД\S_MyBase_fg1_1-2.ndf', 
   size = 10240Kb, maxsize=1Gb, filegrowth=25%)
log on
( name = N'S_MyBase_log', filename=N'C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\БД\S_MyBase.ldf',       
   size=10240Kb,  maxsize=2048Gb, filegrowth=10%)




CREATE TABLE dbo.Клиенты (
    ID_клиента INT NOT NULL PRIMARY KEY,
    Фамилия_клиента NVARCHAR(50) NOT NULL,
    Имя NVARCHAR(50) NOT NULL,
    Отчество NVARCHAR(50) NOT NULL,
    Адрес NVARCHAR(255) NOT NULL,
    Телефон VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Признак_скидки BIT NULL
) on FG1;

CREATE TABLE dbo.Товары (
    ID_товара INT NOT NULL PRIMARY KEY,
    Название_товара NVARCHAR(255) NOT NULL,
    Количество_на_складе INT NOT NULL,
    Цена DECIMAL(10, 2) NOT NULL,
    Единица_измерения NVARCHAR(50) NOT NULL
) on FG1;

CREATE TABLE dbo.Заказы (
    ID_заказа INT NOT NULL PRIMARY KEY,
    ID_клиента INT NOT NULL,
    ID_товара INT NOT NULL,
    Количество_заказанного_товара NCHAR(10) NOT NULL,
    Дата_продажи DATE NOT NULL,
    Цена DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (ID_клиента) REFERENCES dbo.Клиенты (ID_клиента),
    FOREIGN KEY (ID_товара) REFERENCES dbo.Товары (ID_товара)
)  on FG1;




INSERT INTO dbo.Товары (ID_товара, Название_товара, Количество_на_складе, Цена, Единица_измерения)
VALUES
(104, N'Монитор', 20, 15000.00, N'шт.'),
(105, N'Наушники', 40, 2000.00, N'шт.'),
(106, N'Принтер', 15, 8000.00, N'шт.'),
(107, N'Сканер', 10, 5000.00, N'шт.');

INSERT INTO dbo.Клиенты (ID_клиента, Фамилия_клиента, Имя, Отчество, Адрес, Телефон, Email, Признак_скидки)
VALUES
(1, N'Иванов', N'Иван', N'Иванович', N'г. Москва, ул. Ленина, д. 1', '89001234567', 'ivanov@example.com', 1),
(2, N'Петров', N'Петр', N'Петрович', N'г. Санкт-Петербург, Невский пр., д. 2', '89112345678', 'petrov@example.com', 0),
(3, N'Сидоров', N'Сидор', N'Сидорович', N'г. Екатеринбург, ул. Малышева, д. 3', '89223456789', 'sidorov@example.com', 1);

INSERT INTO dbo.Заказы (ID_заказа, ID_клиента, ID_товара, Количество_заказанного_товара, Дата_продажи, Цена)
VALUES
(204, 1, 104, '1', '2023-10-27', 15000.00),
(205, 3, 105, '3', '2023-10-27', 6000.00),
(206, 2, 106, '1', '2023-10-27', 8000.00),
(207, 1, 107, '2', '2023-10-27', 10000.00),
(208, 2, 104, '1', '2023-10-28', 15000.00),
(209, 3, 105, '2', '2023-10-28', 4000.00);


DELETE FROM Товары WHERE Название_товара = N'Стул';

ALTER TABLE Товары ADD Дата_продажи DATE;

UPDATE Товары SET Цена = Цена + 100;

SELECT * FROM Заказы;
SELECT * FROM Клиенты;
SELECT * FROM Товары;
SELECT COUNT(*) FROM Товары;

SELECT Название_товара, Цена 
FROM Товары
WHERE Цена > 750 AND Цена < 50000
ORDER BY Цена;

select Телефон, Имя from Клиенты


select * from Товары
where Количество_на_складе > 20
update Товары set Цена = Цена + 500


update Товары set Количество_на_складе = Количество_на_складе + 1 
where ID_товара = 104


select * from Товары
select COUNT(*) from Товары
where Количество_на_складе > 10
update Товары set Количество_на_складе = 20
where Название_товара = N'Принтер'