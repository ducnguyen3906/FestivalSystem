/* ============================================================
   sampledata.sql  (SQL Server / T-SQL)
   Run AFTER databasescheme.sql.
   Contains: 2 performers (2 genres each), 2 crew, 2 vendors (3 categories each)
   ============================================================ */

USE FestivalDB;
GO

-- Insert with fixed PersonIDs so the link rows below are easy to read
SET IDENTITY_INSERT Person ON;
INSERT INTO Person (PersonID, Name, Telephone, Email, Role) VALUES
(1, N'Luna Rivers',   N'+44 7700 900101', N'luna.rivers@festival.com',  'Performer'),
(2, N'DJ Atlas',      N'+44 7700 900102', N'dj.atlas@festival.com',     'Performer'),
(3, N'Mark Stevens',  N'+44 7700 900103', N'mark.stevens@festival.com', 'Crew'),
(4, N'Emily Clark',   N'+44 7700 900104', N'emily.clark@festival.com',  'Crew'),
(5, N'Sarah Johnson', N'+44 7700 900105', N'sarah.johnson@festival.com','Vendor'),
(6, N'Tom Baker',     N'+44 7700 900106', N'tom.baker@festival.com',    'Vendor');
SET IDENTITY_INSERT Person OFF;
GO

-- Performers
INSERT INTO Performer (PersonID, Fee) VALUES (1, 5000.00), (2, 7500.00);

INSERT INTO Genre (GenreName) VALUES (N'Rock'), (N'Pop'), (N'Electronic'), (N'House');

-- Luna Rivers: Rock + Pop      DJ Atlas: Electronic + House
INSERT INTO PerformerGenre (PersonID, GenreID)
SELECT 1, GenreID FROM Genre WHERE GenreName IN (N'Rock', N'Pop');
INSERT INTO PerformerGenre (PersonID, GenreID)
SELECT 2, GenreID FROM Genre WHERE GenreName IN (N'Electronic', N'House');

-- Crew
INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES
(3, 18.50, 'FullTime', 35),
(4, 14.00, 'PartTime', 15);

-- Vendors
INSERT INTO Vendor (PersonID, StallName) VALUES
(5, N'Tasty Bites'),
(6, N'Festival Merch');

INSERT INTO ProductCategory (CategoryName) VALUES
(N'Food'), (N'Drinks'), (N'Desserts'), (N'T-Shirts'), (N'Posters'), (N'Accessories');

-- Sarah Johnson: Food, Drinks, Desserts     Tom Baker: T-Shirts, Posters, Accessories
INSERT INTO VendorCategory (PersonID, CategoryID)
SELECT 5, CategoryID FROM ProductCategory WHERE CategoryName IN (N'Food', N'Drinks', N'Desserts');
INSERT INTO VendorCategory (PersonID, CategoryID)
SELECT 6, CategoryID FROM ProductCategory WHERE CategoryName IN (N'T-Shirts', N'Posters', N'Accessories');
GO
