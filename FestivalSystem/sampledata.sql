-- sampledata.sql (SQL Server)
-- Run after databasescheme.sql

USE FestivalManagement;
GO

-- roles
INSERT INTO ParticipantRole ([Name], [Description]) VALUES
('Performer', N'Artists and DJs'),
('Crew',      N'Stage, sound, lighting, security and volunteers'),
('Vendor',    N'Food and merchandise stalls');
GO

-- participants (role found by name)
INSERT INTO Participant (FullName, Telephone, Email, RoleId) VALUES
(N'Luna Rivers',   N'+44 7700 900101', N'luna.rivers@festival.com',   (SELECT Id FROM ParticipantRole WHERE [Name] = 'Performer')),
(N'DJ Atlas',      N'+44 7700 900102', N'dj.atlas@festival.com',      (SELECT Id FROM ParticipantRole WHERE [Name] = 'Performer')),
(N'Mark Stevens',  N'+44 7700 900103', N'mark.stevens@festival.com',  (SELECT Id FROM ParticipantRole WHERE [Name] = 'Crew')),
(N'Emily Clark',   N'+44 7700 900104', N'emily.clark@festival.com',   (SELECT Id FROM ParticipantRole WHERE [Name] = 'Crew')),
(N'Sarah Johnson', N'+44 7700 900105', N'sarah.johnson@festival.com', (SELECT Id FROM ParticipantRole WHERE [Name] = 'Vendor')),
(N'Tom Baker',     N'+44 7700 900106', N'tom.baker@festival.com',     (SELECT Id FROM ParticipantRole WHERE [Name] = 'Vendor'));
GO

-- performers: fee and genres
INSERT INTO PerformerInfo (ParticipantId, Fee) VALUES
((SELECT Id FROM Participant WHERE Email = N'luna.rivers@festival.com'), 5000.00),
((SELECT Id FROM Participant WHERE Email = N'dj.atlas@festival.com'),    7500.00);

INSERT INTO Genre ([Name]) VALUES (N'Rock'), (N'Pop'), (N'Electronic'), (N'House');

-- Luna Rivers: Rock, Pop
INSERT INTO PerformerGenre (ParticipantId, GenreId)
SELECT p.Id, g.Id FROM Participant p, Genre g
WHERE p.Email = N'luna.rivers@festival.com' AND g.[Name] IN (N'Rock', N'Pop');

-- DJ Atlas: Electronic, House
INSERT INTO PerformerGenre (ParticipantId, GenreId)
SELECT p.Id, g.Id FROM Participant p, Genre g
WHERE p.Email = N'dj.atlas@festival.com' AND g.[Name] IN (N'Electronic', N'House');
GO

-- crew
INSERT INTO CrewInfo (ParticipantId, HourlyRate, EmploymentType, WeeklyHours) VALUES
((SELECT Id FROM Participant WHERE Email = N'mark.stevens@festival.com'), 18.50, 'FullTime', 35),
((SELECT Id FROM Participant WHERE Email = N'emily.clark@festival.com'),  14.00, 'PartTime', 15);
GO

-- vendors: stall name and categories
INSERT INTO VendorInfo (ParticipantId, StallName) VALUES
((SELECT Id FROM Participant WHERE Email = N'sarah.johnson@festival.com'), N'Tasty Bites'),
((SELECT Id FROM Participant WHERE Email = N'tom.baker@festival.com'),     N'Festival Merch');

INSERT INTO ProductCategory ([Name]) VALUES
(N'Food'), (N'Drinks'), (N'Desserts'), (N'T-Shirts'), (N'Posters'), (N'Accessories');

-- Sarah Johnson: Food, Drinks, Desserts
INSERT INTO VendorCategory (ParticipantId, CategoryId)
SELECT p.Id, c.Id FROM Participant p, ProductCategory c
WHERE p.Email = N'sarah.johnson@festival.com' AND c.[Name] IN (N'Food', N'Drinks', N'Desserts');

-- Tom Baker: T-Shirts, Posters, Accessories
INSERT INTO VendorCategory (ParticipantId, CategoryId)
SELECT p.Id, c.Id FROM Participant p, ProductCategory c
WHERE p.Email = N'tom.baker@festival.com' AND c.[Name] IN (N'T-Shirts', N'Posters', N'Accessories');
GO

-- check
SELECT * FROM ParticipantRole;
SELECT * FROM Participant;
GO
