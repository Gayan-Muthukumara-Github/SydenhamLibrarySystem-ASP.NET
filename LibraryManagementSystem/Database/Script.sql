CREATE DATABASE SydenhamLibrary;
GO

USE SydenhamLibrary;
GO

CREATE TABLE Admin (
    AdminID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AdminUserName VARCHAR(50) NOT NULL,
    Password VARCHAR(50) NOT NULL
);
GO

INSERT INTO Admin (AdminUserName, Password)
VALUES ('admin1', 'adminpass123');
GO

CREATE TABLE Guest (
    GuestID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Password VARCHAR(100) NOT NULL
);
GO

INSERT INTO Guest (Name, Email, Password)
VALUES ('John Doe', 'john.doe@example.com','john@#$13');
GO

CREATE TABLE Book (
    BookID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title VARCHAR(150) NOT NULL,
    Author VARCHAR(100),
    ISBN VARCHAR(20) UNIQUE,
    Available BIT DEFAULT 1
);
GO

INSERT INTO Book (Title, Author, ISBN)
VALUES ('The Great Gatsby', 'F. Scott Fitzgerald', '9780743273565');
GO
CREATE TABLE CD (
    CDID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title VARCHAR(150),
    Artist VARCHAR(100),
    Available BIT DEFAULT 1
);
GO

INSERT INTO CD (Title, Artist)
VALUES ('Thriller', 'Michael Jackson');
GO
CREATE TABLE Reservation (
    ReservationID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    GuestID INT,
    BookID INT,
    ReservationDate DATE,
    FOREIGN KEY (GuestID) REFERENCES Guest(GuestID),
    FOREIGN KEY (BookID) REFERENCES Book(BookID)
);
GO

INSERT INTO Reservation (GuestID, BookID, ReservationDate)
VALUES (1, 1, '2025-08-05');
GO
CREATE TABLE IssueReturn (
    IssueReturnID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    BookID INT,
    IssueDate DATE,
    ReturnDate DATE,
    FOREIGN KEY (BookID) REFERENCES Book(BookID)
);
GO

INSERT INTO IssueReturn (BookID, IssueDate, ReturnDate)
VALUES (1, '2025-08-01', '2025-08-10');
GO
CREATE TABLE Message (
    MessageID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    GuestID INT,
    MessageText TEXT,
    DateTime DATETIME,
    FOREIGN KEY (GuestID) REFERENCES Guest(GuestID)
);
GO

INSERT INTO Message (GuestID, MessageText, DateTime)
VALUES (1, 'I would like to reserve more books.', '2025-08-05 14:30:00');
GO

