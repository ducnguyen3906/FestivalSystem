/* ============================================================
   databasescheme.sql  (SQL Server / T-SQL)
   Rebuilds the FestivalDB database from scratch.
   Run this script FIRST, then run sampledata.sql.
   ============================================================ */

USE master;
GO

-- If the database already exists, drop it so we can rebuild from scratch
IF DB_ID('FestivalDB') IS NOT NULL
BEGIN
    ALTER DATABASE FestivalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FestivalDB;
END
GO

CREATE DATABASE FestivalDB;
GO

USE FestivalDB;
GO

/* ---------- Common table: every person has one row here ---------- */
CREATE TABLE Person (
    PersonID   INT IDENTITY(1,1) NOT NULL,          -- auto number
    Name       NVARCHAR(100)     NOT NULL,
    Telephone  NVARCHAR(20)      NOT NULL,
    Email      NVARCHAR(100)     NOT NULL,
    Role       NVARCHAR(10)      NOT NULL,
    CONSTRAINT PK_Person PRIMARY KEY (PersonID),
    CONSTRAINT UQ_Person_Email UNIQUE (Email),      -- same email cannot be added twice
    CONSTRAINT CK_Person_Role CHECK (Role IN ('Performer', 'Crew', 'Vendor'))
);
GO

/* ---------- Performer details (1 row per performer) ---------- */
CREATE TABLE Performer (
    PersonID INT           NOT NULL,
    Fee      DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Performer PRIMARY KEY (PersonID),
    CONSTRAINT FK_Performer_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Performer_Fee CHECK (Fee >= 0)
);
GO

/* ---------- Genre list + link table (performer <-> genre) ---------- */
CREATE TABLE Genre (
    GenreID   INT IDENTITY(1,1) NOT NULL,
    GenreName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Genre PRIMARY KEY (GenreID),
    CONSTRAINT UQ_Genre_Name UNIQUE (GenreName)
);
GO

CREATE TABLE PerformerGenre (
    PersonID INT NOT NULL,
    GenreID  INT NOT NULL,
    CONSTRAINT PK_PerformerGenre PRIMARY KEY (PersonID, GenreID),   -- composite key
    CONSTRAINT FK_PerformerGenre_Performer FOREIGN KEY (PersonID)
        REFERENCES Performer(PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenre_Genre FOREIGN KEY (GenreID)
        REFERENCES Genre(GenreID)
);
GO

/* ---------- Crew details ---------- */
CREATE TABLE Crew (
    PersonID       INT           NOT NULL,
    HourlyRate     DECIMAL(10,2) NOT NULL,
    EmploymentType NVARCHAR(10)  NOT NULL,
    WeeklyHours    INT           NOT NULL,
    CONSTRAINT PK_Crew PRIMARY KEY (PersonID),
    CONSTRAINT FK_Crew_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Crew_Rate CHECK (HourlyRate >= 0),
    CONSTRAINT CK_Crew_Type CHECK (EmploymentType IN ('FullTime', 'PartTime')),
    -- FullTime: 25-40 hours, PartTime: 1-24 hours
    CONSTRAINT CK_Crew_Hours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24))
);
GO

/* ---------- Vendor details ---------- */
CREATE TABLE Vendor (
    PersonID  INT           NOT NULL,
    StallName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Vendor PRIMARY KEY (PersonID),
    CONSTRAINT FK_Vendor_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE
);
GO

/* ---------- Product category list + link table (vendor <-> category) ---------- */
CREATE TABLE ProductCategory (
    CategoryID   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_ProductCategory PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_ProductCategory_Name UNIQUE (CategoryName)
);
GO

CREATE TABLE VendorCategory (
    PersonID   INT NOT NULL,
    CategoryID INT NOT NULL,
    CONSTRAINT PK_VendorCategory PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VendorCategory_Vendor FOREIGN KEY (PersonID)
        REFERENCES Vendor(PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategory_Category FOREIGN KEY (CategoryID)
        REFERENCES ProductCategory(CategoryID)
);
GO
