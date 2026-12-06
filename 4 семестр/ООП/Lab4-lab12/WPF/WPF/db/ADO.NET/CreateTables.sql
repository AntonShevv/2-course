

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    IsAdmin BIT DEFAULT 0
);

CREATE TABLE Services (
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Rating FLOAT DEFAULT 0,
    IsAvailable BIT DEFAULT 1,
    ImagePath NVARCHAR(255) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Duration NVARCHAR(50) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    DiscountPercent INT DEFAULT 0,
    ImageData VARBINARY(MAX) NULL 
);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    ClientName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    TitleService NVARCHAR(100) NOT NULL,
    Notes NVARCHAR(MAX),
    Adress NVARCHAR(255) NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Новый',
    OrderDate DATETIME NOT NULL,
    ServiceId INT NOT NULL,
    UserId INT NULL,
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Reviews (
    ReviewId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ServiceId INT NOT NULL,
    Comment NVARCHAR(MAX) NOT NULL,
    Rating INT NOT NULL,
    ReviewDate DATETIME DEFAULT GETDATE(),
    IsBlocked BIT DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    CONSTRAINT CHK_Rating CHECK (Rating BETWEEN 1 AND 5)
);

CREATE TABLE ConsultationRequests (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClientName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    RequestDate DATETIME DEFAULT GETDATE(),
    IsProcessed BIT DEFAULT 0,
    Notes NVARCHAR(MAX),
    UserId INT NOT NULL,
    AdminResponse NVARCHAR(MAX),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE ActionLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT,
    Action NVARCHAR(255),
    ActionDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE PROCEDURE GetServicesByCategory @Category NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Services WHERE Category = @Category ORDER BY Title;
END;

CREATE PROCEDURE GetUserOrders @UserId INT
AS
BEGIN
    SELECT o.*, s.Title AS ServiceTitle, s.Price
    FROM Orders o
    JOIN Services s ON o.ServiceId = s.ServiceId
    WHERE o.UserId = @UserId
    ORDER BY o.OrderDate DESC;
END;

CREATE PROCEDURE GetServicesSorted @SortBy NVARCHAR(50)
AS
BEGIN
    DECLARE @sql NVARCHAR(MAX) = 'SELECT * FROM Services ORDER BY ' + QUOTENAME(@SortBy);
    EXEC sp_executesql @sql;
END;

CREATE PROCEDURE GetTopRatedServices @MinRating FLOAT
AS
BEGIN
    SELECT * FROM Services WHERE Rating >= @MinRating ORDER BY Rating DESC;
END;

CREATE TRIGGER trg_AfterServiceDelete
ON Services
AFTER DELETE
AS
BEGIN
    INSERT INTO ActionLogs (UserId, Action)
    SELECT d.UserId, CONCAT('Удалена услуга: ', d.Title)
    FROM deleted d
    LEFT JOIN Orders o ON d.ServiceId = o.ServiceId;
END;
