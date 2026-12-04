-- databasescheme.sql (SQL Server)
-- Run this first, then sampledata.sql

USE master;
GO

-- drop the old database if it exists
IF DB_ID('FestivalManagement') IS NOT NULL
BEGIN
    ALTER DATABASE FestivalManagement SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FestivalManagement;
END
GO

CREATE DATABASE FestivalManagement;
GO

USE FestivalManagement;
GO

-- roles: Performer / Crew / Vendor
CREATE TABLE ParticipantRole (
  Id INT PRIMARY KEY IDENTITY(1,1),
  [Name] NVARCHAR(50) NOT NULL,
  [Description] NVARCHAR(200) NULL,
  CONSTRAINT UQ_ParticipantRole_Name UNIQUE ([Name])
);
GO

-- every participant has one row here
CREATE TABLE Participant (
  Id INT PRIMARY KEY IDENTITY(1,1),
  FullName NVARCHAR(100) NOT NULL,
  Telephone NVARCHAR(20) NOT NULL,
  Email NVARCHAR(100) NOT NULL,
  RoleId INT NOT NULL,
  CONSTRAINT UQ_Participant_Email UNIQUE (Email),
  CONSTRAINT FK_Participant_ParticipantRole
    FOREIGN KEY (RoleId)
    REFERENCES ParticipantRole(Id)
);
GO

-- performer details
CREATE TABLE PerformerInfo (
  ParticipantId INT NOT NULL PRIMARY KEY,
  Fee DECIMAL(10,2) NOT NULL,
  CONSTRAINT CK_PerformerInfo_Fee CHECK (Fee >= 0),
  CONSTRAINT FK_PerformerInfo_Participant
    FOREIGN KEY (ParticipantId)
    REFERENCES Participant(Id) ON DELETE CASCADE
);
GO

-- genres and the link table for performers
CREATE TABLE Genre (
  Id INT PRIMARY KEY IDENTITY(1,1),
  [Name] NVARCHAR(50) NOT NULL,
  CONSTRAINT UQ_Genre_Name UNIQUE ([Name])
);
GO

CREATE TABLE PerformerGenre (
  ParticipantId INT NOT NULL,
  GenreId INT NOT NULL,
  CONSTRAINT PK_PerformerGenre PRIMARY KEY (ParticipantId, GenreId),
  CONSTRAINT FK_PerformerGenre_PerformerInfo
    FOREIGN KEY (ParticipantId)
    REFERENCES PerformerInfo(ParticipantId) ON DELETE CASCADE,
  CONSTRAINT FK_PerformerGenre_Genre
    FOREIGN KEY (GenreId)
    REFERENCES Genre(Id)
);
GO

-- crew details
CREATE TABLE CrewInfo (
  ParticipantId INT NOT NULL PRIMARY KEY,
  HourlyRate DECIMAL(10,2) NOT NULL,
  EmploymentType NVARCHAR(10) NOT NULL,
  WeeklyHours INT NOT NULL,
  CONSTRAINT CK_CrewInfo_Rate CHECK (HourlyRate >= 0),
  CONSTRAINT CK_CrewInfo_Type CHECK (EmploymentType IN ('FullTime', 'PartTime')),
  -- FullTime 25-40 hours, PartTime 1-24 hours
  CONSTRAINT CK_CrewInfo_Hours CHECK (
    (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
    (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)),
  CONSTRAINT FK_CrewInfo_Participant
    FOREIGN KEY (ParticipantId)
    REFERENCES Participant(Id) ON DELETE CASCADE
);
GO

-- vendor details
CREATE TABLE VendorInfo (
  ParticipantId INT NOT NULL PRIMARY KEY,
  StallName NVARCHAR(100) NOT NULL,
  CONSTRAINT FK_VendorInfo_Participant
    FOREIGN KEY (ParticipantId)
    REFERENCES Participant(Id) ON DELETE CASCADE
);
GO

-- product categories and the link table for vendors
CREATE TABLE ProductCategory (
  Id INT PRIMARY KEY IDENTITY(1,1),
  [Name] NVARCHAR(50) NOT NULL,
  CONSTRAINT UQ_ProductCategory_Name UNIQUE ([Name])
);
GO

CREATE TABLE VendorCategory (
  ParticipantId INT NOT NULL,
  CategoryId INT NOT NULL,
  CONSTRAINT PK_VendorCategory PRIMARY KEY (ParticipantId, CategoryId),
  CONSTRAINT FK_VendorCategory_VendorInfo
    FOREIGN KEY (ParticipantId)
    REFERENCES VendorInfo(ParticipantId) ON DELETE CASCADE,
  CONSTRAINT FK_VendorCategory_ProductCategory
    FOREIGN KEY (CategoryId)
    REFERENCES ProductCategory(Id)
);
GO
