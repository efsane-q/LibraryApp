-- LibraryDB bazası və 4 cədvəl

IF DB_ID(N'LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

CREATE TABLE Authors
(
    Id        INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(50)      NOT NULL,
    LastName  NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Authors PRIMARY KEY (Id)
);
GO

CREATE TABLE Books
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Title       NVARCHAR(200)     NOT NULL,
    AuthorId    INT               NOT NULL,
    PublishYear INT               NOT NULL,
    CONSTRAINT PK_Books PRIMARY KEY (Id),
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId) REFERENCES Authors(Id)
);
GO

CREATE TABLE Members
(
    Id        INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(50)      NOT NULL,
    LastName  NVARCHAR(50)      NOT NULL,
    Email     NVARCHAR(100)     NOT NULL,
    Phone     NVARCHAR(20)      NULL,
    CONSTRAINT PK_Members PRIMARY KEY (Id),
    CONSTRAINT UQ_Members_Email UNIQUE (Email)
);
GO

CREATE TABLE Loans
(
    Id         INT IDENTITY(1,1) NOT NULL,
    BookId     INT               NOT NULL,
    MemberId   INT               NOT NULL,
    LoanDate   DATE              NOT NULL,
    ReturnDate DATE              NULL,      -- NULL: kitab hələ qaytarılmayıb
    CONSTRAINT PK_Loans PRIMARY KEY (Id),
    CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId) REFERENCES Books(Id),
    CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId) REFERENCES Members(Id)
);
GO
